using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class SlingshotUpgrade : UpgradeProgress
    {
        [SerializeField] private UpgradeShowcaseSettings upgradeShowcaseSettings;
        
        protected override void OnLevelChangedInternal()
        {
        }

        protected override void OnTierChangedInternal()
        {
            DoUpgradeShowcase(upgradeShowcaseSettings);
        }

        protected override void GetGameplaySettings(GameplaySettingsProvider gameplaySettingsProvider)
        {
            base.GetGameplaySettings(gameplaySettingsProvider);
            UpgradeSettings = gameplaySettingsProvider.gameplaySettings.slingshotUpgradeSettings;
            RecalculatePrice();
        }
    }
}
