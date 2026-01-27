using System;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class SteerLean : MonoBehaviour
    {
        [SerializeField] private Transform modelRoot;
        [SerializeField] private Transform boardAndGliderRoot;
        public float maxLeanAngle = 25f;
        public float leanSmoothing = 8f;

        // This is set by Projectile script
        [HideInInspector] public float steerInput;

        private Quaternion _baseRot;
        private Quaternion _newValue;

        private Projectile _projectile;

        private void Start()
        {
            _baseRot = modelRoot.localRotation;
            _newValue = _baseRot;
            
            _projectile = Projectile.Instance;
            _projectile.OnCrashed += OnCrashed;
        }

        private void OnDisable()
        {
            _projectile.OnCrashed -= OnCrashed;
        }

        private void OnCrashed()
        {
            enabled = false;
        }

        private void LateUpdate()
        {
            steerInput = _projectile.HorizontalInput;
            
            float lean = -steerInput * maxLeanAngle;

            Quaternion target = _baseRot * Quaternion.Euler(0f, 0f, lean); // Lean on Z axis

            _newValue = Quaternion.Slerp(_newValue, target, Time.deltaTime * leanSmoothing);

            modelRoot.localRotation = _newValue;
            boardAndGliderRoot.localRotation = _newValue;
        }
    }
}