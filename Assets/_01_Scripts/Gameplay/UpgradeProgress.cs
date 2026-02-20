using System;
using System.Collections.Generic;
using _00_Scriptables.Gameplay.GameplaySettings;
using _01_Scripts.Interfaces;
using _01_Scripts.Managers;
using BasicTools;
using BasicTools.InjectorMaster;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public abstract class UpgradeProgress : MonoBehaviour, ISaveData
    {
        [Header("Settings")]
        [SerializeField] public int maxLevelsPerTier = 5;
        [SerializeField] public Bank.Currency currencyToUse;
        [SerializeField] public float showcaseCamDuration = 3f;
        [SerializeField] public float showcaseCamDoneDelay = 1f;
        
        [Header("Pricing")]
        [SerializeField] public int basePrice = 100;
        [SerializeField] public float basePriceMultiplier = 1.25f;
        
        [ShowInInspector, ReadOnly]
        [SerializeField] private List<string> debugPricesPerLevel = new();
        
        [Serializable]
        public class TierData
        {
            public Sprite icon;
            public string unlockTierText;
            public string unlockTierLvl2Text;
        }
        
        [Header("Tier Setup")]
        public TierData[] tiers;

        public int CurrentTier { get; private set; }
        public int CurrentLevel { get; private set; } 
        public ulong CurrentPrice { get; private set; }
        public string CurrentPriceText => BTools.NumberFormat(CurrentPrice, CurrentPrice < 1000 ? 0 : 1);

        public bool IsMaxLevelOfTier => CurrentLevel >= maxLevelsPerTier;
        public bool HasNextTier => CurrentTier < tiers.Length - 1;

        // Events
        public event Action<UpgradeProgress, int> OnTierChanged;
        public event Action<UpgradeProgress, int> OnLevelChanged;
        
        public Action OnCameraShowcaseReached;

        #if UNITY_EDITOR
        private void OnValidate()
        {
            if (tiers == null || tiers.Length == 0 || maxLevelsPerTier <= 0)
            {
                debugPricesPerLevel.Clear();
                return;
            }

            int totalLevels = tiers.Length * maxLevelsPerTier;

            debugPricesPerLevel.Clear();
            debugPricesPerLevel.Capacity = totalLevels;

            float price = basePrice;

            for (int i = 0; i < totalLevels; i++)
            {
                price *= basePriceMultiplier;
                string priceString = BTools.NumberFormat(Mathf.RoundToInt(price), 1);
                debugPricesPerLevel.Add(priceString);
            }
        }
        #endif
        
        private void Awake()
        {
            LoadData();
            RecalculatePrice();
        }

        protected GameplaySettings _gameplaySettings;
        
        protected virtual void Start()
        {
            InjectorMaster.GetDependency<GameplaySettingsProvider>(Callback);
            
            SaveCaller.Instance.AddSaver(this);
            GameManager.Instance.OnLevelWon += OnLevelWon;
        }

        private void Callback(GameplaySettingsProvider obj)
        {
            _gameplaySettings = obj.gameplaySettings;
        }

        private void OnDisable()
        {
            GameManager.Instance.OnLevelWon -= OnLevelWon;
        }

        private void OnLevelWon()
        {
            ResetData();
        }

        public void Debug_SetCurrentLevel(int lvl)
        {
            CurrentLevel = lvl;
        }
        public void RecalculatePrice()
        {
            int globalLevelIndex = CurrentTier * maxLevelsPerTier + CurrentLevel;

            // price = basePrice * multiplier^(globalLevelIndex + 1)
            float price = basePrice * Mathf.Pow(basePriceMultiplier, globalLevelIndex + 1);

            CurrentPrice = (ulong)Math.Round(price, MidpointRounding.AwayFromZero);
        }

        public void TryBuyUpgrade()
        {
            SoundManager.Instance.PlayGenericBtnSfx();
            HapticCaller.Instance.PlayLightHaptic();
            
            if (!Bank.Instance.CanSpendCurrency(currencyToUse, CurrentPrice))
                return;

            Upgrade();
        }

        private void Upgrade()
        {
            if (!IsMaxLevelOfTier && maxLevelsPerTier > 1)
            {
                Bank.Instance.SpendCurrency(currencyToUse, CurrentPrice);
                SoundManager.Instance.PlayUpgradeSfx();
                
                CurrentLevel++;
                RecalculatePrice();
                OnLevelChanged?.Invoke(this, CurrentLevel);
                OnLevelChangedInternal();
                SaveData();
            }
            else
            {
                if (!HasNextTier)
                    return;
             
                Bank.Instance.SpendCurrency(currencyToUse, CurrentPrice);
                SoundManager.Instance.PlayUpgradeSfx();
                
                CurrentTier++;
                CurrentLevel = 1;
                RecalculatePrice();
                OnTierChanged?.Invoke(this, CurrentTier);
                OnTierChangedInternal();
                SaveData();
            }
        }

        // Child upgrades override these for their specific logic
        protected abstract void OnLevelChangedInternal();
        protected abstract void OnTierChangedInternal();

        protected string GetUnlockTierText()
        {
            return LevelLoaderManager.Instance.CurrentLevel switch
            {
                1 => tiers[CurrentTier].unlockTierText,
                2 => tiers[CurrentTier].unlockTierLvl2Text,
                _ => tiers[CurrentTier].unlockTierText
            };
        }
        
        public int GetTotalLevels()
        {
            if (maxLevelsPerTier is 0 or 1)
                return CurrentTier;
            
            return CurrentTier * maxLevelsPerTier + CurrentLevel;
        }

        public int GetMaxLevel()
        {
            return maxLevelsPerTier * tiers.Length;
        }
        
        public Sprite GetIcon()
        {
            return tiers[CurrentTier].icon;
        }

        public virtual float GetValue()
        {
            return 0f;
        }
        
        public Bank.Currency GetCurrencyToUse() => currencyToUse;
        
        public void SaveData()
        {
            ES3.Save($"{name}_CurrentLevel", CurrentLevel);
            ES3.Save($"{name}_CurrentTier", CurrentTier);
        }

        public void LoadData()
        {
            CurrentLevel = ES3.Load($"{name}_CurrentLevel", 0);
            CurrentTier = ES3.Load($"{name}_CurrentTier", 0);
        }

        public void ResetData()
        {
            CurrentLevel = 0;
            CurrentTier = 0;
            SaveData();
        }
    }
}
