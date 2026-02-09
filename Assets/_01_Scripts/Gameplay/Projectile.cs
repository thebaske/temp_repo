using System;
using System.Collections;
using _01_Scripts.Managers;
using _01_Scripts.Ui;
using BasicCore.BasicDebug;
using BasicCore.BasicTools.DataCenter;
using BasicCore.Helpers.TrackValue;
using BasicTools.InjectorMaster;
using BasicTools.Switchers.TextSwitchers;
using DG.Tweening;
using GameSystems;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Projectile : MonoBehaviour
    {
        [Header("References General")]
        public RagdollActivator ragdollActivator;
        public GroundRaycaster groundRaycaster;
        public ProjectileAnimationSwitcher projectileAnimationSwitcher;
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

        [Header("For Test")] 
        public bool useModelReturnOnNoControl;
        public float modelReturnRotationSpeed;
        
        public bool IsLaunched { get; set; }
        public bool HasCrashed { get; private set; }
        [TrackValue] public Vector3 ProjectileVelocity { get; private set; }
        [TrackValue] public float ProjectileVelocityMagnitude { get; private set; }
        [TrackValue] public float RagdollVelocity { get; private set; }
        [TrackValue] public float HorizontalInput { get; private set; }
        public bool IsControlTaken => _controlTaken;

        // Private
        private InputManager _inputManager;
        private Rigidbody _rb;
        private GliderUpgrade _gliderUpgrade;
        private BoardUpgrade _boardUpgrade;
        private bool _isDragging;
        private bool _canCheckCrash;
        private bool _hasStoppedAfterCrash;
        private float _currentForwardBoost;
        private float _rbYVelocityMinBeforeCollision;
        private float _lastRbYUpVelocity;
        private bool _rbYVelocityUp;
        private Vector2 _startPressPos;
        private bool _isInFinishLineState;
        private bool _usePassiveMode;
        private Vector3 _passiveMovementVelocity;
        [ShowInInspector, ReadOnly] private bool _controlTaken;
        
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
                _canCheckCrash = true;

                if (_rbYVelocityMinBeforeCollision <= downVelocityAmountForBumpAnim)
                {
                    _rbYVelocityMinBeforeCollision = 0f;
                    HapticCaller.Instance.PlayLightHaptic();
                }

                _rbYVelocityUp = false;
            }
            else if (collision.gameObject.layer.IsInMask(groundLayer))
            {
                _canCheckCrash = true;
                
                if (_rbYVelocityMinBeforeCollision <= downVelocityAmountForBumpAnim)
                {
                    _rbYVelocityMinBeforeCollision = 0f;
                    HapticCaller.Instance.PlayLightHaptic();
                }

                _rbYVelocityUp = false;
            }
        }

        private void FixedUpdate()
        {
            if (!IsLaunched) return;

            if (_usePassiveMode)
            {
                _rb.velocity = _passiveMovementVelocity;
                return;
            }
            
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
            transform.rotation = Quaternion.identity;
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
            ApplyAirborneBoost();

            // Board drag from upgrade
            ApplyBoardDrag();

            // Board forward boost
            ApplyBoardBoost();

            ControlFlying();
            
            DisplayDebugStats.Instance.ShowText($"Up boost amount: {_gliderUpgrade.GetUplift()}, Up timed boost amount: {_gliderUpgrade.GetAirborneTimedBoost()}", "Glider");
            DisplayDebugStats.Instance.ShowText($"Forward boost reduction threshold: {_gliderUpgrade.GetForwardBoostReductionThreshold()}, Forward boost reduction percent: {_gliderUpgrade.GetForwardBoostReductionPercent()}%", "Glider");
            DisplayDebugStats.Instance.ShowText($"Forward boost: {_gliderUpgrade.GetAirborneForwardBoost()}, Current Forward Boost: {_currentForwardBoost:F2}", "Glider");
            DisplayDebugStats.Instance.ShowText($"Grounded: {groundRaycaster.IsGrounded}", "Projectile");
            DisplayDebugStats.Instance.ShowText($"Drag: {_rb.drag}", "Projectile");
            DisplayDebugStats.Instance.ShowText($"Velocity: {ProjectileVelocity}", "Projectile");
            DisplayDebugStats.Instance.ShowText($"Velocity magnitude: {ProjectileVelocityMagnitude}", "Projectile");
        }

        private void ApplyAirborneBoost()
        {
            if (groundRaycaster.IsGrounded) return;

            // Up boost
            _rb.AddForce(Vector3.up * _gliderUpgrade.GetUplift(), ForceMode.Acceleration);

            // Temp Up boost
            _rb.AddForce(Vector3.up * _gliderUpgrade.GetAirborneTimedBoost(), ForceMode.Acceleration);

            // Forward boost
            Vector3 flatForward = transform.forward;
            flatForward.y = 0f;
            flatForward.Normalize();

            _currentForwardBoost = _gliderUpgrade.GetAirborneForwardBoost();
            
            if (ProjectileVelocity.z > _gliderUpgrade.GetForwardBoostReductionThreshold())
            {
                _currentForwardBoost *= (1f - _gliderUpgrade.GetForwardBoostReductionPercent() / 100);
            }
            
            _rb.AddForce(flatForward * _currentForwardBoost, ForceMode.Acceleration);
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
            if (!groundRaycaster.IsGrounded)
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

            // If player is controlling
            if (_isDragging)
            {
                _controlTaken = true;
                PlayerControlFlying();
            }
            // If player is not controlling move straight
            else
            {
                _controlTaken = false;
                NonPlayerControlFlying();
            }
        }
        
        private void PlayerControlFlying()
        {
            // 1) Read input left/right
            Vector2 currentPressPos = _inputManager.ScreenPosition;
            float deltaX = currentPressPos.x - _startPressPos.x;
            
            HorizontalInput = deltaX / maxDragDistance;
            HorizontalInput = Mathf.Clamp(HorizontalInput, -1f, 1f);

            Vector3 force = new Vector3(HorizontalInput * ProjectileVelocity.z * moveHorizontalStrength, 0f, 0f);
            
            _rb.AddForce(force, ForceMode.Acceleration);
            
            DisplayDebugStats.Instance.ShowText($"Horizontal input: {HorizontalInput}, Input force: {force}", "Input");
            
            // 2) Turn around Y only (like a plane)
            float turnAmount = HorizontalInput * turnStrength * Time.fixedDeltaTime;
            modelVisual.Rotate(0f, turnAmount, 0f, Space.World);

            // 3) Tilt (lean) visually, but don't let X tilt go wild
            float targetTiltZ = -HorizontalInput * tiltAmount;

            // keep yaw (Y), force pitch (X) to 0 to avoid nose-up/nose-down madness
            float currentYaw = modelVisual.eulerAngles.y;
            Quaternion targetRotation = Quaternion.Euler(
                0f,              // force flat pitch in world space
                currentYaw,
                targetTiltZ
            );

            modelVisual.rotation = Quaternion.Lerp(
                modelVisual.rotation,
                targetRotation,
                tiltSpeed * Time.fixedDeltaTime
            );
        }

        private void NonPlayerControlFlying()
        {
            // Adjust steer lean towards 0 
            HorizontalInput = Mathf.MoveTowards(HorizontalInput, 0f, rotationReturnSpeed * Time.fixedDeltaTime);
            
            // Rotate transform back to (0,0,0)
            if (useModelReturnOnNoControl)
            {
                Quaternion target = Quaternion.LookRotation(_rb.velocity.normalized, Vector3.up);
                modelVisual.rotation = Quaternion.Slerp(modelVisual.rotation, target, modelReturnRotationSpeed * Time.fixedDeltaTime);
            }
                //modelVisual.forward = _rb.velocity;
        }

        public void LaunchProjectile(Vector3 force)
        {
            if (IsLaunched) return;

            force.y = 0f;
            
            IsLaunched = true;
            SetToKinematic(false);

            OnLaunched?.Invoke();

            _rb.AddForce(force, ForceMode.Impulse);
            _controlTaken = false;
            DOVirtual.DelayedCall(flyCamActivateDelayAfterLaunch, () =>
            {
                CamController.Instance.UseFlyCam();
            }, false).SetLink(gameObject);
            
            Debug.LogWarning($"Launched with force: {force}");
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

        public void SetToPassiveMode()
        {
            _usePassiveMode = true;
            projectileCollider.enabled = false;
            _passiveMovementVelocity = _rb.velocity;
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
