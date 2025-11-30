using System;
using _01_Scripts.Managers;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Projectile : MonoBehaviour
    {
        [Header("References")] 
        [SerializeField] private RagdollActivator ragdollActivator;
        
        [Header("Settings")] 
        [SerializeField] private float flyCamActivateDelayAfterLaunch;
        [SerializeField] private float velocityThresholdToActivateRagdoll;
        [ShowInInspector, ReadOnly] private float _velocityDisplay; 
        
        [Header("Fly Settings")]
        public float turnStrength = 80f;
        public float tiltAmount = 25f;
        public float tiltSpeed = 5f;
        public float steerSharpness = 2f;
        
        public bool IsAirborne { get; set; }

        private InputManager _inputManager;
        private Rigidbody _rb;
        private bool _isDragging;
        private bool _canCheckCrash;

        private void Awake()
        {
            _inputManager = InputManager.Instance;
            _rb = GetComponent<Rigidbody>();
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
            Debug.LogWarning($"Collided with {collision.gameObject.name}");
            _canCheckCrash = true;

            // Only end airborne state if it's NOT water
            if (!collision.gameObject.CompareTag("Water"))
            {
                IsAirborne = false;
            }
        }

        private void FixedUpdate()
        {
            _velocityDisplay = _rb.velocity.magnitude;

            if (_canCheckCrash && _rb.velocity.magnitude < velocityThresholdToActivateRagdoll)
            {
                ragdollActivator.ActivateRagdoll();
            }
            
            ControlFlying();
        }

        private void ControlFlying()
        {
            if (!IsAirborne || !_isDragging) return;

            float screenX = _inputManager.ScreenPosition.x;
            float horizontal = (screenX / Screen.width) * 2f - 1f;
            
            // Rotate like a plane (turning)
            float turnAmount = horizontal * turnStrength * Time.fixedDeltaTime;
            transform.Rotate(0f, turnAmount, 0f, Space.World);

            // tilt (lean)
            float targetTiltZ = -horizontal * tiltAmount;

            Quaternion targetRotation = Quaternion.Euler(
                transform.eulerAngles.x,
                transform.eulerAngles.y,
                targetTiltZ
            );

            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                targetRotation,
                tiltSpeed * Time.fixedDeltaTime
            );
            
            float speed = _rb.velocity.magnitude;
            
            // steer velocity toward forward dir using current speed
            Vector3 desiredVelocity = transform.forward * speed;

            _rb.velocity = Vector3.Lerp(
                _rb.velocity,
                desiredVelocity,
                steerSharpness * Time.fixedDeltaTime
            );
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

            DOVirtual.DelayedCall(flyCamActivateDelayAfterLaunch, () =>
            {
                CamController.Instance.UseFlyCam();
            }, false);
        }
        
        public Rigidbody GetRigidbody() => _rb;
    }
}
