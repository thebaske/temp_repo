using _01_Scripts.Managers;

namespace _01_Scripts.Gameplay
{
    public class GliderUpgrade : UpgradeProgress
    {
        protected override void OnLevelChangedInternal()
        {
        }

        protected override void OnTierChangedInternal()
        {
        }

        protected override void GetGameplaySettings(GameplaySettingsProvider gameplaySettingsProvider)
        {
            base.GetGameplaySettings(gameplaySettingsProvider);
            UpgradeSettings = gameplaySettingsProvider.gameplaySettings.gliderUpgradeSettings;
            RecalculatePrice();
        }
    }
}
