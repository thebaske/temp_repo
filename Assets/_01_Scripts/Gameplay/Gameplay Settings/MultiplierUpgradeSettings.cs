using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

#if UNITY_EDITOR
using System.IO;
using System.Text;
#endif

namespace _01_Scripts.Gameplay.Gameplay_Settings
{
    [Serializable]
    public class MultiplierUpgradeSettings : UpgradeSettings
    {
        public float multiplierDefault;
        public List<float> tierIncrements;
        [ShowInInspector, ReadOnly]
        [SerializeField][ListDrawerSettings(DefaultExpandedState = false)] private List<float> debugMultiplierValue;

        public override void ReactToOnValidate()
        {
            base.ReactToOnValidate();
            
            if (tierDataForLevels.Count == 0 || tierDataForLevels[0].tierDatas.Count == 0 || maxLevelsPerTier <= 0)
            {
                debugMultiplierValue.Clear();
                return;
            }
            
            int totalLevels = tierDataForLevels[0].tierDatas.Count * maxLevelsPerTier;
            
            debugMultiplierValue.Clear();
            debugMultiplierValue.Capacity = totalLevels;
            
            for (int i = 0; i <= totalLevels; i++)
            {
                debugMultiplierValue.Add(GetMultiplier(i));
            }
        }
        
        private float GetMultiplier(int totalLevels)
        {
            if (totalLevels == 0)
                return multiplierDefault;
    
            float multiplier = multiplierDefault;
            int levelsProcessed = 0;
            int tierIndex = 0;
    
            while (levelsProcessed < totalLevels)
            {
                // Get the increment for current tier (use last tier if we exceed our array)
                float currentIncrement = tierIndex < tierIncrements.Count 
                    ? tierIncrements[tierIndex] 
                    : tierIncrements[^1];
        
                // Calculate how many levels we'll process in this tier
                int levelsToProcess = Mathf.Min(maxLevelsPerTier, totalLevels - levelsProcessed);
        
                // Add the increments for these levels
                multiplier += currentIncrement * levelsToProcess;
        
                levelsProcessed += levelsToProcess;
                tierIndex++;
            }
    
            return multiplier;
        }
        
#if UNITY_EDITOR
        [Button]
        public void ExportMultiplierValues()
        {
            string path = Path.Combine(Application.dataPath, "MultiplierValuesExport.csv");

            StringBuilder csv = new StringBuilder();

            csv.AppendLine("Index,Value");

            for (int i = 0; i < debugMultiplierValue.Count; i++)
            {
                csv.AppendLine($"{i + 1},{debugMultiplierValue[i]}");
            }

            File.WriteAllText(path, csv.ToString());

            Debug.Log("CSV exported to: " + path);

            UnityEditor.EditorUtility.RevealInFinder(path);
        }
#endif
    }
}
