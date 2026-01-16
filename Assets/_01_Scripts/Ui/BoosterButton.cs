using System;
using _01_Scripts.Gameplay;
using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Ui
{
    public class BoosterButton : MonoBehaviour
    {
        [SerializeField] private GameObject buttonHolder;
        
        private BoosterUpgrade _boosterUpgrade;
        
        private void Awake()
        {
            buttonHolder.SetActive(false);
        }

        private void Start()
        {
            _boosterUpgrade = (BoosterUpgrade)UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Booster);
            Projectile.Instance.OnLaunched += OnLaunched;
        }

        private void OnDisable()
        {
            Projectile.Instance.OnLaunched -= OnLaunched;
        }

        private void OnLaunched()
        {
            buttonHolder.SetActive(true);
        }

        public void Use()
        {
            HapticCaller.Instance.PlayLightHaptic();
            
            _boosterUpgrade.Use();
            buttonHolder.SetActive(false);
        }
    }
}
