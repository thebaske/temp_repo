using System;
using System.Collections;
using _01_Scripts.Gameplay;
using UnityEngine;

namespace GameSystems.SlingShot
{
    public class BoosterGameObjectBehaviour : MonoBehaviour
    {
        [SerializeField] private UpgradeModel[] allUpgrades;
        [SerializeField] private int activeBoosterIndex = 0;
        
        [SerializeField] private BoosterUpgrade boosterUpgrade;
        private void OnEnable()
        {
            StartCoroutine(AwaitInitialization());
        }

        private bool ModelsInitialized()
        {
            for (int i = 0; i < allUpgrades.Length; i++)
            {
                if (!allUpgrades[i].IsInitialized)
                {
                    return false;
                }
            }

            return true;
        }
        IEnumerator AwaitInitialization()
        {
            
            while (!ModelsInitialized())
            {
                yield return null;
            }
            allUpgrades = GetComponentsInChildren<UpgradeModel>();
            if (allUpgrades != null && allUpgrades.Length > 0)
            {
                Initialize();
            }
        }
        void DisableBoosters()
        {
            allUpgrades[activeBoosterIndex].ActivateModel(false);
        }

        void EnableBooster()
        {
            allUpgrades[activeBoosterIndex].ActivateModel(true);
        }

        private void BoosterUsed()
        {
            allUpgrades[activeBoosterIndex].OnCrashed();
        }

        private void UseBooster()
        {
            if (boosterUpgrade.UsingBooster)
            {
                if (!allUpgrades[activeBoosterIndex].IsModelActive)
                {
                    EnableBooster();
                }
            }
            else
            {
                BoosterUsed();
            }
        }

        private void OnDisable()
        {
            boosterUpgrade.UsingBoosterEvent -= UseBooster;
        }

        private void Initialize()
        {
            for (int i = 0; i < allUpgrades.Length; i++)
            {
                if (allUpgrades[i].IsModelActive)
                {
                    activeBoosterIndex = i;
                }
            }

            boosterUpgrade.UsingBoosterEvent += UseBooster;
            DisableBoosters();
        }
    }
}
