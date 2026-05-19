using System;
using System.Collections;
using _01_Scripts.Gameplay.Gameplay_Settings;
using _01_Scripts.Managers;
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

        private BoosterUpgradeSettings _boosterUpgradeSettings;
        
        protected override void OnLevelChangedInternal()
        {
        }

        protected override void OnTierChangedInternal()
        {
        }

        protected override void GetGameplaySettings(GameplaySettingsProvider gameplaySettingsProvider)
        {
            base.GetGameplaySettings(gameplaySettingsProvider);
            _boosterUpgradeSettings = gameplaySettingsProvider.gameplaySettings.boosterUpgradeSettings;
            UpgradeSettings = _boosterUpgradeSettings;
            RecalculatePrice();
        }

        public override void RecalculatePrice()
        {
            int currentLevel = LevelLoaderManager.Instance.CurrentLevel;
            CurrentPrice = (ulong)_boosterUpgradeSettings.pricesForLevels[currentLevel - 1].prices[CurrentTier];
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
