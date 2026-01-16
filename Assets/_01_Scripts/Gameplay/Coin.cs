using System;
using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Interfaces;
using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Coin : MonoBehaviour, ISaveData
    {
        [SerializeField] private int moneyAmountToAdd;

        private bool _collected;

        private void Awake()
        {
            LoadData();
        }

        private void Start()
        {
            SaveCaller.Instance.AddSaver(this);
            
            if (_collected) gameObject.SetActive(false);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_collected) return;
            
            _collected = true;
            Bank.Instance.AddMoney(moneyAmountToAdd);
            CoinPickupDisplay.Instance.Show(moneyAmountToAdd);
            HapticCaller.Instance.PlayLightHaptic();
            gameObject.SetActive(false);
        }

        public void SaveData()
        {
            ES3.Save($"{transform.parent.name}_{name}_collected", _collected);
        }

        public void LoadData()
        {
            _collected = ES3.Load($"{transform.parent.name}_{name}_collected", false);
        }
    }
}
