using System;
using System.Collections.Generic;
using _01_Scripts.Managers;
using BasicTools;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.Gameplay.Gameplay_Settings
{
    [Serializable]
    public class UpgradeSettings
    {
        [Header("Settings")]
        [SerializeField] private int maxLevelsPerTier = 5;
        [SerializeField] private Bank.Currency currencyToUse;
        [SerializeField] protected float showcaseCamDuration = 3f;
        [SerializeField] protected float showcaseCamDoneDelay = 1f;
        
        [Header("Pricing")]
        [SerializeField] private int basePrice = 100;
        [SerializeField] private float basePriceMultiplier = 1.25f;
        
        [ShowInInspector, ReadOnly]
        [SerializeField][ListDrawerSettings(DefaultExpandedState = false)] private List<string> debugPricesPerLevel = new();
        
        [Serializable]
        public class TierData
        {
            public Sprite icon;
            public string unlockTierText;
            public string unlockTierLvl2Text;
        }
        
        [Header("Tier Setup")]
        public TierData[] tiers;

        public void ReactToOnValidate()
        {
            if (tiers == null || tiers.Length == 0 || maxLevelsPerTier <= 0)
            {
                debugPricesPerLevel.Clear();
                return;
            }

            int totalLevels = tiers.Length * maxLevelsPerTier;

            debugPricesPerLevel.Clear();
            debugPricesPerLevel.Capacity = totalLevels;

            float price = basePrice;

            for (int i = 0; i < totalLevels; i++)
            {
                price *= basePriceMultiplier;
                string priceString = BTools.NumberFormat(Mathf.RoundToInt(price), 1);
                debugPricesPerLevel.Add(priceString);
            }
        }
    }
}
