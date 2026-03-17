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
            public string unlockTierDisplayText;
        }

        [Serializable]
        public class TierDataForLevel
        {
            public List<TierData> tierDatas;
        }
        
        [Header("Tier Setup")]
        public List<TierDataForLevel> tierDataForLevels;

        public int GetTiersCount()
        {
            return tierDataForLevels[0].tierDatas.Count;
        }
        
        public void ReactToOnValidate()
        {
            if (tierDataForLevels.Count == 0 || tierDataForLevels[0].tierDatas.Count == 0 || maxLevelsPerTier <= 0)
            {
                debugPricesPerLevel.Clear();
                return;
            }

            int totalLevels = tierDataForLevels[0].tierDatas.Count * maxLevelsPerTier;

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
