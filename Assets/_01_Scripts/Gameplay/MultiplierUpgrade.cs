using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class MultiplierUpgrade : UpgradeProgress
    {
        [SerializeField] private float multiplierDefault;
        [SerializeField] private float multiplierIncrement;
        [SerializeField] private float multiplierTierIncrement;

        protected override void OnLevelChangedInternal()
        {
        }

        protected override void OnTierChangedInternal()
        {
        }

        protected override void GetGameplaySettings(GameplaySettingsProvider gameplaySettingsProvider)
        {
            base.GetGameplaySettings(gameplaySettingsProvider);
            UpgradeSettings = gameplaySettingsProvider.gameplaySettings.multiplierUpgradeSettings;
            RecalculatePrice();
        }

        public override float GetValue()
        {
            return GetMultiplier();
        }

        //public float GetMultiplier() => multiplierDefault + multiplierIncrement * GetTotalLevels();
        
        public float GetMultiplier()
        {
            int totalLevels = GetTotalLevels();
    
            float multiplier = multiplierDefault;
    
            for (int level = 1; level <= totalLevels; level++)
            {
                // Check if this level is a tier change level (6, 11, 16, etc.)
                // These are levels where (level - 1) is a multiple of 5, but starting from level 6
                if (level >= 6 && (level - 6) % (UpgradeSettings.maxLevelsPerTier) == 0)
                {
                    multiplier += multiplierTierIncrement;
                }
                else
                {
                    multiplier += multiplierIncrement;
                }
            }
    
            return multiplier;
        }
    }
}