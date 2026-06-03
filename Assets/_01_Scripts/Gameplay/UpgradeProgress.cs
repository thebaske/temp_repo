using System;
using System.Collections;
using _01_Scripts.Gameplay.Gameplay_Settings;
using _01_Scripts.Interfaces;
using _01_Scripts.Managers;
using _01_Scripts.Ui;
using BasicTools;
using BasicTools.InjectorMaster;
using DataSystem;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public abstract class UpgradeProgress : MonoBehaviour, ISaveData
    {
        [SerializeField] private GameEvent upgradeEvent;
        
        protected UpgradeSettings UpgradeSettings;
        
        public int CurrentTier { get; private set; }
        public int CurrentLevel { get; private set; } 
        public ulong CurrentPrice { get; protected set; }
        public string CurrentPriceText => BTools.NumberFormat(CurrentPrice, CurrentPrice < 1000 ? 0 : 1);

        public bool IsMaxLevelOfTier => CurrentLevel >= UpgradeSettings.maxLevelsPerTier;
        public bool HasNextTier => CurrentTier < UpgradeSettings.GetTiersCount() - 1;

        // Events
        public event Action<UpgradeProgress, int> OnTierChanged;
        public event Action<UpgradeProgress, int> OnLevelChanged;
        
        public Action OnCameraShowcaseReached;
        
        private void Awake()
        {
            LoadData();
            InjectorMaster.GetDependency<GameplaySettingsProvider>(GetGameplaySettings);
        }
        
        protected virtual void Start()
        {
            SaveCaller.Instance.AddSaver(this);
            GameManager.Instance.OnLevelWon += OnLevelWon;
        }

        protected virtual void GetGameplaySettings(GameplaySettingsProvider gameplaySettingsProvider) { }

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
        
        /*public void RecalculatePrice()
        {
            int globalLevelIndex = CurrentTier * UpgradeSettings.maxLevelsPerTier + CurrentLevel;

            // price = basePrice * multiplier^(globalLevelIndex + 1)
            float price = UpgradeSettings.basePrice * Mathf.Pow(UpgradeSettings.basePriceMultiplier, globalLevelIndex + 1);

            CurrentPrice = (ulong)Math.Round(price, MidpointRounding.AwayFromZero);
            Debug.LogWarning($"CURRENT {CurrentPrice}");
        }*/
        
        public virtual void RecalculatePrice()
        {
            int globalLevelIndex = CurrentTier * UpgradeSettings.maxLevelsPerTier + CurrentLevel;

            CurrentPrice = CalculatePrice(globalLevelIndex);
        }
        
        private ulong CalculatePrice(int levelIndex)
        {
            ulong price = (ulong)UpgradeSettings.basePrice;

            for (int i = 0; i <= levelIndex; i++)
            {
                price = (ulong)Math.Round(price * UpgradeSettings.basePriceMultiplier, MidpointRounding.AwayFromZero);
            }

            return price;
        }

        public void TryBuyUpgrade()
        {
            SoundManager.Instance.PlayGenericBtnSfx();
            HapticCaller.Instance.PlayLightHaptic();
            
            if (!Bank.Instance.CanSpendCurrency(UpgradeSettings.currencyToUse, CurrentPrice))
                return;

            Upgrade();
        }

        private void Upgrade()
        {
            if (!IsMaxLevelOfTier && UpgradeSettings.maxLevelsPerTier > 1)
            {
                Bank.Instance.SpendCurrency(UpgradeSettings.currencyToUse, CurrentPrice);
                SoundManager.Instance.PlayUpgradeSfx();
                
                CurrentLevel++;
                RecalculatePrice();
                OnLevelChanged?.Invoke(this, CurrentLevel);
                upgradeEvent.RaiseInt(1);
                OnLevelChangedInternal();
                SaveData();
            }
            else
            {
                if (!HasNextTier)
                    return;
             
                Bank.Instance.SpendCurrency(UpgradeSettings.currencyToUse, CurrentPrice);
                SoundManager.Instance.PlayUpgradeSfx();
                
                CurrentTier++;
                CurrentLevel = 1;
                RecalculatePrice();
                OnTierChanged?.Invoke(this, CurrentTier);
                upgradeEvent.RaiseInt(1);
                OnTierChangedInternal();
                SaveData();
            }
        }

        public virtual void DoUpgradeShowcase(UpgradeShowcaseSettings upgradeShowcaseSettings)
        {
            StartCoroutine(CamShowcase(upgradeShowcaseSettings));
        }
        
        protected IEnumerator CamShowcase(UpgradeShowcaseSettings upgradeShowcaseSettings)
        {
            UpgradesCanvas.Instance.ClosePanel();
            bool finished = false;
            
            CamController.Instance.UseUpgradeShowcaseCam(upgradeShowcaseSettings, () =>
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

        // Child upgrades override these for their specific logic
        protected abstract void OnLevelChangedInternal();
        protected abstract void OnTierChangedInternal();

        protected string GetUnlockTierText()
        {
            int currentLevel = LevelLoaderManager.Instance.CurrentLevel;
            return UpgradeSettings.tierDataForLevels[currentLevel - 1].tierDatas[CurrentTier].unlockTierDisplayText;
        }
        
        public int GetTotalLevels()
        {
            if (UpgradeSettings.maxLevelsPerTier is 0 or 1)
                return CurrentTier;
            
            return CurrentTier * UpgradeSettings.maxLevelsPerTier + CurrentLevel;
        }

        public int GetMaxLevel()
        {
            return UpgradeSettings.maxLevelsPerTier * UpgradeSettings.GetTiersCount();
        }
        
        public Sprite GetIcon()
        {
            int currentLevel = LevelLoaderManager.Instance.CurrentLevel;
            return UpgradeSettings.tierDataForLevels[currentLevel - 1].tierDatas[CurrentTier].icon;
        }

        public virtual float GetValue()
        {
            return 0f;
        }
        
        public Bank.Currency GetCurrencyToUse() => UpgradeSettings.currencyToUse;
        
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
