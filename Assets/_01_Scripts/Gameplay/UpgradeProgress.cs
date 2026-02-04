using System;
using _01_Scripts.Interfaces;
using _01_Scripts.Managers;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public abstract class UpgradeProgress : MonoBehaviour, ISaveData
    {
        [Header("Settings")]
        [SerializeField] private int maxLevelsPerTier = 5;
        [SerializeField] private Bank.Currency currencyToUse;
        [SerializeField] protected float showcaseCamDuration = 3f;
        [SerializeField] protected float showcaseCamDoneDelay = 1f;
        
        [Serializable]
        public class TierData
        {
            public Sprite icon;
            public int basePrice;
            public int priceIncreasePerLevel;
            public string unlockTierText;
            public string unlockTierLvl2Text;
            [ShowInInspector, ReadOnly]
            public int totalPriceForThisTierDebugView;
        }

        [Header("Tier Setup")]
        public TierData[] tiers;

        public int CurrentTier { get; private set; }
        public int CurrentLevel { get; private set; } 
        public int CurrentPrice { get; private set; }

        public bool IsMaxLevelOfTier => CurrentLevel >= maxLevelsPerTier;
        public bool HasNextTier => CurrentTier < tiers.Length - 1;

        // Events
        public event Action<UpgradeProgress, int> OnTierChanged;
        public event Action<UpgradeProgress, int> OnLevelChanged;
        
        public Action OnCameraShowcaseReached;

        private void OnValidate()
        {
            if (tiers == null) return;

            foreach (var tier in tiers)
            {
                if (tier == null) continue;

                tier.totalPriceForThisTierDebugView =
                    tier.basePrice +
                    tier.priceIncreasePerLevel * maxLevelsPerTier;
            }
        }
        
        private void Awake()
        {
            LoadData();
            RecalculatePrice();
        }

        protected virtual void Start()
        {
            SaveCaller.Instance.AddSaver(this);
            GameManager.Instance.OnLevelWon += OnLevelWon;
        }

        private void OnDisable()
        {
            GameManager.Instance.OnLevelWon -= OnLevelWon;
        }

        private void OnLevelWon()
        {
            ResetData();
        }

        public void RecalculatePrice()
        {
            var tier = tiers[CurrentTier];
            CurrentPrice = tier.basePrice + CurrentLevel * tier.priceIncreasePerLevel;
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
            if (!IsMaxLevelOfTier)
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
            if (maxLevelsPerTier == 0)
                return CurrentTier;
            
            return CurrentTier * maxLevelsPerTier + CurrentLevel;
        }
        
        public Sprite GetIcon()
        {
            return tiers[CurrentTier].icon;
        }

        public virtual float GetValue()
        {
            return 0f;
        }
        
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
