using System;
using System.Collections;
using _01_Scripts.Managers;
using BasicCore.Helpers.TrackValue;
using BasicTools;
using BasicTools.InjectorMaster;
using DG.Tweening;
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

        // Private
        private InputManager _inputManager;
        private Rigidbody _rb;
        private GliderUpgrade _gliderUpgrade;
        private BoardUpgrade _boardUpgrade;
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
        public float GetLaunchTimestamp => launchTimeStamp;
        public float GetLaunchForceMagnitude => _launchForceMagnitude;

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

        private void OnCollisionEnter(Collision collision)
        {
            // Crash
            if (!HasCrashed && collision.gameObject.layer.IsInMask(environmentLayer))
            {
                HapticCaller.Instance.PlayMediumHaptic();
                SoundManager.Instance.PlayGroundHitSfx();

                Debug.LogWarning($"Crash into: {collision.gameObject.name}");

                Crash();
            }
            else if (collision.gameObject.layer.IsInMask(waterLayer))
            {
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
            // if (Time.time - launchTimeStamp < 1f)
            // {
            //     return;
            // }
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
            bool stalling = velocityHeightPredictor.IsStalling;

            // During stall: severely reduce drive force (near-zero forward push)
            float driveMagnitude = stalling
                ? _launchForceMagnitude * velocityHeightPredictor.StallDriveMultiplier
                : _launchForceMagnitude;

            if (useLateralSteering)
            {
                // =========================================================
                // METHOD 1: LATERAL FORCE STEER (Side Push)
                // =========================================================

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
                if (!groundRaycaster.IsGrounded && Mathf.Abs(pitchAngle) > 1f && !stalling)
                {
                    // Rotate drive direction by pitch: positive pitch = nose up
                    Vector3 pitchAxis = Vector3.Cross(baseForward, Vector3.up).normalized;
                    driveDirection = Quaternion.AngleAxis(-pitchAngle, pitchAxis) * baseForward;
                }

                driveForce = driveDirection * driveMagnitude;
                _rb.AddForce(driveForce, ForceMode.Acceleration);
            }
            else
            {
                // =========================================================
                // METHOD 2: PERFECT ROTATIONAL STEER (Velocity Rotation)
                // =========================================================

                // 1. Get Base Forward direction (From current velocity)
                Vector3 baseForward = _rb.velocity;
                baseForward.y = 0f;
                if (baseForward.sqrMagnitude > 0.001f)
                    baseForward.Normalize();
                else
                    baseForward = transform.forward;

                // 2. Handle horizontal Steering
                float rotationOffset = 0f;

                if (_controlTaken)
                {
                    float targetSteeringAngle = HorizontalInput * 30f;
                    _currentSteeringAngle = Mathf.Lerp(_currentSteeringAngle, targetSteeringAngle,
                        rotationReturnSpeed * Time.fixedDeltaTime);
                    rotationOffset = _currentSteeringAngle;
                }
                else
                {
                    _currentSteeringAngle = 0f;
                    rotationOffset = 0f;
                }

                // 3. Calculate Drive Direction (yaw first, then pitch)
                Vector3 horizontalDirection = Quaternion.Euler(0f, rotationOffset, 0f) * baseForward;

                Vector3 driveDirection = horizontalDirection;
                if (!groundRaycaster.IsGrounded && Mathf.Abs(pitchAngle) > 1f && !stalling)
                {
                    // Rotate drive direction by pitch: positive pitch = nose up
                    Vector3 pitchAxis = Vector3.Cross(horizontalDirection, Vector3.up).normalized;
                    driveDirection = Quaternion.AngleAxis(-pitchAngle, pitchAxis) * horizontalDirection;
                }

                // 4. Apply Forward Force
                driveForce = driveDirection * driveMagnitude;
                _rb.AddForce(driveForce, ForceMode.Acceleration);
            }

            // --- COMMON FORCE APPLICATION ---

            velocity = _rb.velocity;

            // Apply horizontal steering force (from CalculateMovementForce)
            //_rb.AddForce(CurrentMovementForce, ForceMode.Acceleration);
            float launchTime = projectileController.GetUpliftLaunchTime();
            isLaunching = Time.time - launchTimeStamp < launchTime;
            float timeUplift = projectileController.GetUpliftTime(isLaunching);
            bool grounded = groundRaycaster.IsGrounded;
            // =========================================================
            //  AIRBORNE FORCES: Uplift / Straight / Drop
            // =========================================================
            AirborneHandler(grounded, timeUplift);

            // Clamp velocity
            if (!deathSlowdownStarted)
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
        }

        private void AirborneHandler(bool grounded, float timeUplift)
        {
            // 1. GROUNDED RESET
            if (grounded)
            {
                gliderState = GliderState.Closed;
                _closedGliderDropTimer = 0f;
                straightFlightDuration = timeUplift;
                return;
            }

            if (IsBoosting && !isLaunching) return;

            // 2. PITCH SYSTEM OVERRIDE — when player is actively pitching or stalling,
            //    the pitch system in VelocityHeightPredictor owns vertical forces.
            //    We still track glider state but skip applying uplift/drop forces.
            bool pitchOwnsVertical = velocityHeightPredictor.IsActivelyPitching || velocityHeightPredictor.IsStalling;

            // During stall, apply the stall drop force (set via VerticalVector by pitch system)
            if (velocityHeightPredictor.IsStalling)
            {
                _rb.AddForce(Vector3.up * VerticalVector, ForceMode.Acceleration);
                straightFlightDuration -= Time.deltaTime;
                return;
            }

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
            }

            // If pitch system owns vertical, skip the passive uplift/drop curve — the
            // drive force rotation in ProjectileDriver handles climb/dive already.
            if (pitchOwnsVertical)
            {
                //straightFlightDuration -= Time.deltaTime;
                straightFlightDuration = currentUpliftTime;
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
                float glideFactor = projectileController.GetGlideFactor(launchForce.magnitude, _rb.velocity.magnitude);
                maxPotentialDrop +=
                    BTools.RemapValues(1f, 0f, 0f, projectileController.GetAirDropForceMax(), glideFactor);
            }

            // Direct Lerp: 0 intensity = straight flight (Vector3.zero), 1 intensity = maxPotentialDrop
            float finalAppliedDrop = Mathf.Lerp(maxPotentialDrop, 0f, dropIntensity);

            // 4. APPLY & TICK
            _rb.AddForce(Vector3.down * finalAppliedDrop, ForceMode.Acceleration);
            straightFlightDuration -= Time.deltaTime;
        }
        // private void AirborneHandler(bool grounded, float timeUplift)
        // {
        //     float remappedZeroToOne = BTools.RemapValues(timeUplift, -timeUplift, 0f, 1f, straightFlightDuration);
        //     float upliftToDropAnimCurve = projectileController.UpliftDropCurveEvaluation(remappedZeroToOne);
        //     if (!grounded)
        //     {
        //         bool gliderOpen = projectileAnimationSwitcher.IsGliderAnimationFinished();
        //
        //         if (isLaunching)
        //         {
        //             // --- LAUNCHED (slingshot): glider is considered open from the start ---
        //             if (gliderState == GliderState.Closed)
        //             {
        //                 gliderState = GliderState.Open;
        //                 // straightFlightDuration was already set in LaunchProjectile with launch timeUplift
        //             }
        //
        //             // Uplift → straight → drop cycle with launch values
        //             if (straightFlightDuration < 0f)
        //             {
        //                 // Drop phase: lerp air drop force from 0 to full
        //                 float absTimer = Mathf.Clamp(Mathf.Abs(straightFlightDuration), 0f, timeUplift);
        //                 float airDropForce = projectileController.GetAirborneDropForce();
        //                 float usableAirDropForce = Mathf.Lerp(0f, airDropForce,
        //                     BTools.RemapValues(0f, timeUplift, 0f, 1f, absTimer));
        //                 _rb.AddForce(Vector3.down * usableAirDropForce, ForceMode.Acceleration);
        //             }
        //             else
        //             {
        //                 // Uplift phase: strong uplift that fades to 0 over time
        //                 float upliftForce = projectileController.GetUplift(true);
        //                 givenUpliftForce = BTools.RemapValues(timeUplift, 0f, upliftForce, 0f, straightFlightDuration);
        //                 _rb.AddForce(Vector3.up * givenUpliftForce, ForceMode.Acceleration);
        //             }
        //
        //             straightFlightDuration -= Time.deltaTime;
        //         }
        //         else
        //         {
        //             // --- OFF A CLIFF (not launching): glider starts closed ---
        //             if (!gliderOpen)
        //             {
        //                 // Glider is CLOSED: slowly lerp into air drop force (gentle fall)
        //                 gliderState = GliderState.Closed;
        //                 _closedGliderDropTimer += Time.deltaTime * closedGliderDropLerpSpeed;
        //                 float t = Mathf.Clamp01(_closedGliderDropTimer);
        //                 float airDropForce = projectileController.GetAirborneDropForce();
        //                 float usableAirDropForce = Mathf.Lerp(0f, airDropForce, t);
        //                 _rb.AddForce(Vector3.down * usableAirDropForce, ForceMode.Acceleration);
        //             }
        //             else
        //             {
        //                 // Glider just OPENED: initialize uplift cycle with normal values
        //                 if (gliderState == GliderState.Closed)
        //                 {
        //                     gliderState = GliderState.Open;
        //                     float normalTimeUplift = projectileController.GetUpliftTime(false);
        //                     straightFlightDuration = normalTimeUplift;
        //                 }
        //
        //                 float normalTimeUpliftCurrent = projectileController.GetUpliftTime(false);
        //                 // Uplift → straight → drop cycle with normal values
        //                 if (straightFlightDuration < 0f)
        //                 {
        //                     // Drop phase
        //                     float absTimer = Mathf.Clamp(Mathf.Abs(straightFlightDuration), 0f, normalTimeUpliftCurrent);
        //                     float airDropForce = projectileController.GetAirborneDropForce();
        //                     float usableAirDropForce = Mathf.Lerp(0f, airDropForce,
        //                         BTools.RemapValues(0f, normalTimeUpliftCurrent, 0f, 1f, absTimer));
        //
        //                     float mappedVelocityPercentage =
        //                         projectileController.GetGlideFactor(launchForce.magnitude,
        //                             _rb.velocity.magnitude);
        //
        //                     additionalSpeedBasedDrop = usableAirDropForce +
        //                                                BTools.RemapValues(1f, 0f, 0f, projectileController.GetAirDropForceMax(),
        //                                                    mappedVelocityPercentage);
        //                     _rb.AddForce(Vector3.down * additionalSpeedBasedDrop, ForceMode.Acceleration);
        //                 }
        //                 else
        //                 {
        //                     // Uplift phase: glider catches air
        //                     float upliftForce = projectileController.GetUplift(false);
        //                     givenUpliftForce = BTools.RemapValues(normalTimeUpliftCurrent, 0f, upliftForce, 0f,
        //                         straightFlightDuration);
        //                     _rb.AddForce(Vector3.up * givenUpliftForce, ForceMode.Acceleration);
        //                 }
        //
        //                 straightFlightDuration -= Time.deltaTime;
        //             }
        //         }
        //     }
        //     else
        //     {
        //         // On ground: reset everything for next airborne phase
        //         gliderState = GliderState.Closed;
        //         _closedGliderDropTimer = 0f;
        //         straightFlightDuration = timeUplift;
        //     }
        // }

        private float givenUpliftForce;

        private bool UpliftCondition(bool isLaunchng)
        {
            if (isLaunchng)
            {
                return true;
            }

            if (groundRaycaster.IsGrounded)
            {
                return false;
            }

            if (!groundRaycaster.IsGrounded)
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
            UpliftCoroutine();
        }

        public void ApplyOutsideTimedForce(Vector3 force, float duration, ForceMode forceMode = ForceMode.Acceleration,
            bool increaseCapacity = false)
        {
            StartCoroutine(ApplyForceRoutine(force, duration, forceMode, increaseCapacity));
        }
        public bool IsBoosting { get; private set; }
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

        private bool uplifting = false;

        public void UpliftCoroutine()
        {
            return;
        }

        public void SetToPassiveMode()
        {
            _usePassiveMode = true;
            projectileCollider.enabled = false;
            _passiveMovementVelocity = _rb.velocity;
            _passiveMovementVelocity.y = 0f;
        }

        private IEnumerator UpliftRoutine()
        {
            Vector3 initialVelocity = _rb.velocity;
            float initialMagnitude = initialVelocity.magnitude;

            // Calculate target direction (15-20 degrees above horizon)
            Vector3 targetDirection = Quaternion.Euler(-12f, 0f, 0f) * initialVelocity.normalized;

            float duration = 2.5f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.fixedDeltaTime;
                float t = elapsed / duration;

                // Lerp direction

                _rb.AddForce(Vector3.up * 680f, ForceMode.Force);
                yield return new WaitForFixedUpdate();
            }

            uplifting = false;
            // Ensure final velocity has correct magnitude and direction
            //_rb.velocity = targetDirection * initialMagnitude;
        }
    }
}