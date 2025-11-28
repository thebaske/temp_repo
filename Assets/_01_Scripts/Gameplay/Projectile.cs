using System;
using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Projectile : MonoBehaviour
    {
        [Header("Settings")]
        public float moveSpeed = 10f;
        
        public bool IsAirborne { get; set; }

        private InputManager _inputManager;
        private Rigidbody _rb;
        private bool _isDragging;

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
            IsAirborne = false;
        }

        private void FixedUpdate()
        {
            if (!IsAirborne && !_isDragging) return;
            
            float screenX = _inputManager.ScreenPosition.x;
            float horizontal = (screenX / Screen.width) * 2f - 1f;

            _rb.velocity = new Vector3(horizontal * moveSpeed, _rb.velocity.y, _rb.velocity.z);
        }

        public void SetToKinematic(bool state)
        {
            _rb.isKinematic = state;
        }

        public void LaunchProjectile(Vector3 direction, float forceAmount)
        {
            IsAirborne = true;
            SetToKinematic(false);
            
            _rb.velocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
            
            _rb.AddForce(direction.normalized * forceAmount, ForceMode.Impulse);
        }
        
        public Rigidbody GetRigidbody() => _rb;
    }
}
