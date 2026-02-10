using System;
using System.Collections.Generic;
using _01_Scripts.Interfaces;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class CoinSave : MonoBehaviour, ISaveData
    {
        public static CoinSave Instance { get; private set; }

        private const string SaveKey = "CollectedCoins";
        private HashSet<string> _collectedCoins;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            LoadData();

            foreach (string collectedCoin in _collectedCoins)
            {
                Debug.LogWarning(collectedCoin);
            }
        }

        private void Start()
        {
            SaveCaller.Instance.AddSaver(this);
        }

        public void ResetData()
        {
            ES3.DeleteKey(SaveKey);
        }
        
        public bool IsCollected(string coinId)
        {
            return _collectedCoins.Contains(coinId);
        }

        public void MarkCollected(string coinId)
        {
            if (_collectedCoins.Add(coinId))
                SaveData();
        }

        public void Clear()
        {
            _collectedCoins.Clear();
            ES3.DeleteKey(SaveKey);
        }

        public void SaveData()
        {
            ES3.Save(SaveKey, new List<string>(_collectedCoins));
        }

        public void LoadData()
        {
            if (ES3.KeyExists(SaveKey))
            {
                _collectedCoins = new HashSet<string>(ES3.Load<List<string>>(SaveKey));
                Debug.LogWarning("LOAD VEC POSTOJI");
            }
            else
                _collectedCoins = new HashSet<string>();
        }
    }
}