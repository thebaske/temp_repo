using System.Collections;
using System.Collections.Generic;
using _01_Scripts.Managers;
using _01_Scripts.Ui;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class MultiplierUpgrade : UpgradeProgress
    {
        [SerializeField] private float multiplierDefault;
        [SerializeField] private float multiplierIncrement;
        [SerializeField] private float multiplierTierIncrement;
        [SerializeField] private List<float> tierIncrements;

        protected override void OnLevelChangedInternal()
        {
        }

        protected override void OnTierChangedInternal()
        {
            StartCoroutine(CamShowcase());
        }

        protected override void GetGameplaySettings(GameplaySettingsProvider gameplaySettingsProvider)
        {
            base.GetGameplaySettings(gameplaySettingsProvider);
            UpgradeSettings = gameplaySettingsProvider.gameplaySettings.multiplierUpgradeSettings;
            RecalculatePrice();
        }
        
        private IEnumerator CamShowcase()
        {
            UpgradesCanvas.Instance.ClosePanel();
            bool finished = false;
            
            CamController.Instance.UseMultiplierUpgradeCam(() =>
            {
                finished = true;
                OnCameraShowcaseReached?.Invoke();
            });
            
            yield return new WaitUntil(() => finished);
            
            UpgradeTextCanvas.Instance.OpenPanel();
            UpgradeTextCanvas.Instance.ShowText(GetUnlockTierText());
            yield return new WaitForSeconds(UpgradeSettings.showcaseCamDuration);
            CamController.Instance.UseUpgradeCam();
            yield return new WaitForSeconds(UpgradeSettings.showcaseCamDoneDelay);
            UpgradeTextCanvas.Instance.ClosePanel();
            UpgradesCanvas.Instance.OpenPanel();
        }

        public override float GetValue()
        {
            return GetMultiplier();
        }

        //public float GetMultiplier() => multiplierDefault + multiplierIncrement * GetTotalLevels();
        
        /*public float GetMultiplier()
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
        }*/
        
        public float GetMultiplier()
        {
            int totalLevels = GetTotalLevels();
    
            if (totalLevels == 0)
                return multiplierDefault;
    
            float multiplier = multiplierDefault;
            int levelsProcessed = 0;
            int tierIndex = 0;
            int levelsPerTier = UpgradeSettings.maxLevelsPerTier;
    
            while (levelsProcessed < totalLevels)
            {
                // Get the increment for current tier (use last tier if we exceed our array)
                float currentIncrement = tierIndex < tierIncrements.Count 
                    ? tierIncrements[tierIndex] 
                    : tierIncrements[^1];
        
                // Calculate how many levels we'll process in this tier
                int levelsToProcess = Mathf.Min(levelsPerTier, totalLevels - levelsProcessed);
        
                // Add the increments for these levels
                multiplier += currentIncrement * levelsToProcess;
        
                levelsProcessed += levelsToProcess;
                tierIndex++;
            }
    
            return multiplier;
        }
    }
}