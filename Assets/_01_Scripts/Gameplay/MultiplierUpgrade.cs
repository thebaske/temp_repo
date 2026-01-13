using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class MultiplierUpgrade : UpgradeProgress
    {
        [SerializeField] private float multiplierDefault;
        [SerializeField] private float multiplierIncrement;
        
        protected override void OnLevelChangedInternal()
        {
        }

        protected override void OnTierChangedInternal()
        {
        }

        public override float GetValue()
        {
            return GetMultiplier();
        }

        public float GetMultiplier() => multiplierDefault + multiplierIncrement * GetTotalLevels();
        
    }
}