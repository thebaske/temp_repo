using System;
using System.Collections.Generic;
using _01_Scripts.Managers;
using BasicTools;
using Sirenix.OdinInspector;
using UnityEngine;

#if UNITY_EDITOR
using System.IO;
using System.Text;
#endif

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
        [ShowIf("@!useManualPricing")] public int basePrice = 100;
        [ShowIf("@!useManualPricing")] public float basePriceMultiplier = 1.25f;

        [SerializeField] private bool useManualPricing;
        
        [ShowIf("useManualPricing")] [Header("Fixed pricing")]
        [ShowIf("useManualPricing")] public List<PricesForLevel> pricesForLevels;
        
        [Serializable]
        public class PricesForLevel
        {
            public List<int> prices;
        }
        
        [ShowInInspector, ReadOnly]
        [SerializeField][ListDrawerSettings(DefaultExpandedState = false)][ShowIf("@!useManualPricing")] private List<string> debugPricesPerLevel = new();
        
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
        
        public virtual void ReactToOnValidate()
        {
            if (tierDataForLevels.Count == 0 || tierDataForLevels[0].tierDatas.Count == 0 || maxLevelsPerTier <= 0)
            {
                debugPricesPerLevel.Clear();
                return;
            }

            int totalLevels = tierDataForLevels[0].tierDatas.Count * maxLevelsPerTier;

            debugPricesPerLevel.Clear();
            debugPricesPerLevel.Capacity = totalLevels;

            ulong price = (ulong)basePrice;

            for (int i = 0; i < totalLevels; i++)
            {
                price = (ulong)Math.Round(price * basePriceMultiplier, MidpointRounding.AwayFromZero);
                string priceString = BTools.NumberFormat(price, price < 1000 ? 0 : 1);
                debugPricesPerLevel.Add(priceString);
            }
        }
        
#if UNITY_EDITOR
        [Button]
        public void ExportPricesToSpreadsheet()
        {
            string path = Path.Combine(Application.dataPath, "PricesExport.csv");

            StringBuilder csv = new StringBuilder();

            csv.AppendLine("Index,Price");

            for (int i = 0; i < debugPricesPerLevel.Count; i++)
            {
                csv.AppendLine($"{i + 1},{debugPricesPerLevel[i]}");
            }

            File.WriteAllText(path, csv.ToString());

            Debug.Log("CSV exported to: " + path);

            UnityEditor.EditorUtility.RevealInFinder(path);
        }
#endif
    }
}
