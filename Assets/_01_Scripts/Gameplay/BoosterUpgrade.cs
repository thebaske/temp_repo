using System;
using System.Collections;
using _01_Scripts.Managers;
using _01_Scripts.Ui;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class BoosterUpgrade : UpgradeProgress
    {
        [Header("Airborne Up Boost Timed")]
        [SerializeField] private float baseUpBoost;
        [SerializeField] private float upBoostPerLevel;
        [Space]
        [SerializeField] private float baseForwardBoost;
        [SerializeField] private float forwardBoostPerLevel;
        [Space]
        [SerializeField] private float baseUpBoostTime;
        [SerializeField] private float upBoostTimePerLevel;
        
        public bool UsingBooster { get; private set; }
        
        public Action<bool> UsingBoosterEvent;
        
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
            UpgradeSettings = gameplaySettingsProvider.gameplaySettings.boosterUpgradeSettings;
            RecalculatePrice();
        }

        private IEnumerator CamShowcase()
        {
            UpgradesCanvas.Instance.ClosePanel();
            bool finished = false;
            
            CamController.Instance.UseBoosterUpgradeCam(() =>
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

        public void Use()
        {
            float duration = baseUpBoostTime + upBoostTimePerLevel * GetTotalLevels();
            Vector3 force = new Vector3(0f, baseUpBoost + upBoostPerLevel * GetTotalLevels(), baseForwardBoost + forwardBoostPerLevel * GetTotalLevels());
            Projectile.Instance.LastBoostSource = BoostSourceType.Booster;
            Projectile.Instance.ApplyOutsideTimedForce(force, duration, ForceMode.Acceleration);
            Projectile.Instance.ApplyBoostGain(
                Projectile.Instance.GetBoosterUpgradeGain().x,
                Projectile.Instance.GetBoosterUpgradeGain().y);
            UsingBooster = false;
            UsingBoosterEvent?.Invoke(true);
            StartCoroutine(UsingBoosterWorker(duration));
        }

        IEnumerator UsingBoosterWorker(float duration)
        {
            while (duration >= 0f)
            {
                duration -= Time.deltaTime;
                UsingBooster = true;
                yield return null;
            }

            UsingBooster = false;
            UsingBoosterEvent?.Invoke(false);
        }
    }
}
