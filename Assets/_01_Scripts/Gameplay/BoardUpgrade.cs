using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class BoardUpgrade : UpgradeProgress
    {
        [Header("Drag")]
        [SerializeField] private float baseSurfaceDrag;
        [SerializeField] private float dragReductionPerLevel;
        [SerializeField] private float minSurfaceDrag;

        [Tooltip("Air drag when fully airborne (usually small or zero).")]
        [SerializeField] private float airDrag;
        
        protected override void OnLevelChangedInternal()
        {
        }

        protected override void OnTierChangedInternal()
        {
        }
        
        public float GetCalculatedSurfaceDrag()
        {
            // On water or grounded: use reduced surface drag based on board level
            float factor = 1f - dragReductionPerLevel * GetTotalLevels();
            // factor in [minFactor, 1]
            float minFactor = minSurfaceDrag / Mathf.Max(baseSurfaceDrag, 0.0001f);
            factor = Mathf.Clamp(factor, minFactor, 1f);

            return baseSurfaceDrag * factor;
        }
        
        public float GetBaseAirDrag() => airDrag;
        
        public float GetBaseSurfaceDrag() => baseSurfaceDrag;
    }
}
