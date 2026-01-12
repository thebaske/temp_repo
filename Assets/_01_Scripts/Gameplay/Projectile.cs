using System;
using System.Collections.Generic;
using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Managers;
using BasicCore.Helpers.TrackValue;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace _01_Scripts.Gameplay
{
    public class Projectile : MonoBehaviour
    {
        public enum Choice
        {
            OldFly,
            NewFly,
            VladaNewFly,
            NewFlyWithModelTurning,
        }
        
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
        [Header("Reference Other")]
        [SerializeField] private ParticleSystem waterSurfaceParticleLeft;
        [SerializeField] private ParticleSystem waterSurfaceParticleRight;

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
        public float steerSharpness = 2f;

        [Header("Fly Settings New")]
        [EnumToggleButtons]public Choice choice;
        public float moveHorizontalStrength;

        [Header("Roll Settings")]
        public float minRollSpeed = 90f;
        public float maxRollSpeed = 720f;

        [Header("Lane Steering Stable (Sled Surfer)")]
        public float maxSideOffset = 6f;
        public float steerRangeScreenPercent = 0.30f;
        public bool recenterWhenMaxed = true;
        public float inputDeadzone = 0.03f;

        // PD tuning
        public float sideSpring = 30f;     // how strongly it wants the target offset
        public float sideDamping = 12f;    // kills oscillation / "bananas"
        public float maxSideSpeed = 18f;   // hard cap on lateral speed

        [Header("Speed Scaling")]
        public float steerMinSpeed = 8f;          // below this, steering is weakest
        public float steerMaxSpeed = 55f;         // at/above this, full steering
        public float minSteerMultiplier = 0.25f;  // steering strength at low speed (0.15–0.45 typical)
        public float springPower = 1.6f;          // curve shaping (1 = linear, >1 more “late ramp”)

        [Header("Sound")]
        [SerializeField] private float fadeSpeed = 10f;

        public bool IsLaunched { get; set; }
        public bool HasCrashed { get; private set; }
        [TrackValue] public Vector3 ProjectileVelocity { get; private set; }
        [TrackValue] public float ProjectileVelocityMagnitude { get; private set; }
        [TrackValue] public float RagdollVelocity { get; private set; }

        // Private
        private InputManager _inputManager;
        private SoundManager _soundManager;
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
        private float _dragStartX;
        private float _currentOffset;


        private ParticleSystem.EmissionModule _emission1;
        private ParticleSystem.EmissionModule _emission2;

        public enum SurfaceType
        {
            Air,
            Water,
            Sand
        }

        private SurfaceType _targetSurface = SurfaceType.Air;
        private float waterVol;
        private float sandVol;
        private float airVol;

        // Events
        public Action OnCrashed;
        public Action OnCrashStopped;
        public Action OnLaunched;

        [SerializeField] private UnityEvent OnLaunchedUnityEvent;
        [SerializeField] private UnityEvent OnCrashedUnityEvent;
        [SerializeField] private UnityEvent OnCrashStoppedUnityEvent;

        public static Projectile Instance { get; private set; }

        private void Awake()
        {
            Instance = this;

            _inputManager = InputManager.Instance;
            _soundManager = SoundManager.Instance;
            _rb = GetComponent<Rigidbody>();
        }

        private void Start()
        {
            _soundManager.GetWaterSoundController().SetVolume(0f);
            _soundManager.GetSandSoundController().SetVolume(0f);
            _soundManager.GetAirborneSoundController().SetVolume(0f);

            SetToKinematic(true);

            _emission1 = waterSurfaceParticleLeft.emission;
            _emission2 = waterSurfaceParticleRight.emission;
            waterSurfaceParticleLeft.Play();
            waterSurfaceParticleRight.Play();
            _emission1.enabled = false;
            _emission2.enabled = false;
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
            _dragStartX = _inputManager.ScreenPosition.x;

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
                HandleWaterEnter();
                _canCheckCrash = true;
                ChangeSurface(SurfaceType.Water);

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
                ChangeSurface(SurfaceType.Sand);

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
                HandleWaterExit();
                ChangeSurface(SurfaceType.Air);
            }
            else if (collision.gameObject.layer.IsInMask(groundLayer))
            {
                _isOnGround = false;
                ChangeSurface(SurfaceType.Air);
            }

            if (!_isOnWater && !_isOnGround)
                AirTimeDisplay.Instance.StartDisplay();
        }

        private void ChangeSurface(SurfaceType surfaceType)
        {
            _targetSurface = surfaceType;
        }

        private void HandleWaterEnter()
        {
            PlaySideWaterParticles(true);
        }

        private void HandleWaterExit()
        {
            PlaySideWaterParticles(false);
        }

        private void PlaySideWaterParticles(bool active)
        {
            _emission1.enabled = active;
            _emission2.enabled = active;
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
                    OnCrashStoppedUnityEvent?.Invoke();
                }

                return;
            }

            UpdateVolumes();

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

            switch (choice)
            {
                case Choice.OldFly:
                    ControlFlying();
                    break;
                case Choice.VladaNewFly:
                    NewControlFlyingVlada();
                    break;
                case Choice.NewFly:
                    NewControlFlying();
                    break;
                case Choice.NewFlyWithModelTurning:
                    NewControlFlyingWithModelTurning();
                    break;
            }
        }

        private void UpdateVolumes()
        {
            float waterTarget = _targetSurface == SurfaceType.Water ? 1f : 0f;
            float sandTarget = _targetSurface == SurfaceType.Sand ? 1f : 0f;
            float airTarget = _targetSurface == SurfaceType.Air ? 1f : 0f;

            waterVol = Mathf.MoveTowards(waterVol, waterTarget, fadeSpeed * Time.deltaTime);
            sandVol = Mathf.MoveTowards(sandVol, sandTarget, fadeSpeed * Time.deltaTime);
            airVol = Mathf.MoveTowards(airVol, airTarget, fadeSpeed * Time.deltaTime);

            _soundManager.GetWaterSoundController().SetVolume(waterVol);
            _soundManager.GetSandSoundController().SetVolume(sandVol);
            _soundManager.GetAirborneSoundController().SetVolume(airVol);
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

            PlaySideWaterParticles(false);

            _rb.drag = boardUpgrade.GetBaseSurfaceDrag();

            _soundManager.GetWaterSoundController().SetVolume(0f);
            _soundManager.GetSandSoundController().SetVolume(0f);
            _soundManager.GetAirborneSoundController().SetVolume(0f);

            AirTimeDisplay.Instance.StopDisplay();

            HasCrashed = true;

            OnCrashed?.Invoke();
            OnCrashedUnityEvent?.Invoke();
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

        private void ControlFlying()
        {
            if (!IsLaunched || !_isDragging) return;
            if (_rb.isKinematic) return;

            // 1) Read input left/right
            float screenX = _inputManager.ScreenPosition.x;
            float horizontal = (screenX / Screen.width) * 2f - 1f;

            if (!_isRolling)
                spineLean.steerInput = horizontal;

            // 2) Turn around Y only (like a plane)
            float turnAmount = horizontal * turnStrength * Time.fixedDeltaTime;
            transform.Rotate(0f, turnAmount, 0f, Space.World);

            // 3) Tilt (lean) visually, but don't let X tilt go wild
            float targetTiltZ = -horizontal * tiltAmount;

            // keep yaw (Y), force pitch (X) to 0 to avoid nose-up/nose-down madness
            float currentYaw = transform.eulerAngles.y;
            Quaternion targetRotation = Quaternion.Euler(
                0f,              // force flat pitch in world space
                currentYaw,
                targetTiltZ
            );

            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                targetRotation,
                tiltSpeed * Time.fixedDeltaTime
            );

            // 4) Steer HORIZONTAL velocity only (XZ), keep current vertical speed
            Vector3 vel = _rb.velocity;

            // horizontal velocity (on XZ plane)
            Vector3 horizVel = new Vector3(vel.x, 0f, vel.z);
            float speed = horizVel.magnitude;

            if (speed > 0.01f)
            {
                // only use horizontal forward direction
                Vector3 flatForward = transform.forward;
                flatForward.y = 0f;
                flatForward.Normalize();

                Vector3 desiredHorizVel = flatForward * speed;

                // steer horizontal part toward forward
                Vector3 newHorizVel = Vector3.Lerp(
                    horizVel,
                    desiredHorizVel,
                    steerSharpness * Time.fixedDeltaTime
                );

                _rb.velocity = new Vector3(newHorizVel.x, vel.y, newHorizVel.z);
            }
        }
        
        private void NewControlFlying()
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

        private void NewControlFlyingVlada()
        {
            if (!IsLaunched || !_isDragging) return;
            if (_rb.isKinematic) return;

            /* =======================
             * 1) RELATIVE DRAG INPUT
             * ======================= */
            float screenX = _inputManager.ScreenPosition.x;
            float steerPixels = Mathf.Max(1f, Screen.width * steerRangeScreenPercent);

            float delta = screenX - _dragStartX;
            float input = Mathf.Clamp(delta / steerPixels, -1f, 1f);
            if (Mathf.Abs(input) < inputDeadzone) input = 0f;

            // Prevent "stuck at edge" feeling
            if (recenterWhenMaxed && Mathf.Abs(input) > 0.98f)
                _dragStartX = screenX - Mathf.Sign(delta) * steerPixels;

            // Visuals only
            if (!_isRolling)
                spineLean.steerInput = input;

            /* =======================
             * 2) BUILD TRAVEL BASIS
             * ======================= */
            Vector3 v = _rb.velocity;
            Vector3 horiz = new Vector3(v.x, 0f, v.z);
            float speed = horiz.magnitude;
            if (speed < 0.01f) return;

            Vector3 forward = horiz / speed;
            Vector3 right = Vector3.Cross(Vector3.up, forward);

            float forwardVel = Vector3.Dot(horiz, forward);
            float currentLatVel = Vector3.Dot(horiz, right);

            /* =======================
             * 3) TARGET OFFSET (LANE)
             * ======================= */
            float targetOffset = input * maxSideOffset;

            /* =======================
             * 4) SPEED-BASED SCALING
             * ======================= */
            float speed01 = Mathf.InverseLerp(
                steerMinSpeed,
                steerMaxSpeed,
                Mathf.Abs(forwardVel)
            );

            speed01 = Mathf.Pow(speed01, springPower);

            float steerMul = Mathf.Lerp(minSteerMultiplier, 1f, speed01);

            float spring = sideSpring * steerMul;
            float damping = sideDamping * steerMul;

            /* =======================
             * 5) PD CONTROLLER
             * ======================= */
            float error = targetOffset - _currentOffset;

            float latAccel =
                (error * spring) -
                (currentLatVel * damping);

            float desiredLatVel =
                currentLatVel + latAccel * Time.fixedDeltaTime;

            float sideSpeedCap = Mathf.Lerp(
                maxSideSpeed * minSteerMultiplier,
                maxSideSpeed,
                speed01
            );

            desiredLatVel = Mathf.Clamp(
                desiredLatVel,
                -sideSpeedCap,
                sideSpeedCap
            );

            /* =======================
             * 6) APPLY VELOCITY
             * ======================= */
            Vector3 newHoriz =
                forward * forwardVel +
                right * desiredLatVel;

            _rb.velocity = new Vector3(
                newHoriz.x,
                v.y,
                newHoriz.z
            );

            /* =======================
             * 7) INTEGRATE OFFSET
             * ======================= */
            _currentOffset = Mathf.Clamp(
                _currentOffset + desiredLatVel * Time.fixedDeltaTime,
                -maxSideOffset,
                maxSideOffset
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
            OnLaunchedUnityEvent?.Invoke();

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
