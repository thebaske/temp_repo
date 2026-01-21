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
        
        [SerializeField] private IntValue moneyValueSo;
        [SerializeField] private IntValue gemsValueSo;
        [SerializeField] private IntValue premiumGemsValueSo;

        public UnityAction<int> OnMoneyAmountChanged;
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

        private void MoneyValueChanged(int value)
        {
            OnMoneyAmountChanged?.Invoke(value);
        }

        public void AddMoney(int value)
        {
            moneyValueSo.Value += value;
        }

        public void SpendMoney(int amount)
        {
            if (CanSpendMoney(amount))
            {
                moneyValueSo.Value -= amount;
            }
        }

        public int GetMoneyAmount() => moneyValueSo.Value;

        public bool CanSpendMoney(int amount) => amount <= moneyValueSo.Value;
        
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

        public void SpendCurrency(Currency currency, int amount)
        {
            if (CanSpendCurrency(currency, amount))
            {
                switch (currency)
                {
                    case Currency.Money:
                        SpendMoney(amount);
                        break;
                    case Currency.Gems:
                        SpendGems(amount);
                        break;
                    case Currency.PremiumGems:
                        SpendPremiumGems(amount);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(currency), currency, null);
                }
            }
        }

        public bool CanSpendCurrency(Currency currency, int amount)
        {
            switch (currency)
            {
                case Currency.Money:
                    return CanSpendMoney(amount);
                case Currency.Gems:
                    return CanSpendGems(amount);
                case Currency.PremiumGems:
                    return CanSpendPremiumGems(amount);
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