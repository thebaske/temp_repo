using System;
using _01_Scripts.Gameplay;
using UnityEngine;

namespace GameSystems.SlingShot
{
    public class BoosterGameObjectBehaviour : MonoBehaviour
    {
        [SerializeField] private UpgradeModel[] allUpgrades;
        [SerializeField] private int activeBoosterIndex = 0;
        [SerializeField] private Projectile projectile;
        private void OnEnable()
        {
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
            if (projectile.UsingBooster)
            {
                if (!allUpgrades[activeBoosterIndex].IsActive)
                {
                    EnableBooster();
                }
            }
            else
            {
                BoosterUsed();
            }
        }
        private void Initialize()
        {
            for (int i = 0; i < allUpgrades.Length; i++)
            {
                if (allUpgrades[i].IsActive)
                {
                    activeBoosterIndex = i;
                }
            }

            projectile.UsingBoosterEvent += UseBooster;
            DisableBoosters();
        }
    }
}
