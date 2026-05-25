using System;
using System.Collections;
using _01_Scripts.Managers;
using BasicCore.Helpers.TrackValue;
using BasicTools;
using BasicTools.InjectorMaster;
using DG.Tweening;
using GameSystems;
using GameSystems.OnScreenJoystick;
using GameSystems.SlingShot;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Projectile : MonoBehaviour
    {
        [Header("References General")] public RagdollActivator ragdollActivator;
        [SerializeField] private Transform modelVisual;

        [Header("Reference physics")] [SerializeField]
        private Collider projectileCollider;

        [SerializeField] private Rigidbody ragdollRootRb;
        [SerializeField] private Vector3 velocity;
        [Header("Layers")] [SerializeField] private LayerMask environmentLayer;
        [SerializeField] private LayerMask waterLayer;
        [SerializeField] private LayerMask groundLayer;

        [Header("Settings")] [SerializeField] private float flyCamActivateDelayAfterLaunch = 0.2f;

        [Tooltip(
            "Speed below which death slowdown begins, expressed as a percentage of the run's launch speed. 0 = 0%, 0.5 = 50%. Scales with launch upgrades so the trigger feels consistent across upgrade levels.")]
        
        private float VelocityThresholdToActivateRagdollPercent => (BTools.RemapValues(0, 65,
            minMaxVerocityTresholdRagdollPercent.x, minMaxVerocityTresholdRagdollPercent.y,
            projectileController.GetLaunchPowerLevel()));

        [SerializeField] private Vector2 minMaxVerocityTresholdRagdollPercent;
        private float VelocityThresholdToActivateRagdoll => _launchForceMagnitude *  (BTools.RemapValues(0, 65, minMaxVerocityTresholdRagdollPercent.x, minMaxVerocityTresholdRagdollPercent.y, projectileController.GetLaunchPowerLevel()));
        public float GetVelocityThresholdToActivateRagdoll() => VelocityThresholdToActivateRagdoll;
        public float GetVelocityThresholdToActivateRagdollPercent() => VelocityThresholdToActivateRagdollPercent;
        public float GetReferenceVelocityThresholdPercent() => minMaxVerocityTresholdRagdollPercent.x;

        [Tooltip("Buffer above the death-slowdown threshold, in launch-speed percentage points, that defines the minimum air speed. While airborne, the player's velocity capacity is hard-clamped to never drop below (death% + this) × launchSpeed — guarantees the player can never trigger death-slowdown in the air. On landing, the clamp lifts and the envelope strategy resumes contracting capacity normally so the player eventually stops.")]
        [SerializeField, Range(0f, 0.5f)] private float minAirSpeedBufferPercent = 0.2f;
        private float MinAirSpeedInAir => _launchForceMagnitude * (VelocityThresholdToActivateRagdollPercent + minAirSpeedBufferPercent);
        public float GetMinAirSpeedInAir() => MinAirSpeedInAir;

        [Tooltip("Booster floor offset above death threshold. After applying the booster's percentage boost, maxVelocity is bumped up to (deathThreshold + this) so jump pads / geysers / speed pads always give meaningful benefit even when capacity has contracted near the death threshold.")]
        [SerializeField] private float boosterDeathThresholdOffset = 20f;

        [SerializeField] private float ragdollStopVelocityThreshold;
        [SerializeField] private float upVelocityChangeForBumpAnim;
        [SerializeField] private float downVelocityAmountForBumpAnim;

        [Header("Fly Settings")]
        [Tooltip("If TRUE: Uses Lateral Force (Side Push). If FALSE: Uses Perfect Rotational Steer (Velocity Angle).")]
        [SerializeField]
        private bool useLateralSteering = false;

        [Header("Forward Floor (anti vertical-lock)")]
        [Tooltip("Maximum angle from horizontal the velocity may drop to. Prevents degenerate LookRotation when falling vertically with low envelope.")]
        [SerializeField, Range(45f, 89f)] private float maxDropAngleDeg = 78f;
        [Tooltip("Below this horizontal speed, the last-valid horizontal direction is used instead of current XZ.")]
        [SerializeField] private float minHorizontalForAngleClamp = 0.2f;
        private Vector3 _lastValidHorizontalDir = Vector3.forward;

        [SerializeField] private float turnStrength; // NOTE: The script below uses hardcoded 30f as per your request.

        [SerializeField] private float tiltAmount;
        [SerializeField] private float tiltSpeed;
        [SerializeField] private float moveHorizontalStrength;

        [Tooltip("How quickly to return to straight movement if no input")] [SerializeField]
        private float returnForce;

        [Tooltip("How quickly to return model rotation to zero if no input")] [SerializeField]
        private float rotationReturnSpeed;

        [Tooltip("Pixels for full input")] [SerializeField]
        private float maxDragDistance;

        [SerializeField] private ProjectileController projectileController;
        [Header("For Test")] public bool useModelReturnOnNoControl;
        public float modelReturnRotationSpeed;

        [Header("Low-Speed Upright Lock")]
        [Tooltip("At/below this speed the model fully ignores velocity yaw and stays straight along last valid horizontal direction.")]
        [SerializeField] private float uprightSpeedMin = 10f;
        [Tooltip("At/above this speed the model fully tracks velocity direction. Between min and max it blends.")]
        [SerializeField] private float uprightSpeedMax = 25f;

        [Header("Ceiling-Resist Wobble (visual only)")]
        [Tooltip("How strongly the model nose pitches per unit of joystick-pull-rate (Δ VerticalInput per fixed step) while at the ceiling. Higher = bigger wobble per pull speed.")]
        [SerializeField] private float ceilingResistDeltaSensitivity = 30f;
        [Tooltip("How fast the wobble offset returns to 0 each second. Higher = snappier return.")]
        [SerializeField] private float ceilingResistReturnSpeed = 4f;
        [Tooltip("Max absolute pitch offset the wobble can build up to (degrees).")]
        [SerializeField] private float ceilingResistMaxOffset = 6f;
        [Tooltip("Max upward Y position bump (meters) at full curve amplitude. The actual peak bump = curve.Evaluate(phase) × amplitude × this. Amplitude is set per pull-pulse from |Δ VerticalInput| × ceilingResistPositionAmplitudeScale (clamped 0..1).")]
        [SerializeField] private float ceilingResistPositionMaxBump = 0.3f;
        [Tooltip("Shape of the position bump animation over its duration. Default rises from 0 to ~1 around mid-phase, then back to 0. Designer-shapeable. X = 0..1 progression, Y = 0..1 bump scale.")]
        //[SerializeField] private AnimationCurve ceilingResistPositionCurve = new AnimationCurve(
            // new Keyframe(0f, 0f),
            // new Keyframe(0.5f, 1f),
            // new Keyframe(1f, 0f));
        // [Tooltip("Total duration (seconds) of one curve playback after a pull pulse triggers it.")]
        // [SerializeField] private float ceilingResistPositionCurveDuration = 0.5f;
        // [Tooltip("Multiplier turning |Δ VerticalInput| per fixed step into curve amplitude (clamped 0..1). Slow pull → small amplitude; fast hard pull → full amplitude.")]
        // [SerializeField] private float ceilingResistPositionAmplitudeScale = 5f;
        //[Tooltip("UpwardInputDamper threshold below which the ceiling-resist wobble is active. Matches when the height system has started suppressing climb input.")]
        [Range(0f, 1f)]
        [SerializeField] private float ceilingResistDamperThreshold = 0.3f;
        [Tooltip("Minimum |Δ VerticalInput| per fixed step required to contribute to the wobble. Filters out touch-input jitter / smoothing artifacts that would otherwise hold a small residual offset.")]
        [SerializeField] private float ceilingResistDeltaDeadzone = 0.005f;
        private float prevVerticalInputForResist;
        private float ceilingResistPitch;
        private float ceilingResistPositionPhase = 1f; // 1 = curve done / idle
        private float ceilingResistPositionAmplitude;
        private Vector3 _modelVisualBaseLocalPos;

        public bool IsLaunched { get; set; }
        public bool HasCrashed { get; private set; }
         public Vector3 ProjectileVelocity { get; private set; }
         public float ProjectileVelocityMagnitude { get; private set; }
         public float RagdollVelocity { get; private set; }
         public float HorizontalInput { get; private set; }
         public float VerticalInput { get; private set; }
         public Vector3 CurrentMovementForce { get; private set; }
        public bool IsControlTaken => _controlTaken;
        [SerializeField] bool _usePassiveMode = true;
        [SerializeField] private Vector3 _passiveMovementVelocity;
        public GroundRaycaster groundRaycaster;

        public ProjectileAnimationSwitcher projectileAnimationSwitcher;

        // Landing velocity redirect
        private Vector3 _preCollisionVelocity;
        private float _preCollisionSpeed;
        public float PreCollisionSpeed => _preCollisionSpeed;
        [SerializeField] private int landingGraceFrames = 3;
        private int _landingGraceCounter;
        public bool IsInLandingGrace => _landingGraceCounter > 0;

        // Private
        private InputManager _inputManager;
        private Rigidbody _rb;
        private GliderUpgrade _gliderUpgrade;
        private BoardUpgrade _boardUpgrade;
        private PlayerState _currentPlayerState;
        private bool _isDragging;
        private bool _canCheckCrash;
        private bool _isOnWater;
        private bool _isOnGround;
        private bool _hasStoppedAfterCrash;
        private float _rbYVelocityMinBeforeCollision;
        private float _lastRbYUpVelocity;
        private bool _rbYVelocityUp;
        private Vector2 _startPressPos;
        private bool _isInFinishLineState;
        [ShowInInspector, ReadOnly] private bool _controlTaken;
        [SerializeField] private Vector3 launchForce;
        public float _launchForceMagnitude;
        [SerializeField] private VelocityHeightPredictor velocityHeightPredictor;
        private float _currentSteeringAngle;
        private float launchTimeStamp = 0f;
        private float _launchYPosition;
        public float GetLaunchTimestamp => launchTimeStamp;
        public float GetLaunchForceMagnitude => _launchForceMagnitude;
        public float LaunchYPosition => _launchYPosition;

        // Events
        public Action OnCrashed;
        public Action OnCrashStopped;
        public Action OnLaunched;

        public static Projectile Instance { get; private set; }
        [SerializeField] private float additionalCapacity;
        
        public float GetVelocityCapacity()
        {
            return velocityHeightPredictor.VelocityCapacity();
        }

        private void Awake()
        {
            Instance = this;

            _inputManager = InputManager.Instance;
            _rb = GetComponent<Rigidbody>();
            if (modelVisual != null) _modelVisualBaseLocalPos = modelVisual.localPosition;
            InjectorMaster.CreateDependency(this);
            InjectorMaster.GetDependency<PlayFlowManagement>(InjectPlayFlow);
        }
        private PlayFlowManagement playFlow;
        private void InjectPlayFlow(PlayFlowManagement pfm)
        {
            playFlow = pfm;
            playFlow.OnPlayerStateChanged += OnPlayerStateChanged;
        }
        private void OnPlayerStateChanged(PlayerState state)
        {
            _currentPlayerState = state;
        }
        private void Start()
        {
            SetToKinematic(true);

            _gliderUpgrade = (GliderUpgrade) UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Glider);
            _boardUpgrade = (BoardUpgrade) UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Board);
        }


        private void OnEnable()
        {
            _inputManager.OnPressStart += OnPressStart;
            _inputManager.OnPressEnd += OnPressEnd;
            InjectorMaster.GetDependency<ProjectileController>(InjectProjectileControler);
        }

        private void InjectProjectileControler(ProjectileController obj)
        {
            projectileController = obj;
            deathSlowdownCounter = projectileController.GetDeathVelocityDuration();
        }

        private void OnDisable()
        {
            _inputManager.OnPressStart -= OnPressStart;
            _inputManager.OnPressEnd -= OnPressEnd;
            if (playFlow != null)
                playFlow.OnPlayerStateChanged -= OnPlayerStateChanged;
        }

        private void OnPressStart(Vector2 value)
        {
            if (!IsLaunched) return;

            _startPressPos = value;
            _isDragging = true;
        }

        private void OnPressEnd(Vector2 value)
        {
            _isDragging = false;
        }

        public CollisionData CollisionDataObject;
        public struct CollisionData
        {
            public Collision CollisionObject;

            public CollisionData(Collision c)
            {
                CollisionObject = c;
            }
        }
        private void OnCollisionEnter(Collision collision)
        {
            airborneAccumulated = 0f;
            // Crash
            if (!HasCrashed && collision.gameObject.layer.IsInMask(environmentLayer))
            {
                HapticCaller.Instance.PlayMediumHaptic();
                SoundManager.Instance.PlayGroundHitSfx();

                Debug.LogWarning($"Crash into: {collision.gameObject.name}");
                CollisionDataObject = new CollisionData(collision);
                Crash();
            }
            else if (collision.gameObject.layer.IsInMask(waterLayer))
            {
                if (!_isOnWater && !_isOnGround)
                   RedirectLandingVelocity(collision);

                _isOnWater = true;
                _canCheckCrash = true;

                if (_rbYVelocityMinBeforeCollision <= downVelocityAmountForBumpAnim)
                {
                    _rbYVelocityMinBeforeCollision = 0f;
                    HapticCaller.Instance.PlayLightHaptic();
                }

                _rbYVelocityUp = false;
                AirTimeDisplay.Instance.StopDisplay();
            }
            else if (collision.gameObject.layer.IsInMask(groundLayer))
            {
                if (!_isOnWater && !_isOnGround)
                    RedirectLandingVelocity(collision);

                _isOnGround = true;
                _canCheckCrash = true;

                if (_rbYVelocityMinBeforeCollision <= downVelocityAmountForBumpAnim)
                {
                    _rbYVelocityMinBeforeCollision = 0f;
                    HapticCaller.Instance.PlayLightHaptic();
                }

                _rbYVelocityUp = false;
                AirTimeDisplay.Instance.StopDisplay();

            }
        }

        private void RedirectLandingVelocity(Collision collision)
        {
            if (HasCrashed || IsBoosting) return;
            if (_preCollisionSpeed < 0.1f) return;

            Vector3 contactNormal = collision.GetContact(0).normal;
            Vector3 projected = Vector3.ProjectOnPlane(_preCollisionVelocity, contactNormal);

            if (projected.sqrMagnitude < 0.01f)
            {
                Vector3 flatForward = _preCollisionVelocity;
                flatForward.y = 0f;
                projected = flatForward.sqrMagnitude > 0.01f ? flatForward.normalized : transform.forward;
            }

            _rb.velocity = projected.normalized * _preCollisionSpeed;
            _landingGraceCounter = landingGraceFrames;
        }

        private void OnCollisionExit(Collision collision)
        {
            if (collision.gameObject.layer.IsInMask(waterLayer))
            {
                _isOnWater = false;
            }
            else if (collision.gameObject.layer.IsInMask(groundLayer))
            {
                _isOnGround = false;
            }

            if (!_isOnWater && !_isOnGround)
            {
                AirTimeDisplay.Instance.StartDisplay();
            }
        }

         private float deathSlowdownCounter = 0f;
         private bool deathSlowdownStarted = false;

        private void FixedUpdate()
        {
            if (!IsLaunched) return;
            TrackValue.TrackDynamic("Velocity treshold", VelocityThresholdToActivateRagdoll.ToString());
            // Capture velocity before physics resolves collisions next step
            _preCollisionVelocity = _rb.velocity;
            _preCollisionSpeed = _rb.velocity.magnitude;

            // Tick landing grace
            if (_landingGraceCounter > 0)
                _landingGraceCounter--;

            ProjectileVelocity = _rb.velocity;
            ProjectileVelocityMagnitude = _rb.velocity.magnitude;
            RagdollVelocity = ragdollRootRb.velocity.magnitude;

            float rbYVelocity = _rb.velocity.y;
            float deltaY = rbYVelocity - _lastRbYUpVelocity;

            if (rbYVelocity < _rbYVelocityMinBeforeCollision)
                _rbYVelocityMinBeforeCollision = rbYVelocity;

            if (!_rbYVelocityUp && deltaY > upVelocityChangeForBumpAnim)
            {
                _rbYVelocityUp = true;
                _rbYVelocityMinBeforeCollision = 0f;
            }

            _lastRbYUpVelocity = Mathf.Max(rbYVelocity, 0);
            if (HasCrashed)
            {
                if (!_hasStoppedAfterCrash && RagdollVelocity < ragdollStopVelocityThreshold)
                {
                    _hasStoppedAfterCrash = true;
                    OnCrashStopped?.Invoke();
                }

                return;
            }

            // trigger ragdoll once when we slow down enough
            if (_canCheckCrash && !HasCrashed && _rb.velocity.magnitude < VelocityThresholdToActivateRagdoll)
            {
                //deathSlowdownCounter -= Time.deltaTime;
                if (!IsBoosting)
                {
                    deathSlowdownStarted = true;
                }
                else
                {
                    deathSlowdownStarted = false;
                    deathSlowdownCounter = projectileController.GetDeathVelocityDuration();
                }
                //Crash();
            }


            ControlFlying();
            UpdateCeilingResistRotation();
            ProjectileDriver();
            velocity = _rb.velocity;
        }

        /// <summary>
        /// Visual-only ceiling-resist wobble: while the height system is suppressing
        /// upward input (UpwardInputDamper near 0), the model nose dips up briefly in
        /// response to the player's joystick pull-rate, then constantly lerps back to
        /// 0. Communicates "you've hit the limit" without affecting physics.
        /// </summary>
        private void UpdateCeilingResistRotation()
        {
            float verticalInputDelta = VerticalInput - prevVerticalInputForResist;
            prevVerticalInputForResist = VerticalInput;

            // VerticalInput < 0 = player dragging joystick in the nose-up direction.
            // We only contribute when the player is pulling MORE upward (delta < -deadzone).
            // Releasing (delta > 0 while still pulling up) must NOT add — otherwise the
            // offset would swing nose-down on partial release. Hold steady (|delta| < deadzone)
            // also adds nothing, so input-smoothing jitter doesn't leave a residual.
            bool pullingUp = VerticalInput < 0f;
            bool atCeiling = OnScreenFloatingJoystick.UpwardInputDamper < ceilingResistDamperThreshold;
            bool pullingHarder = verticalInputDelta < -ceilingResistDeltaDeadzone;

            if (atCeiling && pullingUp && pullingHarder)
            {
                // Delta is negative when the player pulls harder upward → offset goes
                // negative → nose-up rotation around model's local X. Sign convention:
                // flip if the model nose visually goes the wrong way on test.
                ceilingResistPitch += verticalInputDelta * ceilingResistDeltaSensitivity;
                // Clamp to negative-only range so the wobble can never represent a
                // "nose-down" pose — any positive accumulation path is a bug.
                ceilingResistPitch = Mathf.Clamp(ceilingResistPitch, -ceilingResistMaxOffset, 0f);

                // Position curve trigger. Pulse amplitude scales with how hard the
                // player pulled this frame (|delta| × scale, clamped 0..1).
                // // float pulseAmplitude = Mathf.Clamp01(
                // //     Mathf.Abs(verticalInputDelta) * ceilingResistPositionAmplitudeScale);
                // if (ceilingResistPositionPhase >= 1f)
                // {
                //     // Previous animation done — start a fresh one with this pulse's amplitude.
                //     ceilingResistPositionPhase = 0f;
                //     ceilingResistPositionAmplitude = pulseAmplitude;
                // }
                // else if (pulseAmplitude > ceilingResistPositionAmplitude)
                // {
                //     // Mid-animation: a bigger pulse takes over the amplitude (curve keeps
                //     // its phase progression, doesn't restart). Smaller pulses are ignored.
                //     ceilingResistPositionAmplitude = pulseAmplitude;
                // }
            }

            // Always lerp toward 0 — model wants to be at default rotation.
            ceilingResistPitch = Mathf.Lerp(ceilingResistPitch, 0f,
                ceilingResistReturnSpeed * Time.fixedDeltaTime);

            // // Advance the position curve phase (independent of rotation lerp).
            // if (ceilingResistPositionPhase < 1f && ceilingResistPositionCurveDuration > 0.001f)
            // {
            //     ceilingResistPositionPhase += Time.fixedDeltaTime / ceilingResistPositionCurveDuration;
            //     if (ceilingResistPositionPhase >= 1f)
            //     {
            //         ceilingResistPositionPhase = 1f;
            //         ceilingResistPositionAmplitude = 0f; // animation done
            //     }
            // }
            //
            // // Apply position bump: curve(phase) × amplitude × maxBump along local up.
            // // Curve defines the SHAPE (rise + descend), pull strength sets the AMPLITUDE.
            // if (modelVisual != null)
            // {
            //     float curveValue = ceilingResistPositionCurve != null
            //         ? ceilingResistPositionCurve.Evaluate(ceilingResistPositionPhase)
            //         : 0f;
            //     float bump = curveValue * ceilingResistPositionAmplitude * ceilingResistPositionMaxBump;
            //     modelVisual.localPosition = _modelVisualBaseLocalPos + Vector3.up * bump;
            // }
        }


        public void Crash()
        {
            if (HasCrashed || _isInFinishLineState) return;

            _rb.velocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
            _rb.isKinematic = true;

            projectileCollider.enabled = false;

            ragdollActivator.ActivateRagdoll();

            CamController.Instance.ChangeFollowSource(GetRagdollRoot());

            AirTimeDisplay.Instance.StopDisplay();

            HasCrashed = true;

            OnCrashed?.Invoke();
        }


        private void ControlFlying()
        {
            if (!IsLaunched) return;
            if (_rb.isKinematic) return;

            // Branched control: either player-controlled or automatic
            if (_isDragging)
            {
                _controlTaken = true;
                PlayerControlFlying();
            }
            else
            {
                _controlTaken = false;
                NonPlayerControlFlying();
            }
        }

        public void VelocityDirectionModifier(Vector3 modifier)
        {
            _rb.velocity += modifier;
        }
        
        // Player-controlled flight: turn and tilt visually based on drag input
        private void PlayerControlFlying()
        {
           
            // 1) Read input left/right
            Vector2 currentPressPos = _inputManager.ScreenPosition;
            float deltaX = currentPressPos.x - _startPressPos.x;
            float deltaY = currentPressPos.y - _startPressPos.y;
            VerticalInput = deltaY / maxDragDistance;
            VerticalInput = Mathf.Clamp(VerticalInput, -1f, 1f);
            
            HorizontalInput = deltaX / maxDragDistance;
            HorizontalInput = Mathf.Clamp(HorizontalInput, -1f, 1f);

            // On surface (sand/water → PlayerState.Surfing): full input authority across all
            // speeds — the |v.z| factor in ProjectileDriver's sideForce already tapers actual
            // lateral force at low speed, so no input gate is needed. Air / AirBorne keep the
            // existing fade because below threshold there the player is committed to falling
            // and turning wouldn't help.
            bool onSurface = _currentPlayerState == PlayerState.Surfing;
            float steeringMult;
            if (onSurface)
            {
                steeringMult = 1f;
            }
            else
            {
                steeringMult = MinAirSpeedInAir > VelocityThresholdToActivateRagdoll
                    ? Mathf.Clamp01(Mathf.InverseLerp(VelocityThresholdToActivateRagdoll, MinAirSpeedInAir, _rb.velocity.magnitude))
                    : 1f;
            }
            HorizontalInput *= steeringMult;
            VerticalInput *= steeringMult;

            // Vector3 force = new Vector3(HorizontalInput * ProjectileVelocity.z * moveHorizontalStrength, 0f, 0f);
            // _rb.AddForce(force, ForceMode.Acceleration);

            // 2) Turn around Y only (like a plane)
            float turnAmount = HorizontalInput * turnStrength * Time.fixedDeltaTime;
            modelVisual.Rotate(0f, turnAmount, 0f, Space.World);

            Quaternion target = BuildModelRotationTarget();
            modelVisual.rotation = Quaternion.Slerp(modelVisual.rotation, target,
                modelReturnRotationSpeed * Time.fixedDeltaTime);
        }

        // Non-player-controlled flight: return to neutral or align with velocity if configured
        private void NonPlayerControlFlying()
        {
            if (deathSlowdownStarted) return;
            // Return steer toward neutral
            HorizontalInput = Mathf.MoveTowards(HorizontalInput, 0f, rotationReturnSpeed * Time.fixedDeltaTime);
            VerticalInput = Mathf.MoveTowards(VerticalInput, 0f, rotationReturnSpeed * Time.fixedDeltaTime);
            // Rotate model back to velocity direction when not controlling, if enabled
            if (useModelReturnOnNoControl)
            {
                Quaternion target = BuildModelRotationTarget();
                modelVisual.rotation = Quaternion.Slerp(modelVisual.rotation, target,
                    modelReturnRotationSpeed * Time.fixedDeltaTime);
            }
        }

        // Builds the desired model rotation. Below uprightSpeedMin the target ignores
        // velocity yaw and faces _lastValidHorizontalDir (no side rotation even on full
        // input). Between min and max it blends toward LookRotation(velocity). ceilingResistPitch
        // is layered on top regardless of speed.
        private Quaternion BuildModelRotationTarget()
        {
            Quaternion velTarget = _rb.velocity.sqrMagnitude > 0.0001f
                ? Quaternion.LookRotation(_rb.velocity.normalized, Vector3.up)
                : Quaternion.LookRotation(_lastValidHorizontalDir, Vector3.up);

            Quaternion neutral = Quaternion.LookRotation(_lastValidHorizontalDir, Vector3.up);

            float t = uprightSpeedMax > uprightSpeedMin
                ? Mathf.Clamp01(Mathf.InverseLerp(uprightSpeedMin, uprightSpeedMax, _rb.velocity.magnitude))
                : 1f;
            Quaternion baseTarget = Quaternion.Slerp(neutral, velTarget, t);

            return baseTarget * Quaternion.Euler(ceilingResistPitch, 0f, 0f);
        }

        private enum GliderState
        {
            Open,
            Closed
        }

        private GliderState gliderState;
        private float straightFlightDuration = 2f;
        [SerializeField] private float closedGliderDropLerpSpeed = 1f;
        private float _closedGliderDropTimer;
        [SerializeField]  private Vector3 driveForce;
         private bool isLaunching = false;
         private float additionalSpeedBasedDrop;

         public float VerticalVector;
        private void ProjectileDriver()
        {
            if (_usePassiveMode)
            {
                _rb.velocity = _passiveMovementVelocity;
                return;
                Vector3 pasiveForce = _passiveMovementVelocity;
                _rb.AddForce(pasiveForce, ForceMode.Acceleration);
                _rb.velocity = Vector3.ClampMagnitude(_rb.velocity, velocityHeightPredictor.VelocityCapacity());
                VerticalVector = 0f;
                return;
            }

            // =========================================================
            //  BRANCHED STEERING LOGIC
            // =========================================================

            // Drive is purely horizontal. Vertical motion is owned by VelocityHeightPredictor's
            // pitch AddForce (and, later, the flight-budget forced descent).
            float driveMagnitude = velocityHeightPredictor.VelocityCapacity();

            // 1. Base Forward (Locked to current velocity)
            Vector3 baseForward = _rb.velocity;
            baseForward.y = 0f;
            if (baseForward.sqrMagnitude > 0.001f) baseForward.Normalize();
            else baseForward = transform.forward;

            // 2. Lateral Force (Side Push)
            if (_controlTaken && Mathf.Abs(HorizontalInput) > 0.01f)
            {
                float sideForceMagnitude = HorizontalInput * Mathf.Abs(_rb.velocity.z) * moveHorizontalStrength;
                Vector3 sideForce = new Vector3(sideForceMagnitude, 0f, 0f);
                _rb.AddForce(sideForce, ForceMode.Acceleration);
            }

            // 3. Forward Drive — horizontal only.
            driveForce = baseForward * driveMagnitude;
            _rb.AddForce(driveForce, ForceMode.Acceleration);

            // --- COMMON FORCE APPLICATION ---

            velocity = _rb.velocity;

            // Apply horizontal steering force (from CalculateMovementForce)
            //_rb.AddForce(CurrentMovementForce, ForceMode.Acceleration);
            isLaunching = _currentPlayerState == PlayerState.Launching;
            float timeUplift = projectileController.GetUpliftTime(isLaunching);
            bool grounded = _currentPlayerState == PlayerState.Surfing
                         || _currentPlayerState == PlayerState.AirBorne
                         || (isLaunching && groundRaycaster.IsGrounded);
            // =========================================================
            //  AIRBORNE FORCES: Uplift / Straight / Drop
            // =========================================================
            AirborneHandler(grounded, timeUplift);

            // Clamp HORIZONTAL speed only — vertical is owned by pitch AddForce + gravity
            // and must be free to grow. Total-magnitude clamping would squash the pitch
            // vertical component each frame and make pitch feel "minimal".
            if (IsBoosting)
            {
                float boostCap = velocityHeightPredictor.VelocityCapacity();
                boostCap += boostCap * projectileController.GetVelocityBoostPercentage();
                ClampHorizontalSpeed(boostCap);
            }
            else 
            {
                // In-air speed floor: hard-clamp velocity capacity to MinAirSpeedInAir while
                // airborne so the player can never enter death-slowdown territory mid-flight.
                // When at the floor, apply max downward press to drive descent — the player
                // is forced to land, where the clamp lifts and the envelope strategy stops
                // them naturally.
                if (!grounded )
                {
                    float currentCap = velocityHeightPredictor.VelocityCapacity();
                    if (currentCap < MinAirSpeedInAir)
                    {
                        if (playFlow.GetPlayerState() != PlayerState.AirBorne)
                        {
                            velocityHeightPredictor.SetVelocityCapacity(MinAirSpeedInAir);
                        }
                        // Player is at the in-air speed floor → drop them. Existing height
                        // ceiling press in the predictor scales with overshoot; here we add
                        // a guaranteed max-press regardless of altitude so the player can't
                        // hover indefinitely at min air speed.
                        float pressForce = projectileController.GetAirborneDropForce();
                        _rb.AddForce(Vector3.down * pressForce, ForceMode.Acceleration);
                    }
                }
                else
                {
                    airborneAccumulated = 0;
                }

                float velocityCapacity = velocityHeightPredictor.VelocityCapacity();
                ClampHorizontalSpeed(Mathf.Max(0f, velocityCapacity));
                if (!HasCrashed && velocityCapacity <= -1f && playFlow.GetPlayerState() != PlayerState.AirBorne)
                {
                    Crash();
                }
            }
          
            EnforceMinForwardComponent();
        }

        private void EnforceMinForwardComponent()
        {
            if (HasCrashed || _isInFinishLineState || _rb.isKinematic) return;
            if (IsBoosting || deathSlowdownStarted) return;

            Vector3 v = _rb.velocity;
            float mag = v.magnitude;
            if (mag < 0.1f) return;

            Vector2 flat = new Vector2(v.x, v.z);
            float flatMag = flat.magnitude;

            if (flatMag > minHorizontalForAngleClamp)
                _lastValidHorizontalDir = new Vector3(flat.x / flatMag, 0f, flat.y / flatMag);

            // Only clamp downward angles — climbing freely is required for pitch flight.
            // (Anti-vertical-lock is only needed to keep forward motion when falling.)
            if (v.y >= 0f) return;

            float dropAngle = Mathf.Atan2(-v.y, flatMag) * Mathf.Rad2Deg;
            if (dropAngle <= maxDropAngleDeg) return;

            float rad = maxDropAngleDeg * Mathf.Deg2Rad;
            float newFlatMag = mag * Mathf.Cos(rad);
            float newVertMag = -mag * Mathf.Sin(rad);

            Vector3 dir = flatMag > 0.01f
                ? new Vector3(flat.x / flatMag, 0f, flat.y / flatMag)
                : _lastValidHorizontalDir;

            _rb.velocity = new Vector3(dir.x * newFlatMag, newVertMag, dir.z * newFlatMag);
        }

        private void ClampHorizontalSpeed(float maxHorizontal)
        {
            Vector3 v = _rb.velocity;
            float flatSqr = v.x * v.x + v.z * v.z;
            if (flatSqr <= maxHorizontal * maxHorizontal) return;
            float scale = maxHorizontal / Mathf.Sqrt(flatSqr);
            _rb.velocity = new Vector3(v.x * scale, v.y, v.z * scale);
        }

        

        private float GetEnvelopeDropMultiplier()
        {
            if (DistanceTracker.Instance == null) return 1f;
            float launchPower = projectileController.GetLaunchPower();
            float pullRatio = _launchForceMagnitude / Mathf.Max(0.001f, launchPower);
            float env = projectileController.GetDistanceEnvelopeMultiplier(DistanceTracker.Instance.SliderProgress, pullRatio);
            if (env < 0.3f)
                return Mathf.Lerp(3f, 1f, env / 0.3f);
            return 1f;
        }

        private float airborneCounter = 0f;
        private float airborneAccumulated = 0;
        private bool justStartedAirborn = false;
        Vector3 startAirBornLocation = Vector3.zero;
        private void AirborneHandler(bool grounded, float timeUplift)
        {
            // AirBorne state: treated like Surfing but with level-0 drop force
            if (_currentPlayerState == PlayerState.AirBorne && !IsBoosting)
            {
                if (!justStartedAirborn)
                {
                    startAirBornLocation = transform.position;
                    justStartedAirborn = true;
                }
                gliderState = GliderState.Closed;
                _closedGliderDropTimer = 0f;
                straightFlightDuration = timeUplift;
                //float airDropForce = projectileController.GetAirDropForceMax();
                float distance = Vector3.Distance(transform.position, startAirBornLocation);
                float dropForceFromSettings = projectileController.InAirNotFlyingDropForce();
                airborneAccumulated += /*(airborneCounter * 5f)*/ distance * dropForceFromSettings;
                float abEnvDropMult = GetEnvelopeDropMultiplier();
                _rb.AddForce(Vector3.down * (airborneAccumulated * abEnvDropMult), ForceMode.Acceleration);
                airborneCounter += Time.deltaTime;
                return;
                
            }
            else
            {
                airborneCounter = 0f;
                airborneAccumulated = 0f;
                justStartedAirborn = false;
            }

            // 1. GROUNDED RESET
            if (grounded)
            {
                gliderState = GliderState.Closed;
                _closedGliderDropTimer = 0f;
                straightFlightDuration = timeUplift;
                airborneAccumulated = 0f;
                return;
            }

            if (IsBoosting && !isLaunching) return;

            float currentUpliftTime = isLaunching ? timeUplift : projectileController.GetUpliftTime(isLaunching);

            // Launch uplift — initial slingshot arc only. Pitch (vertical AddForce) is
            // applied separately in VelocityHeightPredictor and stacks on top of this.
            if (isLaunching)
            {
                if (gliderState == GliderState.Closed) gliderState = GliderState.Open;

                float upliftForce = projectileController.GetLaunchUplift();
                givenUpliftForce = BTools.RemapValues(timeUplift, 0f, upliftForce, 0f, straightFlightDuration);
                _rb.AddForce(Vector3.up * givenUpliftForce, ForceMode.Acceleration);

                // Tick the launch ramp so uplift fades over the launch window
                straightFlightDuration -= Time.deltaTime;
                if (straightFlightDuration < 0f) straightFlightDuration = 0f;
                return;
            }

            // Gliding: no airdrop curve, no glider-closing drop, no soft height cap.
            // Vertical motion is entirely owned by the pitch AddForce in VelocityHeightPredictor.
            if (gliderState == GliderState.Closed)
            {
                gliderState = GliderState.Open;
                straightFlightDuration = currentUpliftTime;
            }
            _closedGliderDropTimer = 0f;
        }
        

        private float givenUpliftForce;

        private bool UpliftCondition(bool isLaunchng)
        {
            if (isLaunchng)
            {
                return true;
            }

            if (_currentPlayerState == PlayerState.Surfing)
            {
                return false;
            }

            if (_currentPlayerState != PlayerState.Surfing)
            {
                if (projectileAnimationSwitcher.IsGliderAnimationFinished())
                {
                    return true;
                }

                if (straightFlightDuration > 0)
                {
                    straightFlightDuration = 0;
                    return true;
                }

                return false;
            }

            return false;
        }

        [Button("TestLaunch")]
        private void SetLaunchDebug()
        {
            LaunchProjectile(Vector3.forward * 350);
        }

        public void LaunchProjectile(Vector3 force)
        {
            if (IsLaunched) return;
            projectileCollider.enabled = true;
            launchTimeStamp = Time.time;
            IsLaunched = true;
            float timeUplift1 = projectileController.GetUpliftTime(isLaunching);
            straightFlightDuration = timeUplift1;
            SetToKinematic(false);
            launchForce = force;
            _launchForceMagnitude = force.magnitude; // Store magnitude for constant drive force
            _launchYPosition = transform.position.y;
            _rb.AddForce(force, ForceMode.Impulse);
            _rb.velocity = force;
            _controlTaken = false;
            OnLaunched?.Invoke();
            DOVirtual.DelayedCall(flyCamActivateDelayAfterLaunch, () => { CamController.Instance.UseFlyCam(); }, false)
                .SetLink(gameObject);
        }

        public void ApplyOutsideForce(Vector3 force, ForceMode forceMode = ForceMode.Impulse)
        {
            _rb.AddForce(force, forceMode);
        }

        public void ApplyBoostGain(float speedRecoveryPercent, float distanceGainPercent)
        {
            float speedRatio = Mathf.Clamp01(
                velocityHeightPredictor.VelocityCapacity() / Mathf.Max(0.001f, _launchForceMagnitude));
            velocityHeightPredictor.ApplyBoostRecovery(speedRecoveryPercent * speedRatio);
            projectileController.AddBoostDistanceGain(distanceGainPercent * speedRatio);
        }

        public Vector2 GetBoosterUpgradeGain() => projectileController.GetBoosterUpgradeGain();

        public void ApplyOutsideTimedForce(Vector3 force, float duration, ForceMode forceMode = ForceMode.Acceleration,
            bool increaseCapacity = false)
        {
            airborneAccumulated = 0;
            velocityHeightPredictor.ResetFlightStateForBoost();
            StartCoroutine(ApplyForceRoutine(force, duration, forceMode, increaseCapacity));
        }

        // Player-triggered boost: sustained acceleration (Y as world lift, Z along current
        // heading) for the duration. No initial impulse — gives the same gradual ramp-up the
        // old sustained-force method had, but with two differences: Z follows the player's
        // heading (not world +Z), and the ceiling damper / exhaustion press are bypassed
        // during boost in VelocityHeightPredictor.TickFlightBudget so the player can climb
        // past the normal flight ceiling. Pitch AddForce runs alongside (no IsBoosting gate
        // anymore) and can override — joystick released = steady climb, joystick down = dive.
        // Sustained-force callers (jump pads / speed pads) keep using ApplyOutsideTimedForce.
        public void ApplyBoost(Vector3 referenceForce, float duration)
        {
            airborneAccumulated = 0;
            velocityHeightPredictor.ResetFlightStateForBoost();
            StartCoroutine(BoostHoldRoutine(referenceForce, duration));
        }

        private IEnumerator BoostHoldRoutine(Vector3 referenceForce, float duration)
        {
            IsBoosting = true;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                deathSlowdownStarted = false;
                deathSlowdownCounter = projectileController.GetDeathVelocityDuration();
                straightFlightDuration = projectileController.GetUpliftTime();

                Vector3 horizontalDir;
                Vector3 horizVel = new Vector3(_rb.velocity.x, 0f, _rb.velocity.z);
                if (horizVel.sqrMagnitude > 0.01f)
                {
                    horizontalDir = horizVel.normalized;
                }
                else
                {
                    Vector3 modelHoriz = new Vector3(modelVisual.forward.x, 0f, modelVisual.forward.z);
                    horizontalDir = modelHoriz.sqrMagnitude > 0.01f ? modelHoriz.normalized : Vector3.forward;
                }

                // Dive input neutralizes the boost's upward push: joystickY=0 (neutral) keeps
                // full Y for steady climb, joystickY=+1 (full dive) zeros Y so pitch + gravity
                // can dive freely. Climb input (joystickY<0) doesn't amplify — capped at the
                // designer-tuned value.
                float diveAttenuation = 1f - Mathf.Clamp01(OnScreenFloatingJoystick.JoystickValue.y);
                Vector3 sustainedForce = horizontalDir * referenceForce.z + Vector3.up * (referenceForce.y * diveAttenuation);
                _rb.AddForce(sustainedForce, ForceMode.Acceleration);

                elapsed += Time.fixedDeltaTime;
                yield return new WaitForFixedUpdate();
            }
            IsBoosting = false;
        }
        public bool IsBoosting { get; private set; }
        public bool IsDeathSlowdownActive => deathSlowdownStarted;
        public BoostSourceType LastBoostSource { get; set; }
        private IEnumerator ApplyForceRoutine(Vector3 force, float duration, ForceMode forceMode,
            bool increaseCapacity = false)
        {
            float elapsed = 0f;
            float percentageToAdd = projectileController.GetVelocityBoostPercentage();
            float maxVelocity = velocityHeightPredictor.VelocityCapacity() +
                                (velocityHeightPredictor.VelocityCapacity() * percentageToAdd);
            if (maxVelocity < MinAirSpeedInAir)
            {
                maxVelocity = MinAirSpeedInAir;
            }

            // Booster floor: ensure jump pads / geysers / speed pads always lift the
            // player to a meaningful speed even when their capacity has contracted near
            // the death threshold. References the actual death-slowdown trigger
            // (VelocityThresholdToActivateRagdoll), NOT the post-crash ragdoll-stop check.
            float boosterFloor = VelocityThresholdToActivateRagdoll + boosterDeathThresholdOffset;
            if (maxVelocity < boosterFloor)
            {
                maxVelocity = boosterFloor;
            }
            if (maxVelocity > launchForce.magnitude)
            {
                maxVelocity = launchForce.magnitude;
            }

            while (elapsed < duration)
            {
                deathSlowdownStarted = false;
                deathSlowdownCounter = projectileController.GetDeathVelocityDuration();
                IsBoosting = true;
                _rb.AddForce(force, forceMode);
                elapsed += Time.fixedDeltaTime;
                straightFlightDuration = projectileController.GetUpliftTime();
                if (increaseCapacity || velocityHeightPredictor.VelocityCapacity() < MinAirSpeedInAir)
                {
                    float clampedMaxVelocity = Mathf.Clamp(_rb.velocity.magnitude, 0, maxVelocity);
                    velocityHeightPredictor.SetVelocityCapacity(clampedMaxVelocity);
                }

                yield return new WaitForFixedUpdate();
            }

            IsBoosting = false;
        }

        public void SetToFinishLineState()
        {
            _isInFinishLineState = true;
            _rb.drag = 0f;
        }

        private void SetToKinematic(bool state)
        {
            _rb.isKinematic = state;
        }

        public Rigidbody GetRigidbody() => _rb;

        public Transform GetRagdollRoot() => ragdollRootRb.transform;

        public float GetProjectileVelocity() => ProjectileVelocityMagnitude;

        public Transform GetModelVisual() => modelVisual;

        public void ResetRotation()
        {
            GetModelVisual().localRotation = Quaternion.identity;
        }

        public void SetToPassiveMode()
        {
            _usePassiveMode = true;
            projectileCollider.enabled = false;
            _passiveMovementVelocity = _rb.velocity;
            _passiveMovementVelocity.y = 0f;
            playFlow.SetPlayerState(PlayerState.Passive);
        }
    }
}