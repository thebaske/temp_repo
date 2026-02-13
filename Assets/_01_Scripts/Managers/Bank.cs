using System;
using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Interfaces;
using UnityEngine;
using UnityEngine.Events;

namespace _01_Scripts.Managers
{
    public class Bank : MonoBehaviour, ISaveData
    {
        public enum Currency { Money, Gems, PremiumGems }
        
        [SerializeField] private ULongValue moneyValueSo;
        [SerializeField] private IntValue gemsValueSo;
        [SerializeField] private IntValue premiumGemsValueSo;

        public UnityAction<ulong> OnMoneyAmountChanged;
        public UnityAction<int> OnGemsAmountChanged;
        public UnityAction<int> OnPremiumGemsAmountChanged;

        public static Bank Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
            LoadData();
        }
        
        public void ResetData()
        {
            moneyValueSo.ResetValue();
            gemsValueSo.ResetValue();
            premiumGemsValueSo.ResetValue();
        }
        
        private void OnEnable()
        {
            moneyValueSo.MyValueChanged += MoneyValueChanged;
            gemsValueSo.MyValueChanged += GemsValueChanged;
            premiumGemsValueSo.MyValueChanged += PremiumGemsValueChanged;
        }

        private void OnDisable()
        {
            moneyValueSo.MyValueChanged -= MoneyValueChanged;
            gemsValueSo.MyValueChanged -= GemsValueChanged;
            premiumGemsValueSo.MyValueChanged -= PremiumGemsValueChanged;
        }

        private void Start()
        {
            SaveCaller.Instance.AddSaver(this);
        }

        #region Money

        private void MoneyValueChanged(ulong value)
        {
            OnMoneyAmountChanged?.Invoke(value);
        }

        public void AddMoney(ulong value)
        {
            moneyValueSo.Value += value;
        }

        public void AddMoney(int value)
        {
            if (value < 0) return;
            
            moneyValueSo.Value += (ulong)value;
        }

        public void SpendMoney(ulong amount)
        {
            if (CanSpendMoney(amount))
            {
                moneyValueSo.Value -= amount;
            }
        }

        public ulong GetMoneyAmount() => moneyValueSo.Value;

        public bool CanSpendMoney(ulong amount) => amount <= moneyValueSo.Value;
        
        public void ResetMoney()
        {
            moneyValueSo.Value = 0;
            SaveData();
        }

        #endregion

        #region Gems

        private void GemsValueChanged(int value)
        {
            OnGemsAmountChanged?.Invoke(value);
        }

        public void AddGems(int value)
        {
            gemsValueSo.Value += value;
        }

        public void SpendGems(int amount)
        {
            if (CanSpendGems(amount))
            {
                gemsValueSo.Value -= amount;
            }
        }

        public int GetGemsAmount() => gemsValueSo.Value;

        public bool CanSpendGems(int amount) => amount <= gemsValueSo.Value;

        #endregion
        
        #region Premium

        private void PremiumGemsValueChanged(int value)
        {
            OnPremiumGemsAmountChanged?.Invoke(value);
        }

        public void AddPremiumGems(int value)
        {
            premiumGemsValueSo.Value += value;
        }

        public void SpendPremiumGems(int amount)
        {
            if (CanSpendPremiumGems(amount))
            {
                premiumGemsValueSo.Value -= amount;
            }
        }

        public int GetPremiumGemsAmount() => premiumGemsValueSo.Value;

        public bool CanSpendPremiumGems(int amount) => amount <= premiumGemsValueSo.Value;

        #endregion

        public void AddCurrency(Currency currency, int amount)
        {
            switch (currency)
            {
                case Currency.Money:
                    AddMoney(amount);
                    break;
                case Currency.Gems:
                    AddGems(amount);
                    break;
                case Currency.PremiumGems:
                    AddPremiumGems(amount);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(currency), currency, null);
            }
        }
        
        public void SpendCurrency(Currency currency, ulong amount)
        {
            if (CanSpendCurrency(currency, amount))
            {
                switch (currency)
                {
                    case Currency.Money:
                        SpendMoney(amount);
                        break;
                    case Currency.Gems:
                        SpendGems((int)amount);
                        break;
                    case Currency.PremiumGems:
                        SpendPremiumGems((int)amount);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(currency), currency, null);
                }
            }
        }

        public bool CanSpendCurrency(Currency currency, ulong amount)
        {
            switch (currency)
            {
                case Currency.Money:
                    return CanSpendMoney(amount);
                case Currency.Gems:
                    return CanSpendGems((int)amount);
                case Currency.PremiumGems:
                    return CanSpendPremiumGems((int)amount);
                default:
                    throw new ArgumentOutOfRangeException(nameof(currency), currency, null);
            }
        }

        public void SaveData()
        {
            moneyValueSo.SaveData();
            gemsValueSo.SaveData();
            premiumGemsValueSo.SaveData();
        }

        public void LoadData()
        {
            moneyValueSo.LoadData();
            gemsValueSo.LoadData();
            premiumGemsValueSo.LoadData();
        }
    }
}