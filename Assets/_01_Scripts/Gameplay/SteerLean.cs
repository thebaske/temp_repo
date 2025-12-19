using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class SteerLean : MonoBehaviour
    {
        public Transform spineBone;
        public float maxLeanAngle = 25f;
        public float leanSmoothing = 8f;

        // This is set by Projectile script
        [HideInInspector] public float steerInput;

        private Quaternion _baseRot;
        private Quaternion _newValue;

        private void Start()
        {
            _baseRot = spineBone.localRotation;
            _newValue = _baseRot;
        }

        private void LateUpdate()
        {
            float lean = -steerInput * maxLeanAngle;

            Quaternion target = _baseRot * Quaternion.Euler(0f, 0f, lean); // Lean on Z axis

            _newValue = Quaternion.Slerp(_newValue, target, Time.deltaTime * leanSmoothing);

            spineBone.localRotation = _newValue;
        }
    }
}