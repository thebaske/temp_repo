using UnityEngine;

namespace _00_Scriptables.Gameplay.GameplaySettings
{
    [System.Serializable]
    public class VelocityUsageSettings
    {
        [Header("Slope Settings")]
        [Tooltip("Maximum slope angle for velocity bonus/penalty")]
        public float maxSlopeAngle = 45f;
        [Tooltip("Percentage bonus when going downhill (0.05 = 5%)")]
        public float downhillBoostPercent = 0.05f;
        [Tooltip("Percentage penalty when going uphill (0.10 = 10%)")]
        public float uphillPenaltyPercent = 0.10f;
        // [Tooltip("Slope detection distance")]
        // public float slopeDetectionDistance = 3f;

        [Header("Air DiveSettings")]
        [SerializeField]public float minMaxDiveBoost;
        [SerializeField] public float verticalForwardExchangeRatioSpeed = 3f;

        [Header("Pitch Flight Model")]
        [Tooltip("Maximum pitch angle in degrees (nose up/down)")]
        public float maxPitchAngle = 30f;

        [Tooltip("How fast momentum capacity drains per second when pitching up at max angle")]
        public float pitchDrainRate = 80f;

        [Tooltip("How fast momentum capacity recovers per second when pitching down at max angle")]
        public float pitchRecoveryRate = 60f;

        [Tooltip("Curve mapping pitch intensity (0=level, 1=max angle) to drain multiplier.\nSteeper curve = gentle at small angles, aggressive at extremes")]
        public AnimationCurve pitchDrainCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Tooltip("Curve mapping pitch intensity (0=level, 1=max angle) to recovery multiplier")]
        public AnimationCurve pitchRecoveryCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Tooltip("Velocity capacity ratio (0-1 of launch speed) below which stall begins")]
        [Range(0.05f, 0.5f)]
        public float stallThreshold = 0.15f;

        [Tooltip("Downward force applied during stall")]
        public float stallDropForce = 25f;

        [Tooltip("Drive force multiplier during stall (0 = no forward push, 0.1 = 10%)")]
        [Range(0f, 0.5f)]
        public float stallDriveMultiplier = 0.05f;

        [Tooltip("Joystick Y deadzone - below this value pitch is not applied")]
        [Range(0.05f, 0.3f)]
        public float pitchDeadzone = 0.1f;


        [Header("Velocity Preservation Curve")]
        [Tooltip(
            "Curve defining how velocity preservation changes based on current speed.\nX: Velocity ratio (0-1, where 1 = initial launch speed)\nY: Preservation coefficient (1 = normal spend, 0 = max spend)\nExample: At high speed (X=1), Y should be ~1 (preserve well). At low speed (X=0.1), Y should be ~0.2 (spend fast)")]
        public AnimationCurve velocityPreservationCurve;
        
        
    }
}
