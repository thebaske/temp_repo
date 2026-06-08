using System;
using System.Collections;
using _01_Scripts.Gameplay.Gameplay_Settings;
using _01_Scripts.Managers;
using DataSystem;
//using UnityEditor;
using UnityEngine;
//using UnityEngine.InputSystem;

namespace _01_Scripts.Gameplay
{
    public class BoosterUpgrade : UpgradeProgress
    {
        [SerializeField] private GameEvent OnUseBoosterEvent;
        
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
        }

        protected override void GetGameplaySettings(GameplaySettingsProvider gameplaySettingsProvider)
        {
            base.GetGameplaySettings(gameplaySettingsProvider);
            UpgradeSettings = gameplaySettingsProvider.gameplaySettings.boosterUpgradeSettings;
            RecalculatePrice();
        }

        public override void RecalculatePrice()
        {
            int currentLevel = LevelLoaderManager.Instance.CurrentLevel;
            CurrentPrice = (ulong)UpgradeSettings.pricesForLevels[currentLevel - 1].prices[CurrentTier];
        }

//         private void Update()
//         {
//             // Safety check: Ensure a keyboard is connected
//             if (Keyboard.current == null) return;
//
//             // 'wasReleasedThisFrame' replaces 'GetKeyUp'
//             if (Keyboard.current.hKey.wasReleasedThisFrame)
//             {
//                 Use();
//             }
//
//             // 'wasPressedThisFrame' replaces 'GetKeyDown'
//             if (Keyboard.current.pKey.wasPressedThisFrame)
//             {
// #if UNITY_EDITOR
//                 EditorApplication.isPaused = true;
// #endif
//             }
//         }
        

        public void Use()
        {
            float duration = baseUpBoostTime + upBoostTimePerLevel * GetTotalLevels();
            Vector3 force = new Vector3(0f, baseUpBoost + upBoostPerLevel * GetTotalLevels(), baseForwardBoost + forwardBoostPerLevel * GetTotalLevels());
            Projectile.Instance.LastBoostSource = BoostSourceType.Booster;
            Projectile.Instance.ApplyBoost(force, duration);
            Projectile.Instance.ApplyBoostGain(
                Projectile.Instance.GetBoosterUpgradeGain().x,
                Projectile.Instance.GetBoosterUpgradeGain().y);
            UsingBooster = false;
            UsingBoosterEvent?.Invoke(true);
            OnUseBoosterEvent.RaiseInt(1);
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
