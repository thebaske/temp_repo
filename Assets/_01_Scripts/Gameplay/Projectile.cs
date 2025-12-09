using System;
using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Managers;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Projectile : MonoBehaviour
    {
        [Header("References General")]
        [SerializeField] private RagdollActivator ragdollActivator;
        [SerializeField] private SteerLean spineLean;
        [SerializeField] private SimpleHandGrip handGrip;
        [SerializeField] private Rigidbody ragdollRootRb;
        [SerializeField] private ParticleSystem waterSurfaceParticleLeft;
        [SerializeField] private ParticleSystem waterSurfaceParticleRight;
        
        [Header("Layers")] 
        [SerializeField] private LayerMask environmentLayer;
        [SerializeField] private LayerMask waterLayer;
        [SerializeField] private LayerMask groundLayer;
        
        [Header("Settings")]
        [SerializeField] private float flyCamActivateDelayAfterLaunch = 0.2f;
        [SerializeField] private float velocityThresholdToActivateRagdoll = 3f;
        [ShowInInspector, ReadOnly] private float _velocityDisplay;
        [ShowInInspector, ReadOnly] private float _ragdollVelocityDisplay;
        [SerializeField] private float ragdollStopVelocityThreshold;
        
        [Header("Fly Settings")]
        public float turnStrength = 80f;
        public float tiltAmount = 25f;
        public float tiltSpeed = 5f;
        public float steerSharpness = 2f;

        public bool IsAirborne { get; set; }

        // Private
        private InputManager _inputManager;
        private UpgradesManager _upgradesManager;
        private Rigidbody _rb;
        private bool _isDragging;
        private bool _canCheckCrash;
        private bool _isOnWater;
        private bool _isOnGround;
        private bool _hasCrashed;
        private bool _hasStoppedAfterCrash;
        private float _gliderBoostTimeRemaining;
        
        private ParticleSystem.EmissionModule emission1;
        private ParticleSystem.EmissionModule emission2;
        
        // Events
        public Action OnCrashed;
        public Action OnCrashStopped;
        
        public static Projectile Instance { get; private set; } 
        
        private void Awake()
        {
            Instance = this;
            
            _inputManager = InputManager.Instance;
            _rb = GetComponent<Rigidbody>();
        }

        private void Start()
        {
            _upgradesManager = UpgradesManager.Instance;
            
            handGrip.SetActive(true);

            emission1 = waterSurfaceParticleLeft.emission;
            emission2 = waterSurfaceParticleRight.emission;
            waterSurfaceParticleLeft.Play();
            waterSurfaceParticleRight.Play();
            emission1.enabled = false;
            emission2.enabled = false;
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
            if (IsAirborne)
                _isDragging = true;
        }

        private void OnPressEnd(Vector2 value)
        {
            _isDragging = false;
        }

        private void OnCollisionEnter(Collision collision)
        {
            // Crash
            if (collision.gameObject.layer.IsInMask(environmentLayer))
            {
                Crash();
            }
            else if (collision.gameObject.layer.IsInMask(waterLayer))
            {
                _isOnWater = true;
                HandleWaterEnter();
                _canCheckCrash = true;
            }
            else if (collision.gameObject.layer.IsInMask(groundLayer))
            {
                _isOnGround = true;
                _canCheckCrash = true;
            }
        }

        private void OnCollisionExit(Collision collision)
        {
            if (collision.gameObject.layer.IsInMask(waterLayer))
            {
                _isOnWater = false;
                HandleWaterExit();
            }
            else if (collision.gameObject.layer.IsInMask(groundLayer))
            {
                _isOnGround = false;
            }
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
            emission1.enabled = active;
            emission2.enabled = active;
        }

        private void FixedUpdate()
        {
            _velocityDisplay = _rb.velocity.magnitude;

            if (_hasCrashed)
            {
                if (!_hasStoppedAfterCrash)
                {
                    _ragdollVelocityDisplay = ragdollRootRb.velocity.magnitude;

                    if (_ragdollVelocityDisplay < ragdollStopVelocityThreshold)
                    {
                        _hasStoppedAfterCrash = true;
                        OnCrashStopped?.Invoke();
                    }
                }
                
                return;
            }
            
            // trigger ragdoll once when we slow down enough
            if (_canCheckCrash && !_hasCrashed && _rb.velocity.magnitude < velocityThresholdToActivateRagdoll)
            {
                Crash();
            }

            // GLIDER LIFT BOOST (AIR TIME) // only true air, not sliding on water
            ApplyGliderLiftBoost();

            // AIRBORNE SPEED BOOST
            ApplyAirborneBoost();

            ApplyBoardDrag();

            ControlFlying();
        }

        private void ApplyGliderLiftBoost()
        {
            if (IsAirborne && !_rb.isKinematic && !_isOnWater && !_isOnGround && _gliderBoostTimeRemaining > 0f)
            {
                _gliderBoostTimeRemaining -= Time.fixedDeltaTime;

                float liftAccel = _upgradesManager.GetCalculatedGliderLift();
                if (liftAccel > 0f)
                {
                    _rb.AddForce(Vector3.up * liftAccel, ForceMode.Acceleration);
                }
            }
        }

        private void ApplyAirborneBoost()
        {
            if (IsAirborne && !_rb.isKinematic)
            {
                // horizontal forward
                Vector3 flatForward = transform.forward;
                flatForward.y = 0f;
                flatForward.Normalize();

                float boost = _upgradesManager.GetAirborneForwardBoost();
                _rb.AddForce(flatForward * boost, ForceMode.Acceleration);
            }
        }
        
        private void Crash()
        {
            _hasCrashed = true;
            
            handGrip.SetActive(false);
            
            ragdollActivator.ActivateRagdoll();
            PlaySideWaterParticles(false);
            
            _rb.drag = _upgradesManager.GetBaseSurfaceDrag();
            
            OnCrashed?.Invoke();
        }

        private void ApplyBoardDrag()
        {
            // Airborne (not on water / not grounded): use air drag
            if (IsAirborne && !_isOnWater && !_isOnGround)
            {
                _rb.drag = _upgradesManager.GetBaseAirDrag();
            }
            else
            {
                _rb.drag = _upgradesManager.GetCalculatedSurfaceDrag();
            }
        }

        private void ControlFlying()
        {
            if (!IsAirborne || !_isDragging) return;
            if (_rb.isKinematic) return;

            // 1) Read input left/right
            float screenX = _inputManager.ScreenPosition.x;
            float horizontal = (screenX / Screen.width) * 2f - 1f;
            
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

        public void SetToKinematic(bool state)
        {
            _rb.isKinematic = state;
        }

        public void LaunchProjectile(Vector3 force)
        {
            if (IsAirborne) return;

            IsAirborne = true;
            SetToKinematic(false);

            _rb.AddForce(force, ForceMode.Impulse);

            // start glider boost window based on glider level
            _gliderBoostTimeRemaining = Mathf.Max(0f, _upgradesManager.GetGliderBoostDuration());

            handGrip.SetActive(true);

            DOVirtual.DelayedCall(flyCamActivateDelayAfterLaunch, () =>
            {
                CamController.Instance.UseFlyCam();
            }, false);
        }

        public Rigidbody GetRigidbody() => _rb;
        
        public Transform GetRagdollRoot() => ragdollRootRb.transform;
    }
}
