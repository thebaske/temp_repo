using System;
using System.Collections;
using _01_Scripts.Managers;
using BasicCore.BasicTools.DataCenter;
using BasicCore.Helpers.TrackValue;
using BasicTools.Switchers.TextSwitchers;
using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Projectile : MonoBehaviour
    {
        private static readonly int Bump = Animator.StringToHash("Bump");
        private static readonly int FlyIdle = Animator.StringToHash("FlyIdle");
        public Action UsingBoosterEvent;
        [Header("References General")]
        public RagdollActivator ragdollActivator;
        [SerializeField] private SteerLean spineLean;
        [SerializeField] private Transform modelVisual;
        [SerializeField] private Animator animator;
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
        [SerializeField] private GameObject boardsHolder;
        [SerializeField] private GameObject gliderHolder;
        public bool disableReturnToDefault;
        public bool useBoardGliderDisabler;
        
        public bool IsLaunched { get; set; }
        public bool HasCrashed { get; private set; }
        [TrackValue] public Vector3 ProjectileVelocity { get; private set; }
        [TrackValue] public float ProjectileVelocityMagnitude { get; private set; }
        [TrackValue] public float RagdollVelocity { get; private set; }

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
        [TrackValue]private float _horizontalInput;
        private Vector2 _startPressPos;

        private Vector3 _lookCorrectionVector;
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
                Crash();
            }
            else if (collision.gameObject.layer.IsInMask(waterLayer))
            {
                _isOnWater = true;
                _canCheckCrash = true;

                if (_rbYVelocityMinBeforeCollision <= downVelocityAmountForBumpAnim)
                {
                    _rbYVelocityMinBeforeCollision = 0f;
                    animator.SetTrigger(Bump);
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
                    animator.SetTrigger(Bump);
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
                animator.SetTrigger(Bump);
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
                Crash();
            }

            if (ProjectileVelocityMagnitude > 0 && ProjectileVelocity.z <= 0 && !HasCrashed)
            {
                Crash();
            }

            // Airborne boost from upgrade
            ApplyAirborneBoost();

            // Board drag from upgrade
            ApplyBoardDrag();

            // Board forward boost
            ApplyBoardBoost();

            ControlFlying();
            
            BoardGliderDisabler();
        }

        private void LateUpdate()
        {
            SetCorrectionVector();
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
            if (HasCrashed) return;

            spineLean.enabled = false;

            Vector3 lastVelocity = _rb.velocity;

            _rb.velocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
            _rb.isKinematic = true;

            projectileCollider.enabled = false;

            animator.enabled = false;

            ragdollActivator.ActivateRagdoll(lastVelocity);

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

            // If player is controlling
            if (_isDragging)
            {
                PlayerControlFlying();
                controlTaken = true;
            }
            // If player is not controlling move straight
            else
            {
                NonPlayerControlFlying();
            }
            spineLean.steerInput = _horizontalInput;
        }

        private void SetCorrectionVector()
        {
            if (!controlTaken)
            {
                _lookCorrectionVector = _rb.velocity.FlattenedXZ();
            }
            else
            {
                _lookCorrectionVector = Vector3.forward;
            }
        }
        private void PlayerControlFlying()
        {
            // 1) Read input left/right
            Vector2 currentPressPos = _inputManager.ScreenPosition;
            float deltaX = currentPressPos.x - _startPressPos.x;
            
            _horizontalInput = deltaX / maxDragDistance;
            _horizontalInput = Mathf.Clamp(_horizontalInput, -1f, 1f);

            Vector3 force = new Vector3(_horizontalInput * ProjectileVelocity.z * moveHorizontalStrength, 0f, 0f);
            
            _rb.AddForce(force, ForceMode.Acceleration);
            
            // 2) Turn around Y only (like a plane)
            float turnAmount = _horizontalInput * turnStrength * Time.fixedDeltaTime;
            modelVisual.Rotate(0f, turnAmount, 0f, Space.World);

            // 3) Tilt (lean) visually, but don't let X tilt go wild
            float targetTiltZ = -_horizontalInput * tiltAmount;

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
            _horizontalInput = Mathf.MoveTowards(_horizontalInput, 0f, rotationReturnSpeed * Time.fixedDeltaTime);
            // Rotate transform back to (0,0,0)
            if (!controlTaken)
            {
                Debug.DrawRay(modelVisual.position, _rb.velocity * 50, Color.blue, 1f);
                modelVisual.forward = _rb.velocity;
            }
           
            if (disableReturnToDefault)
                return;
            
            // Move X velocity toward 0
            Vector3 v = _rb.velocity;
            v.x = Mathf.MoveTowards(v.x, 0f, returnForce * Time.fixedDeltaTime);
            _rb.velocity = v;

            // Rotate transform back to (0,0,0)
            if (controlTaken)
            {
                modelVisual.localRotation = Quaternion.Lerp(
                    modelVisual.localRotation,
                    Quaternion.identity,
                    rotationReturnSpeed * Time.deltaTime
                );
            }
            else
            {
                Debug.DrawRay(modelVisual.position, _rb.velocity * 50, Color.blue, 1f);
                modelVisual.forward = _rb.velocity;
            }
            
        }

        private void BoardGliderDisabler()
        {
            if (!useBoardGliderDisabler) return;

            if (!_isOnWater && !_isOnGround)
            {
                if (!gliderHolder.activeSelf)
                    gliderHolder.SetActive(true);
                if (boardsHolder.activeSelf)
                    boardsHolder.SetActive(false);
            }
            else
            {
                if (gliderHolder.activeSelf)
                    gliderHolder.SetActive(false);
                if (!boardsHolder.activeSelf)
                    boardsHolder.SetActive(true);
            }
        }

        [SerializeField]private bool controlTaken = false;
        public bool IsControlTaken => controlTaken;
        public void LaunchProjectile(Vector3 force)
        {
            if (IsLaunched) return;

            IsLaunched = true;
            SetToKinematic(false);

            OnLaunched?.Invoke();

            animator.SetTrigger(FlyIdle);

            _rb.AddForce(force, ForceMode.Impulse);
            controlTaken = false;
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

        public bool UsingBooster = false;
        private IEnumerator ApplyForceRoutine(Vector3 force, float duration, ForceMode forceMode)
        {
            float elapsed = 0f;

            while (elapsed < duration)
            {
                UsingBooster = true;
                _rb.AddForce(force, forceMode);
                UsingBoosterEvent?.Invoke();
                elapsed += Time.fixedDeltaTime;
                yield return new WaitForFixedUpdate();
            }

            UsingBooster = false;
            UsingBoosterEvent?.Invoke();
        }
        
        private void SetToKinematic(bool state)
        {
            _rb.isKinematic = state;
        }

        public Rigidbody GetRigidbody() => _rb;

        public Transform GetRagdollRoot() => ragdollRootRb.transform;

        public float GetProjectileVelocity() => ProjectileVelocityMagnitude;
        
        public Transform GetModelVisual() => modelVisual;
    }
}
