using _01_Scripts.Managers;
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

        public float GetMultiplier() => multiplierDefault + multiplierIncrement * GetTotalLevels();
        
    }
}