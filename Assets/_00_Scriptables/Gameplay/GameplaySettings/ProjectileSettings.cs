using BasicCore.Helpers.TrackValue;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _00_Scriptables.Gameplay.GameplaySettings
{
    [System.Serializable]
    public class ProjectileSettings
    {
        [SerializeField] private AnimationCurve upgradesDistributionAccrosslevels;
        [SerializeField] private AnimationCurve glideToSpeedDistribution;
        [SerializeField] private AnimationCurve deathSlowdown;
        [SerializeField] private AnimationCurve upliftToAirDropCurveConnection;
        [SerializeField] private float deathSlowdownDuration;
        [Header("Slingshot - Launch Power, min = lvl. 0 max = lvl max")] [SerializeField]
        private Vector2 launchPowerBaseMinMax;

        [Header("Min value is at max level - least influence on initial speed, max value is at start")] 
        
        
        [SerializeField] private Vector2 uplift_Normal_TimeMinMax;
        [SerializeField] private Vector2 uplift_Launch_TimeMinMax;
        [SerializeField] private Vector2 uplift_Launch_ForceMinMax;
        [SerializeField] private Vector2 airDropMinMax;
        [SerializeField]private Vector2 velocitySpendBaseMinMax;
        [SerializeField]private Vector2 waterSpendBaseMinMax;
        [SerializeField]private Vector2 sandSpendBaseMinMax;
        [SerializeField]private Vector2 uphillSpendBaseMinMax;
        [SerializeField] private Vector2 airSpendBaseMinMax;
        [SerializeField] private float jumpPadForceDuration;
        [SerializeField] private Vector2 jumpPadBoostAngle;
        [Header("Boosting current speed by this percentate ( 0 = 0%, 1 = 100%) of the current speed")]
        [SerializeField] [Range(0, 1)] private float velocityCapacityAdd;

        [SerializeField] private float minimumAirSpeed = 70;
        
        [TrackProperty][Header("DebugForTesting")] public bool EnableDebug = false;
        [TrackProperty][SerializeField][ShowIf("EnableDebug")] [Range(0, 65)] private float d_SlingShot, d_Glider, d_board;
    }
}
