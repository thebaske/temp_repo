using System;
using System.Collections.Generic;
using _01_Scripts.Managers;
using BasicCore.Helpers.TrackValue;
using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Projectile : MonoBehaviour
    {
        private static readonly int Bump = Animator.StringToHash("Bump");
        private static readonly int FlyIdle = Animator.StringToHash("FlyIdle");

        [Header("References General")]
        public RagdollActivator ragdollActivator;
        [SerializeField] private SteerLean spineLean;
        [SerializeField] private List<Transform> visualsForRoll;
        [SerializeField] private Transform modelVisual;
        [SerializeField] private Animator animator;
        [Header("Reference physics")]
        [SerializeField] private Collider projectileCollider;
        [SerializeField] private Rigidbody ragdollRootRb;

        [Header("Layers")]
        [SerializeField] private LayerMask environmentLayer;
        [SerializeField] private LayerMask waterLayer;
        [SerializeField] private LayerMask groundLayer;

        [Header("Upgrades")]
        [SerializeField] private GliderUpgrade gliderUpgrade;
        [SerializeField] private BoardUpgrade boardUpgrade;

        [Header("Settings")]
        [SerializeField] private float flyCamActivateDelayAfterLaunch = 0.2f;
        [SerializeField] private float velocityThresholdToActivateRagdoll = 3f;

        [SerializeField] private float ragdollStopVelocityThreshold;
        [SerializeField] private float upVelocityChangeForBumpAnim;
        [SerializeField] private float downVelocityAmountForBumpAnim;

        [Header("Fly Settings")]
        public float turnStrength = 80f;
        public float tiltAmount = 25f;
        public float tiltSpeed = 5f;

        [Header("Fly Settings New")]
        public float moveHorizontalStrength;

        [Header("Roll Settings")]
        public float minRollSpeed = 90f;
        public float maxRollSpeed = 720f;

        public bool IsLaunched { get; set; }
        public bool HasCrashed { get; private set; }
        [TrackValue] public Vector3 ProjectileVelocity { get; private set; }
        [TrackValue] public float ProjectileVelocityMagnitude { get; private set; }
        [TrackValue] public float RagdollVelocity { get; private set; }

        // Private
        private InputManager _inputManager;
        private Rigidbody _rb;
        private bool _isDragging;
        private bool _canCheckCrash;
        private bool _isOnWater;
        private bool _isOnGround;
        private bool _hasStoppedAfterCrash;
        private bool _isRolling;
        private float _accumulatedRollingDegrees;
        private float _rbYVelocityMinBeforeCollision;
        private float _lastRbYUpVelocity;
        private bool _rbYVelocityUp;
        private float _currentOffset;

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
            _isDragging = true;

            // Reset offset state when player starts steering (prevents sudden snap)
            _currentOffset = 0f;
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
                //_soundManager.PlayGroundHitSfx();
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
                   // _soundManager.PlayWaterHitSfx();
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
                   // _soundManager.PlayGroundHitSfx();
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
                AirTimeDisplay.Instance.StartDisplay();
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

            ApplyRolling();

            NewControlFlyingWithModelTurning();
        }

        private void ApplyAirborneBoost()
        {
            if (_isOnGround || _isOnWater) return;

            // Up boost
            _rb.AddForce(Vector3.up * gliderUpgrade.GetUplift(), ForceMode.Acceleration);

            // Temp Up boost
            _rb.AddForce(Vector3.up * gliderUpgrade.GetAirborneTimedBoost(), ForceMode.Acceleration);

            // Forward boost
            Vector3 flatForward = transform.forward;
            flatForward.y = 0f;
            flatForward.Normalize();

            _rb.AddForce(flatForward * gliderUpgrade.GetAirborneForwardBoost(), ForceMode.Acceleration);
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

            _rb.drag = boardUpgrade.GetBaseSurfaceDrag();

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

            _rb.AddForce(flatForward * boardUpgrade.GetForwardTimedBoost(), ForceMode.Acceleration);
        }

        private void ApplyBoardDrag()
        {
            // Airborne (not on water / not grounded): use air drag
            if (!_isOnWater && !_isOnGround)
            {
                _rb.drag = boardUpgrade.GetBaseAirDrag();
            }
            else
            {
                _rb.drag = boardUpgrade.GetCalculatedSurfaceDrag();
            }
        }
        
        private void NewControlFlyingWithModelTurning()
        {
            if (!IsLaunched || !_isDragging) return;
            if (_rb.isKinematic) return;

            // 1) Read input left/right
            float screenX = _inputManager.ScreenPosition.x;
            float horizontal = (screenX / Screen.width) * 2f - 1f;
            var clampHorizontal = Mathf.Clamp(horizontal, -1f, 1f);

            Vector3 force = new Vector3(clampHorizontal * ProjectileVelocity.z * moveHorizontalStrength, 0f, 0f);
            
            if (!_isRolling)
                spineLean.steerInput = horizontal;
            
            _rb.AddForce(force, ForceMode.Acceleration);
            
            // 2) Turn around Y only (like a plane)
            float turnAmount = clampHorizontal * turnStrength * Time.fixedDeltaTime;
            modelVisual.Rotate(0f, turnAmount, 0f, Space.World);

            // 3) Tilt (lean) visually, but don't let X tilt go wild
            float targetTiltZ = -clampHorizontal * tiltAmount;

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

        private void ApplyRolling()
        {
            if (!_isRolling || HasCrashed) return;

            float distToGround = DistanceToGround();

            // Estimated time before impact
            float downwardSpeed = Mathf.Abs(_rb.velocity.y);
            float tToImpact = downwardSpeed > 0.1f ? (distToGround / downwardSpeed) : 999f;

            // Determine how much rotation is left
            float remaining = Mathf.Max(360f - _accumulatedRollingDegrees, 0f);

            // Calculate required rotation speed to finish before ground
            float requiredSpeed =
                tToImpact > 0.01f ? (remaining / tToImpact) : maxRollSpeed;

            // Clamp speed
            float finalSpeed = Mathf.Clamp(requiredSpeed, minRollSpeed, maxRollSpeed);

            // Rotate
            float delta = finalSpeed * Time.fixedDeltaTime;

            foreach (Transform visual in visualsForRoll)
            {
                visual.Rotate(delta, 0f, 0f, Space.Self);
            }
            _accumulatedRollingDegrees += delta;

            // 7) Stop when done
            if (_accumulatedRollingDegrees >= 360f)
                EndRoll();
        }

        float DistanceToGround()
        {
            // Raycast down infinitely
            if (Physics.Raycast(_rb.position, Vector3.down, out RaycastHit hit, Mathf.Infinity, waterLayer))
                return hit.distance;

            if (Physics.Raycast(_rb.position, Vector3.down, out hit, Mathf.Infinity, groundLayer))
                return hit.distance;

            return Mathf.Infinity; // no ground found
        }

        public void StartRoll()
        {
            if (_isRolling) return;

            _isRolling = true;
            _accumulatedRollingDegrees = 0f;
        }

        private void EndRoll()
        {
            _isRolling = false;
            _accumulatedRollingDegrees = 0f;
        }

        public void LaunchProjectile(Vector3 force)
        {
            if (IsLaunched) return;

            IsLaunched = true;
            SetToKinematic(false);

            OnLaunched?.Invoke();

            animator.SetTrigger(FlyIdle);

            _rb.AddForce(force, ForceMode.Impulse);

            DOVirtual.DelayedCall(flyCamActivateDelayAfterLaunch, () =>
            {
                CamController.Instance.UseFlyCam();
            }, false).SetLink(gameObject);
        }

        private void SetToKinematic(bool state)
        {
            _rb.isKinematic = state;
        }

        public Rigidbody GetRigidbody() => _rb;

        public Transform GetRagdollRoot() => ragdollRootRb.transform;

        public float GetProjectileVelocity() => ProjectileVelocityMagnitude;
    }
}
