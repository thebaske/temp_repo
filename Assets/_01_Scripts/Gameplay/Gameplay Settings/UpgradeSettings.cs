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
        public int maxLevelsPerTier = 5;
        public Bank.Currency currencyToUse;
        public float showcaseCamDuration = 3f;
        public float showcaseCamDoneDelay = 1f;
        
        [Header("Pricing")]
        public int basePrice = 100;
        public float basePriceMultiplier = 1.25f;
        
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
