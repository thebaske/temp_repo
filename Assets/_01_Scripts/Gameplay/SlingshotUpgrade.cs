using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class SlingshotUpgrade : UpgradeProgress
    {
        [SerializeField] private float launchPowerDefault;
        [SerializeField] private float launchPowerIncrement;
        [SerializeField] private float launchPowerMax;
        
        protected override void OnLevelChangedInternal()
        {
        }

        protected override void OnTierChangedInternal()
        {
        }
        
        public float GetLaunchPower() => Mathf.Min(launchPowerDefault + launchPowerIncrement * GetTotalLevels(), launchPowerMax);
    }
}
