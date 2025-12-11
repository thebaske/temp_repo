using System;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class UpgradeModel : MonoBehaviour
    {
        [SerializeField] private UpgradeProgress upgradeToReactTo;
        [SerializeField] private GameObject modelHolder;
        [SerializeField] private int unlockTier;

        private void OnEnable()
        {
            upgradeToReactTo.OnTierChanged += UpgradeToReactToOnOnTierChanged;
        }

        private void OnDisable()
        {
            upgradeToReactTo.OnTierChanged -= UpgradeToReactToOnOnTierChanged;
        }

        private void UpgradeToReactToOnOnTierChanged(UpgradeProgress arg1, int arg2)
        {
            modelHolder.SetActive(arg2 == unlockTier);
        }

        private void Start()
        {
            modelHolder.SetActive(upgradeToReactTo.CurrentTier == unlockTier);
        }
    }
}
