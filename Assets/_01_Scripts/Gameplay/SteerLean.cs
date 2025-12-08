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

        private void Start()
        {
            if (spineBone != null)
                _baseRot = spineBone.localRotation;
        }

        private void LateUpdate()
        {
            float lean = -steerInput * maxLeanAngle;

            Quaternion target =
                _baseRot *
                Quaternion.Euler(0f, 0f, lean); // Lean on Z axis

            spineBone.localRotation =
                Quaternion.Slerp(spineBone.localRotation, target, Time.deltaTime * leanSmoothing);
        }
    }
}