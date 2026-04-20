using _01_Scripts.Managers;

namespace _01_Scripts.Gameplay
{
    public class BoardUpgrade : UpgradeProgress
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
            UpgradeSettings = gameplaySettingsProvider.gameplaySettings.boardUpgradeSettings;
            RecalculatePrice();
        }
    }
}
