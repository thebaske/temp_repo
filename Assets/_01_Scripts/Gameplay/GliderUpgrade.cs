using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class GliderUpgrade : UpgradeProgress
    {
        [Header("Airborne Forward Boost")]
        [SerializeField] private float airborneForwardBoost = 0.3f;
        [SerializeField] private float airborneBoostPerLevel = 0.5f;

        [Header("Airborne Up Boost")]
        [SerializeField] private float baseLift;
        [SerializeField] private float liftPerLevel;

        protected override void OnLevelChangedInternal()
        {
        }

        protected override void OnTierChangedInternal()
        {
        }
        
        public float GetAirborneForwardBoost() => airborneForwardBoost + airborneBoostPerLevel * GetTotalLevels();
        
        public float GetAirborneUpBoost() => baseLift + liftPerLevel * GetTotalLevels();
    }
}
