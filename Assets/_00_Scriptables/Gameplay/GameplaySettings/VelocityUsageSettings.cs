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


        [Header("Velocity Preservation Curve")]
        [Tooltip(
            "Curve defining how velocity preservation changes based on current speed.\nX: Velocity ratio (0-1, where 1 = initial launch speed)\nY: Preservation coefficient (1 = normal spend, 0 = max spend)\nExample: At high speed (X=1), Y should be ~1 (preserve well). At low speed (X=0.1), Y should be ~0.2 (spend fast)")]
        public AnimationCurve velocityPreservationCurve;
        
        
    }
}
