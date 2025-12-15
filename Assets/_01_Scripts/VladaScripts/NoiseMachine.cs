using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class SpeedNoiseReactor : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("Rigidbody whose speed we read (usually the projectile root).")]
        public Rigidbody sourceRb;

        [Tooltip("Transform to shake (visual-only target).")]
        public Transform visualTarget;

        [Header("Speed Settings")]
        [Tooltip("Below this speed, no shake is applied.")]
        public float minSpeed = 5f;

        [Tooltip("At this speed and above, shake reaches full amplitude.")]
        public float maxSpeed = 40f;

        [Tooltip("Higher values make high-speed vibration much more aggressive.")]
        public float intensityPower = 2f;

        [Header("Position Noise")]
        public float positionAmplitude = 0.05f;
        public float positionFrequency = 10f;
        public Vector3 positionAxisMultiplier = new Vector3(1f, 0.4f, 0f);

        [Header("Rotation Noise")]
        public float rotationAmplitude = 4f;
        public float rotationFrequency = 8f;
        public Vector3 rotationAxisMultiplier = new Vector3(0.5f, 1f, 0.2f);

        [Header("Space")]
        public bool useLocalSpace = true;

        private Vector3 _baseLocalPos;
        private Quaternion _baseLocalRot;
        private Vector3 _baseWorldPos;
        private Quaternion _baseWorldRot;

        private float _posSeedX;
        private float _posSeedY;
        private float _posSeedZ;
        private float _rotSeedX;
        private float _rotSeedY;
        private float _rotSeedZ;

        private void Awake()
        {
            if (!visualTarget)
                visualTarget = transform;

            if (useLocalSpace)
            {
                _baseLocalPos = visualTarget.localPosition;
                _baseLocalRot = visualTarget.localRotation;
            }
            else
            {
                _baseWorldPos = visualTarget.position;
                _baseWorldRot = visualTarget.rotation;
            }

            // Noise seeds so multiple objects don't shake identically
            _posSeedX = Random.value * 100f;
            _posSeedY = Random.value * 100f + 10f;
            _posSeedZ = Random.value * 100f + 20f;

            _rotSeedX = Random.value * 100f + 30f;
            _rotSeedY = Random.value * 100f + 40f;
            _rotSeedZ = Random.value * 100f + 50f;
        }

        private void LateUpdate()
        {
            if (!sourceRb || !visualTarget)
                return;

            float speed = sourceRb.velocity.magnitude;

            // 1. No shake below threshold
            if (speed <= minSpeed)
            {
                ResetTransform();
                return;
            }

            // 2. Map speed from [minSpeed .. maxSpeed] to [0 .. 1]
            float speed01 = Mathf.Clamp01((speed - minSpeed) / (maxSpeed - minSpeed));

            // 3. Apply intensity curve
            speed01 = Mathf.Pow(speed01, intensityPower);

            // 4. Time-based Perlin noise scroll
            float tPos = Time.time * positionFrequency;
            float tRot = Time.time * rotationFrequency;

            float px = (Mathf.PerlinNoise(tPos + _posSeedX, 0f) - 0.5f) * 2f;
            float py = (Mathf.PerlinNoise(tPos + _posSeedY, 0f) - 0.5f) * 2f;
            float pz = (Mathf.PerlinNoise(tPos + _posSeedZ, 0f) - 0.5f) * 2f;

            float rx = (Mathf.PerlinNoise(tRot + _rotSeedX, 0f) - 0.5f) * 2f;
            float ry = (Mathf.PerlinNoise(tRot + _rotSeedY, 0f) - 0.5f) * 2f;
            float rz = (Mathf.PerlinNoise(tRot + _rotSeedZ, 0f) - 0.5f) * 2f;

            // 5. Amplitude scaling
            Vector3 posOffset = new Vector3(px, py, pz);
            posOffset = Vector3.Scale(posOffset, positionAxisMultiplier);
            posOffset *= positionAmplitude * speed01;

            Vector3 rotOffset = new Vector3(rx, ry, rz);
            rotOffset = Vector3.Scale(rotOffset, rotationAxisMultiplier);
            rotOffset *= rotationAmplitude * speed01;

            // 6. Apply offsets
            if (useLocalSpace)
            {
                visualTarget.localPosition = _baseLocalPos + posOffset;
                visualTarget.localRotation = _baseLocalRot * Quaternion.Euler(rotOffset);
            }
            else
            {
                visualTarget.position = _baseWorldPos + posOffset;
                visualTarget.rotation = _baseWorldRot * Quaternion.Euler(rotOffset);
            }
        }

        private void OnDisable()
        {
            ResetTransform();
        }

        private void ResetTransform()
        {
            if (!visualTarget) return;

            if (useLocalSpace)
            {
                visualTarget.localPosition = _baseLocalPos;
                visualTarget.localRotation = _baseLocalRot;
            }
            else
            {
                visualTarget.position = _baseWorldPos;
                visualTarget.rotation = _baseWorldRot;
            }
        }
    }
}
