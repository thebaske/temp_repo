using System;
using _01_Scripts.Gameplay;
using _01_Scripts.Interfaces;
using UnityEngine;

namespace _01_Scripts.Managers
{
    // After first launch - 4 ui upgrades active only
    // After second launch - 4 ui upgrades and chest button active
    // After third launch - 4 ui upgrades, chest button and booster ui upgrade active
    // After fourth launch - 4 ui upgrades, chest button, booster ui upgrade and daily task button active
    public class UiOnboard : MonoBehaviour, ISaveData
    {
        [SerializeField] private GameObject chestButton;
        [SerializeField] private GameObject boosterUpgradeUi;
        [SerializeField] private GameObject dailyTasksButton;

        private int _noOfLaunches;

        private void Awake()
        {
            LoadData();
        }

        private void Start()
        {
            SaveCaller.Instance.AddSaver(this);

            if (_noOfLaunches < 2)
                chestButton.SetActive(false);
            
            if (_noOfLaunches < 3)
                boosterUpgradeUi.SetActive(false);
            
            if (_noOfLaunches < 4)
                dailyTasksButton.SetActive(false);
            
            Projectile.Instance.OnLaunched += OnLaunched;
        }

        private void OnDisable()
        {
            Projectile.Instance.OnLaunched -= OnLaunched;
        }

        private void OnLaunched()
        {
            _noOfLaunches++;
        }

        public void SaveData()
        {
            ES3.Save($"{transform.name}_noOfLaunches", _noOfLaunches);
        }

        public void LoadData()
        {
            _noOfLaunches = ES3.Load($"{transform.name}_noOfLaunches", 0);
        }

        public void ResetData()
        {
            _noOfLaunches = 0;
            ES3.DeleteKey($"{transform.name}_noOfLaunches");
        }
    }
}
