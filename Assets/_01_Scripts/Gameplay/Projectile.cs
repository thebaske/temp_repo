using System;
using System.Collections;
using _01_Scripts.Managers;
using BasicCore.BasicTools.DataCenter;
using BasicCore.Helpers.TrackValue;
using BasicTools.InjectorMaster;
using BasicTools.Switchers.TextSwitchers;
using DG.Tweening;
using GameSystems;
using GameSystems.SlingShot;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Projectile : MonoBehaviour
    {
        [Header("References General")]
        public RagdollActivator ragdollActivator;
        [SerializeField] private Transform modelVisual;
        [Header("Reference physics")]
        [SerializeField] private Collider projectileCollider;
        [SerializeField] private Rigidbody ragdollRootRb;

        [Header("Layers")]
        [SerializeField] private LayerMask environmentLayer;
        [SerializeField] private LayerMask waterLayer;
        [SerializeField] private LayerMask groundLayer;

        [Header("Settings")]
        [SerializeField] private float flyCamActivateDelayAfterLaunch = 0.2f;
        [SerializeField] private float velocityThresholdToActivateRagdoll = 3f;

        [SerializeField] private float ragdollStopVelocityThreshold;
        [SerializeField] private float upVelocityChangeForBumpAnim;
        [SerializeField] private float downVelocityAmountForBumpAnim;

        [Header("Fly Settings")]
        [SerializeField] private float turnStrength;
        [SerializeField] private float tiltAmount;
        [SerializeField] private float tiltSpeed;
        [SerializeField] private float moveHorizontalStrength;
        [Tooltip("How quickly to return to straight movement if no input")] [SerializeField] private float returnForce;
        [Tooltip("How quickly to return model rotation to zero if no input")] [SerializeField] private float rotationReturnSpeed;
        [Tooltip("Pixels for full input")] [SerializeField] private float maxDragDistance;
        [SerializeField] private ProjectileController projectileController;
        [Header("For Test")] 
        public bool useModelReturnOnNoControl;
        public float modelReturnRotationSpeed;
        
        public bool IsLaunched { get; set; }
        public bool HasCrashed { get; private set; }
        [TrackValue] public Vector3 ProjectileVelocity { get; private set; }
        [TrackValue] public float ProjectileVelocityMagnitude { get; private set; }
        [TrackValue] public float RagdollVelocity { get; private set; }
        [TrackValue] public float HorizontalInput { get; private set; }
        [TrackValue] public Vector3 CurrentMovementForce { get; private set; }
        public bool IsControlTaken => _controlTaken;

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
        private float _launchForceMagnitude;
        [SerializeField] private VelocityHeightPredictor velocityHeightPredictor;
        private float _currentSteeringAngle;
        public float GetLaunchForceMagnitude => _launchForceMagnitude;
        // Events
        public Action OnCrashed;
        public Action OnCrashStopped;
        public Action OnLaunched;

        public static Projectile Instance { get; private set; }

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

            _gliderUpgrade = (GliderUpgrade)UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Glider);
            _boardUpgrade = (BoardUpgrade)UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Board);
        }

        
        private void OnEnable()
        {
            _inputManager.OnPressStart += OnPressStart;
            _inputManager.OnPressEnd += OnPressEnd;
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

        private void FixedUpdate()
        {
            if (!IsLaunched) return;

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
                Debug.LogWarning("Crash, slowed down");
                Crash();
            }


            // Airborne boost from upgrade
            //ApplyAirborneBoost();

            // Board drag from upgrade
            //ApplyBoardDrag();

            // Board forward boost
            //ApplyBoardBoost();

            ControlFlying();
            ProjectileDriver();
        }

        private void ApplyAirborneBoost()
        {
            if (_isOnGround || _isOnWater) return;

            // Up boost
            _rb.AddForce(Vector3.up * _gliderUpgrade.GetUplift(), ForceMode.Acceleration);

            // Temp Up boost
            _rb.AddForce(Vector3.up * _gliderUpgrade.GetAirborneTimedBoost(), ForceMode.Acceleration);

            // Forward boost
            Vector3 flatForward = transform.forward;
            flatForward.y = 0f;
            flatForward.Normalize();

            _rb.AddForce(flatForward * _gliderUpgrade.GetAirborneForwardBoost(), ForceMode.Acceleration);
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

            _rb.drag = _boardUpgrade.GetBaseSurfaceDrag();

            AirTimeDisplay.Instance.StopDisplay();

            HasCrashed = true;

            OnCrashed?.Invoke();
        }

        private void ApplyBoardBoost()
        {
            // Forward boost
            Vector3 flatForward = transform.forward;
            flatForward.y = 0f;
            flatForward.Normalize();

            _rb.AddForce(flatForward * _boardUpgrade.GetForwardTimedBoost(), ForceMode.Acceleration);
        }

        private void ApplyBoardDrag()
        {
            if (_isInFinishLineState) return;
            
            // Airborne (not on water / not grounded): use air drag
            if (!_isOnWater && !_isOnGround)
            {
                _rb.drag = _boardUpgrade.GetBaseAirDrag();
            }
            else
            {
                _rb.drag = _boardUpgrade.GetCalculatedSurfaceDrag();
            }
        }
        
        private void ControlFlying()
        {
            if (!IsLaunched) return;
            if (_rb.isKinematic) return;

            // Calculate horizontal input based on dragging state
            CalculateHorizontalInput();
            
            // Calculate movement force and store in CurrentMovementForce
            CalculateMovementForce();
            
            // Apply the calculated force to rigidbody
            _rb.AddForce(CurrentMovementForce, ForceMode.Acceleration);
            
            // Apply visual rotation/tilt
            ApplyVisualRotation();
        }
        
        /// <summary>
        /// Calculates horizontal input (-1 to 1) based on whether player is dragging or not.
        /// Updates _controlTaken flag and HorizontalInput property.
        /// </summary>
        private void CalculateHorizontalInput()
        {
            if (_isDragging)
            {
                _controlTaken = true;
                
                // Read input left/right from drag
                Vector2 currentPressPos = _inputManager.ScreenPosition;
                float deltaX = currentPressPos.x - _startPressPos.x;
                
                HorizontalInput = deltaX / maxDragDistance;
                HorizontalInput = Mathf.Clamp(HorizontalInput, -1f, 1f);
            }
            else
            {
                _controlTaken = false;
                
                // Return to neutral when not controlling
                HorizontalInput = Mathf.MoveTowards(HorizontalInput, 0f, rotationReturnSpeed * Time.fixedDeltaTime);
            }
        }
        
        /// <summary>
        /// Calculates the movement force vector based on current horizontal input.
        /// Stores the result in CurrentMovementForce property which can be accessed from any method.
        /// </summary>
        private void CalculateMovementForce()
        {
            // Base horizontal force from input
            Vector3 force = new Vector3(HorizontalInput * ProjectileVelocity.z * moveHorizontalStrength, 0f, 0f);
            
            // Add return-to-center force when not dragging (helps stabilize flight)
            if (!_isDragging)
            {
                float returnForceX = -_rb.velocity.x * returnForce;
                force.x += returnForceX;
            }
            
            CurrentMovementForce = force;
        }
        
        /// <summary>
        /// Applies visual rotation and tilt to the model based on horizontal input.
        /// Model Y rotation always follows velocity direction. When user lets go, 
        /// smoothly returns to facing forward.
        /// </summary>
        private void ApplyVisualRotation()
        {
            // Calculate base forward direction (from transform, flattened)
            Vector3 baseForward = transform.forward;
            baseForward.y = 0f;
            baseForward.Normalize();
            
            // Calculate target Y rotation based on steering angle (same as velocity direction)
            // This ensures visual always matches actual movement direction
            Quaternion targetYawRotation = Quaternion.LookRotation(
                Quaternion.Euler(0f, _currentSteeringAngle, 0f) * baseForward, 
                Vector3.up
            );
            
            // Calculate tilt based on steering
            float targetTiltZ = 0f;
            float turnVisualOffset = 0f;
            
            if (_isDragging)
            {
                // When controlling: apply visual tilt and turn based on input
                targetTiltZ = -HorizontalInput * tiltAmount;
                turnVisualOffset = HorizontalInput * turnStrength * Time.fixedDeltaTime * Mathf.Rad2Deg;
            }
            else
            {
                // When not controlling: tilt returns to 0 smoothly
                float currentTiltZ = modelVisual.rotation.eulerAngles.z;
                if (currentTiltZ > 180f) currentTiltZ -= 360f;
                targetTiltZ = Mathf.Lerp(currentTiltZ, 0f, rotationReturnSpeed * Time.fixedDeltaTime);
            }
            
            // Combine: base direction + steering angle + visual turn offset + tilt
            Quaternion targetRotation = Quaternion.Euler(
                0f,
                targetYawRotation.eulerAngles.y + turnVisualOffset,
                targetTiltZ
            );
            
            // Smoothly interpolate to target rotation
            float lerpSpeed = _isDragging ? tiltSpeed : modelReturnRotationSpeed;
            modelVisual.rotation = Quaternion.Slerp(
                modelVisual.rotation,
                targetRotation,
                lerpSpeed * Time.fixedDeltaTime
            );
        }

        private void ProjectileDriver()
        {
            // Calculate base forward direction (flat, no vertical component)
            Vector3 baseForward = transform.forward;
            baseForward.y = 0f;
            baseForward.Normalize();
            
            // Calculate target steering angle based on input
            float targetSteeringAngle = 0f;
            if (_controlTaken && Mathf.Abs(HorizontalInput) > 0.01f)
            {
                // When controlling, target angle based on horizontal input (max 30 degrees)
                targetSteeringAngle = HorizontalInput * 30f;
            }
            
            // Smoothly interpolate current steering angle to target
            // This ensures velocity direction doesn't snap when letting go of controls
            _currentSteeringAngle = Mathf.Lerp(_currentSteeringAngle, targetSteeringAngle, rotationReturnSpeed * Time.fixedDeltaTime);
            
            // Calculate horizontal steering direction with smoothed angle
            Vector3 horizontalDirection = Quaternion.Euler(0f, _currentSteeringAngle, 0f) * baseForward;
            
            // Apply forward force with magnitude equal to launch force magnitude
            // This ensures constant forward momentum from the get-go
            Vector3 driveForce = horizontalDirection * _launchForceMagnitude;
            _rb.AddForce(driveForce, ForceMode.Acceleration);
            
            // Apply horizontal steering force (from CalculateMovementForce)
            _rb.AddForce(CurrentMovementForce, ForceMode.Acceleration);
            
            // Apply airborne drop force when not on ground/water (glider upgrade reduces this)
            // Note: velocity capacity spending is handled by VelocityHeightPredictor
            if (!_isOnGround && !_isOnWater)
            {
                float airDropForce = projectileController.GetAirborneDropForce();
                _rb.AddForce(Vector3.down * airDropForce, ForceMode.Acceleration);
            }
            
            // Clamp velocity using velocity capacity from VelocityHeightPredictor
            // This capacity is spent based on terrain (sand/water/slope) and board upgrade level
            _rb.velocity = Vector3.ClampMagnitude(_rb.velocity, velocityHeightPredictor.VelocityCapacity());
        }
        public void LaunchProjectile(Vector3 force)
        {
            if (IsLaunched) return;

            IsLaunched = true;
            SetToKinematic(false);

            
            launchForce = force;
            _launchForceMagnitude = force.magnitude; // Store magnitude for constant drive force
            _rb.AddForce(force, ForceMode.Impulse);
            _controlTaken = false;
            OnLaunched?.Invoke();
            DOVirtual.DelayedCall(flyCamActivateDelayAfterLaunch, () =>
            {
                CamController.Instance.UseFlyCam();
            }, false).SetLink(gameObject);
        }

        public void ApplyOutsideForce(Vector3 force, ForceMode forceMode = ForceMode.Impulse)
        {
            _rb.AddForce(force, forceMode);
        }
        
        public void ApplyOutsideTimedForce(Vector3 force, float duration, ForceMode forceMode = ForceMode.Acceleration)
        {
            StartCoroutine(ApplyForceRoutine(force, duration, forceMode));
        }

        private IEnumerator ApplyForceRoutine(Vector3 force, float duration, ForceMode forceMode)
        {
            float elapsed = 0f;

            while (elapsed < duration)
            {
                _rb.AddForce(force, forceMode);
                elapsed += Time.fixedDeltaTime;
                yield return new WaitForFixedUpdate();
            }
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
    }
}
