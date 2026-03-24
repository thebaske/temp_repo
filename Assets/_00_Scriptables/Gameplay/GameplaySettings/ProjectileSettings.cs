using BasicCore.Helpers.TrackValue;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _00_Scriptables.Gameplay.GameplaySettings
{
    [System.Serializable]
    public class ProjectileSettings
    {
        [SerializeField] public AnimationCurve upgradesDistributionAccrosslevels;
        [SerializeField] public AnimationCurve glideToSpeedDistribution;
        [SerializeField] public AnimationCurve deathSlowdown;
        [SerializeField] public AnimationCurve upliftToAirDropCurveConnection;
        [SerializeField] public float deathSlowdownDuration;
        [Header("Slingshot - Launch Power, min = lvl. 0 max = lvl max")] [SerializeField]
        public Vector2 launchPowerBaseMinMax;

        [Header("Min value is at max level - least influence on initial speed, max value is at start")] 
        
        
        [SerializeField] public Vector2 uplift_Normal_TimeMinMax;
        [SerializeField] public Vector2 uplift_Launch_TimeMinMax;
        [SerializeField] public Vector2 uplift_Launch_ForceMinMax;
        [SerializeField] public Vector2 airDropMinMax;
        [SerializeField] public Vector2 velocitySpendBaseMinMax;
        [SerializeField] public Vector2 waterSpendBaseMinMax;
        [SerializeField] public Vector2 sandSpendBaseMinMax;
        [SerializeField] public Vector2 uphillSpendBaseMinMax;
        [SerializeField] public Vector2 airSpendBaseMinMax;
        [SerializeField] public float jumpPadForceDuration;
        [SerializeField] public Vector2 jumpPadBoostAngle;
        [SerializeField] public float geyserForceDuration;
        [SerializeField] public Vector2 geyserBoostAngle;
        [SerializeField] public Vector2 speedPadBoostAngle;
        [SerializeField] public float speedPadForceDuration;

        [Header("Boosting current speed by this percentate ( 0 = 0%, 1 = 100%) of the current speed")]
        [SerializeField] [Range(0, 1)] public float velocityCapacityAdd;

        [SerializeField] public float minimumAirSpeed = 70;
        [SerializeField] public float glideDistanceCriteria;
        [SerializeField] public float airdropAccumulationSpeed = 1.5f;
        [TrackProperty][Header("DebugForTesting")] public bool EnableDebug = false;
        [TrackProperty][SerializeField][ShowIf("EnableDebug")] [Range(0, 65)] public float d_SlingShot, d_Glider, d_board;
    }
}
