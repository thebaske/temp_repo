using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Interfaces;
using UnityEngine;
using UnityEngine.Events;

namespace _01_Scripts.Managers
{
    public class Bank : MonoBehaviour, ISaveData
    {
        [SerializeField] private IntValue moneyValueSo;
        [SerializeField] private IntValue gemsValueSo;

        public UnityAction<int> OnMoneyAmountChanged;
        public UnityAction<int> OnGemsAmountChanged;

        public static Bank Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
            LoadData();
        }

        private void OnEnable()
        {
            moneyValueSo.MyValueChanged += MoneyValueChanged;
            gemsValueSo.MyValueChanged += GemsValueChanged;
        }

        private void OnDisable()
        {
            moneyValueSo.MyValueChanged -= MoneyValueChanged;
            gemsValueSo.MyValueChanged -= GemsValueChanged;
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

        public void SaveData()
        {
            moneyValueSo.SaveData();
            gemsValueSo.SaveData();
        }

        public void LoadData()
        {
            moneyValueSo.LoadData();
            gemsValueSo.LoadData();
        }
    }
}