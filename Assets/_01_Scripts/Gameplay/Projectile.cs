using System;
using System.Collections;
using _01_Scripts.Managers;
using BasicCore.Helpers.TrackValue;
using BasicTools;
using BasicTools.InjectorMaster;
using DG.Tweening;
using GameSystems;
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
        [SerializeField] private float velocityThresholdToActivateRagdoll = 3f;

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
            if (_canCheckCrash && !HasCrashed && _rb.velocity.magnitude < velocityThresholdToActivateRagdoll)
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
            ProjectileDriver();
            velocity = _rb.velocity;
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
            if (deathSlowdownStarted)
            {
                HorizontalInput =
                    BTools.RemapValues(30f, 0f, HorizontalInput, 0f, Mathf.Clamp(velocity.magnitude, 30f, 0f));
                return;
            }
            // Vector3 force = new Vector3(HorizontalInput * ProjectileVelocity.z * moveHorizontalStrength, 0f, 0f);
            // _rb.AddForce(force, ForceMode.Acceleration);

            // 2) Turn around Y only (like a plane)
            float turnAmount = HorizontalInput * turnStrength * Time.fixedDeltaTime;
            modelVisual.Rotate(0f, turnAmount, 0f, Space.World);

            // 3) Tilt (lean) visually
            float targetTiltZ = -HorizontalInput * tiltAmount;

            // keep yaw (Y), apply tilt (Z)

            Quaternion target = Quaternion.LookRotation(_rb.velocity.normalized, Vector3.up);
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
                Quaternion target = Quaternion.LookRotation(_rb.velocity.normalized, Vector3.up);
                modelVisual.rotation = Quaternion.Slerp(modelVisual.rotation, target,
                    modelReturnRotationSpeed * Time.fixedDeltaTime);
            }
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

            // Get pitch state from VelocityHeightPredictor
            float pitchAngle = velocityHeightPredictor.CurrentPitchAngle;

            // Stall no longer reduces drive — it acts as "no input", so full drive applies.
            // Velocity is already clamped to capacity, which naturally limits speed when stalling.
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

            // 3. Forward Drive — rotated by pitch angle when airborne
            Vector3 driveDirection = baseForward;
            if ((_currentPlayerState == PlayerState.Flying || _currentPlayerState == PlayerState.Launching)
                && Mathf.Abs(pitchAngle) > 1f)
            {
                // Rotate drive direction by pitch: positive pitch = nose up
                Vector3 pitchAxis = Vector3.Cross(baseForward, Vector3.up).normalized;
                driveDirection = Quaternion.AngleAxis(-pitchAngle, pitchAxis) * baseForward;
            }

            driveForce = driveDirection * driveMagnitude;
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

            // Clamp velocity — capacity is already envelope-driven by VelocityHeightPredictor
            if (IsBoosting)
            {
                float boostCap = velocityHeightPredictor.VelocityCapacity();
                boostCap += boostCap * projectileController.GetVelocityBoostPercentage();
                _rb.velocity = Vector3.ClampMagnitude(_rb.velocity, boostCap);
            }
            else if (!deathSlowdownStarted)
            {
                float velocityCapacity = velocityHeightPredictor.VelocityCapacity();
                if (!grounded && velocityCapacity < projectileController.GetMinAirSpeed())
                {
                    velocityCapacity = Mathf.Lerp(velocityCapacity, projectileController.GetMinAirSpeed(), Time.deltaTime * 25);
                }

                _rb.velocity = Vector3.ClampMagnitude(_rb.velocity, velocityCapacity);
            }
            else
            {
                deathSlowdownCounter -= Time.deltaTime;
                float evaluation = projectileController.DeathVelocityDropEvaluate(deathSlowdownCounter);
                float remapped = BTools.RemapValues(1f, 0f, 0f, 1f, evaluation);
                float maxVelocity = Mathf.Lerp(velocityThresholdToActivateRagdoll, 0f, remapped);
                _rb.velocity = Vector3.ClampMagnitude(_rb.velocity, maxVelocity);

                if (deathSlowdownCounter <= 0f && !HasCrashed)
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

            float dropAngle = Mathf.Atan2(Mathf.Abs(v.y), flatMag) * Mathf.Rad2Deg;
            if (dropAngle <= maxDropAngleDeg) return;

            float rad = maxDropAngleDeg * Mathf.Deg2Rad;
            float newFlatMag = mag * Mathf.Cos(rad);
            float signY = v.y >= 0f ? 1f : -1f;
            float newVertMag = mag * Mathf.Sin(rad) * signY;

            Vector3 dir = flatMag > 0.01f
                ? new Vector3(flat.x / flatMag, 0f, flat.y / flatMag)
                : _lastValidHorizontalDir;

            _rb.velocity = new Vector3(dir.x * newFlatMag, newVertMag, dir.z * newFlatMag);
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
        private void AirborneHandler(bool grounded, float timeUplift)
        {
            // AirBorne state: treated like Surfing but with level-0 drop force
            if (_currentPlayerState == PlayerState.AirBorne && !IsBoosting)
            {
                gliderState = GliderState.Closed;
                _closedGliderDropTimer = 0f;
                straightFlightDuration = timeUplift;
                //float airDropForce = projectileController.GetAirDropForceMax();
                airborneAccumulated += airborneCounter * projectileController.GetAirDropAccumulationSpeed();
                float abEnvDropMult = GetEnvelopeDropMultiplier();
                _rb.AddForce(Vector3.down * (airborneAccumulated * abEnvDropMult), ForceMode.Acceleration);
                airborneCounter += Time.deltaTime;
                return;
            }
            else
            {
                airborneCounter = 0f;
                airborneAccumulated = projectileController.GetAirDropForceMax();

            }

            // 1. GROUNDED RESET
            if (grounded)
            {
                gliderState = GliderState.Closed;
                _closedGliderDropTimer = 0f;
                straightFlightDuration = timeUplift;
                return;
            }

            if (IsBoosting && !isLaunching) return;

            // 2. PITCH SYSTEM OVERRIDE — when player is actively pitching,
            //    the pitch system in VelocityHeightPredictor owns vertical forces.
            //    Stalling no longer owns vertical — it acts as "no input" so the
            //    normal airborne drop curve takes over naturally.
            bool pitchOwnsVertical = velocityHeightPredictor.IsActivelyPitching;

            bool gliderOpen = projectileAnimationSwitcher.IsGliderAnimationFinished();
            float currentUpliftTime = isLaunching ? timeUplift : projectileController.GetUpliftTime(isLaunching);

            // 3. GLIDER STATE & INITIAL FALL LOGIC
            if (isLaunching)
            {
                if (gliderState == GliderState.Closed) gliderState = GliderState.Open;

                // Launch uplift still applies even when pitching — it's the initial slingshot arc
                float upliftForce = projectileController.GetLaunchUplift();
                givenUpliftForce = BTools.RemapValues(timeUplift, 0f, upliftForce, 0f, straightFlightDuration);
                _rb.AddForce(Vector3.up * givenUpliftForce, ForceMode.Acceleration);
            }
            else if (!gliderOpen)
            {
                // Gentle initial fall before glider fully deploys
                gliderState = GliderState.Closed;
                _closedGliderDropTimer += Time.deltaTime * closedGliderDropLerpSpeed;
                float baseDropForce = projectileController.GetAirborneDropForce();
                _rb.AddForce(Vector3.down * Mathf.Lerp(0f, baseDropForce, Mathf.Clamp01(_closedGliderDropTimer)),
                    ForceMode.Acceleration);
                return;
            }
            else if (gliderState == GliderState.Closed)
            {
                gliderState = GliderState.Open;
                straightFlightDuration = currentUpliftTime;
                //straightFlightDuration = projectileController.GetUpliftTime(isLaunching);
            }

            // If pitch system owns vertical, skip the passive uplift/drop curve — the
            // drive force rotation in ProjectileDriver handles climb/dive already.
            if (pitchOwnsVertical)
            {
                //straightFlightDuration -= Time.deltaTime;
                straightFlightDuration = currentUpliftTime;
                //straightFlightDuration = projectileController.GetUpliftTime(isLaunching);
                return;
            }

            // 3. CALCULATE CURVE-DRIVEN DROP
            // Progress maps the full flight duration (Start -> End) to 0.0 -> 1.0
            float progress = BTools.RemapValues(currentUpliftTime, 0, 0f, 1f, straightFlightDuration);
            float dropIntensity = projectileController.UpliftDropCurveEvaluation(progress);
            float test = 0f;
            

            // Determine what the "Max" potential drop is at this moment
            float maxPotentialDrop = projectileController.GetAirborneDropForce();

            if (!isLaunching)
            {
                // Add velocity-based drag/drop penalty for natural gliding
                float glideFactor = projectileController.GetGlideFactor(velocityHeightPredictor.VelocityCapacity(), _rb.velocity.magnitude);
                maxPotentialDrop +=
                    BTools.RemapValues(1f, 0f, 0f, projectileController.GetAirDropForceMax(), glideFactor);
            }

            // Direct Lerp: 0 intensity = straight flight (Vector3.zero), 1 intensity = maxPotentialDrop
            float finalAppliedDrop = Mathf.Lerp(maxPotentialDrop, 0f, dropIntensity);
            
            // 4. APPLY & TICK
            //Debug.LogWarning($"Final drop: AD: {finalAppliedDrop} | {straightFlightDuration} | {maxPotentialDrop} | {currentUpliftTime} | {dropIntensity}");
            float envDropMult = GetEnvelopeDropMultiplier();
            _rb.AddForce(Vector3.down * (finalAppliedDrop * envDropMult), ForceMode.Acceleration);
            straightFlightDuration -= Time.deltaTime;
            if (straightFlightDuration < 0)
            {
                straightFlightDuration = 0;
            }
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
            velocityHeightPredictor.ApplyBoostRecovery(speedRecoveryPercent);
            projectileController.AddBoostDistanceGain(distanceGainPercent);
        }

        public Vector2 GetBoosterUpgradeGain() => projectileController.GetBoosterUpgradeGain();

        public void ApplyOutsideTimedForce(Vector3 force, float duration, ForceMode forceMode = ForceMode.Acceleration,
            bool increaseCapacity = false)
        {
            StartCoroutine(ApplyForceRoutine(force, duration, forceMode, increaseCapacity));
        }
        public bool IsBoosting { get; private set; }
        public BoostSourceType LastBoostSource { get; set; }
        private IEnumerator ApplyForceRoutine(Vector3 force, float duration, ForceMode forceMode,
            bool increaseCapacity = false)
        {
            float elapsed = 0f;
            float percentageToAdd = projectileController.GetVelocityBoostPercentage();
            float maxVelocity = velocityHeightPredictor.VelocityCapacity() +
                                (velocityHeightPredictor.VelocityCapacity() * percentageToAdd);
            if (maxVelocity < projectileController.GetMinAirSpeed())
            {
                maxVelocity = projectileController.GetMinAirSpeed();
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
                if (increaseCapacity || velocityHeightPredictor.VelocityCapacity() < projectileController.GetMinAirSpeed())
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