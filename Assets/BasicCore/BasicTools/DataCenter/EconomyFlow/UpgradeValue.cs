using System;
using UnityEngine;
using UnityEngine.Events;

namespace BasicCore.BasicTools.DataCenter.EconomyFlow
{
    // Simplified Progression Modes based on your request
    public enum ProgressionMode
    {
        Manual,           // Uses manual arrays for all levels defined by numberOfLevels
        ManualInfinite,   // Uses manual arrays first, then continues infinitely with the provided multiplier
        Infinite          // Uses the Start Value/Price and the provided multiplier for all levels
    }

    [System.Serializable]
    [CreateAssetMenu(fileName = "SimplifiedUpgradeValue", menuName = "Economy/Simplified Upgrade Value")]
    public class UpgradeValue : ScriptableObject
    {
        [SerializeField] private DataValueTypes UpgradeValueName;
        public UnityAction<int> OnLevelChanged;
        public DataValueTypes GetUpgradeName => UpgradeValueName;
        // --- Core Fields ---
        [Header("Progression Setup")]
        [SerializeField] private ProgressionMode mode = ProgressionMode.Infinite;
        [Header("Start Data (Used for Infinite Mode & as Multiplier Base)")]
        [SerializeField] private float startValue = 1f;
        [SerializeField] private float startPrice = 1f;
        
        // --- Manual Mode Fields ---
        [Header("Manual Mode Setup")]
        [SerializeField] private int numberOfLevels = 10;
        [SerializeField] private float[] manualValuePoints;
        [SerializeField] private float[] manualPricePoints;

        // --- Runtime Level ---
        [Header("Runtime")]
        [SerializeField] private int level;
        
        // Public Accessors
        public int Level => level;
        public float StartValue => startValue;
        public float StartPrice => startPrice;
        public ProgressionMode Mode => mode;

        // Helper property for Odin Inspector's ShowIf
        private bool CanShowManualProps() => mode == ProgressionMode.Manual || mode == ProgressionMode.ManualInfinite;
        
        // --- Core Methods ---
        
        public void SetLevel(int l)
        {   
            if (l != level)
            {
                level = l;
                OnLevelChanged?.Invoke(level);
            }
        }

        public bool IsMaxedOut()
        {
            // Only Manual mode has a defined max level
            return mode == ProgressionMode.Manual && level >= numberOfLevels;
        }

        /// <summary>
        /// Gets the value at a specific level using the defined progression mode.
        /// </summary>
        /// <param name="targetLevel">The level to calculate the value for.</param>
        /// <param name="valueMultiplier">The external multiplier to use for Infinite progression.</param>
        /// <returns>The calculated value as a float.</returns>
        public float GetValueAtLevel(int targetLevel, float valueMultiplier)
        {
            if (targetLevel < 0) return 0f;

            if (mode == ProgressionMode.Manual)
            {
                // MANUAL: Use array lookup (extrapolation is kept simple as in original Manual mode)
                if (manualValuePoints != null && targetLevel < manualValuePoints.Length)
                {
                    return manualValuePoints[targetLevel];
                }
                // Simplified extrapolation: If level exceeds array, use last valid value
                return (manualValuePoints != null && manualValuePoints.Length > 0) 
                       ? manualValuePoints[manualValuePoints.Length - 1] 
                       : 0f;
            }
            else if (mode == ProgressionMode.ManualInfinite)
            {
                // MANUAL INFINITE: Hybrid progression
                int lastManualIndex = (manualValuePoints != null && manualValuePoints.Length > 0) ? manualValuePoints.Length - 1 : -1;

                if (targetLevel <= lastManualIndex)
                {
                    // Within Manual range
                    return manualValuePoints[targetLevel];
                }
                else if (lastManualIndex >= 0)
                {
                    // Beyond Manual range, use multiplier continuation from last manual point
                    int stepsBeyond = targetLevel - lastManualIndex;
                    float start = manualValuePoints[lastManualIndex];
                    
                    // Geometric progression: Value = Start * Multiplier ^ Steps
                    return start * Mathf.Pow(valueMultiplier, stepsBeyond);
                }
                // Fallback if no manual points: treat as Infinite mode starting from startValue at level 0
            }
            
            // INFINITE (or ManualInfinite fallback): Multiplier-based progression
            // Formula: Value = StartValue * Multiplier ^ Level
            return startValue * Mathf.Pow(valueMultiplier, targetLevel);
        }

        /// <summary>
        /// Gets the price at a specific level using the defined progression mode.
        /// </summary>
        /// <param name="targetLevel">The level to calculate the price for.</param>
        /// <param name="priceMultiplier">The external multiplier to use for Infinite progression.</param>
        /// <returns>The calculated price as a float.</returns>
        public float GetPriceAtLevel(int targetLevel, float priceMultiplier)
        {
            if (targetLevel < 0) return 0f;

            if (mode == ProgressionMode.Manual)
            {
                // MANUAL: Use array lookup
                if (manualPricePoints != null && targetLevel < manualPricePoints.Length)
                {
                    return manualPricePoints[targetLevel];
                }
                // Simplified extrapolation: If level exceeds array, use last valid price
                return (manualPricePoints != null && manualPricePoints.Length > 0) 
                       ? manualPricePoints[manualPricePoints.Length - 1] 
                       : 0f;
            }
            else if (mode == ProgressionMode.ManualInfinite)
            {
                // MANUAL INFINITE: Hybrid progression
                int lastManualIndex = (manualPricePoints != null && manualPricePoints.Length > 0) ? manualPricePoints.Length - 1 : -1;

                if (targetLevel <= lastManualIndex)
                {
                    // Within Manual range
                    return manualPricePoints[targetLevel];
                }
                else if (lastManualIndex >= 0)
                {
                    // Beyond Manual range, use multiplier continuation from last manual point
                    int stepsBeyond = targetLevel - lastManualIndex;
                    float start = manualPricePoints[lastManualIndex];
                    
                    // Geometric progression: Price = Start * Multiplier ^ Steps
                    return start * Mathf.Pow(priceMultiplier, stepsBeyond);
                }
                // Fallback if no manual points: treat as Infinite mode starting from startPrice at level 0
            }
            
            // INFINITE (or ManualInfinite fallback): Multiplier-based progression
            // Formula: Price = StartPrice * Multiplier ^ Level
            return startPrice * Mathf.Pow(priceMultiplier, targetLevel);
        }

        // Convenience methods for current level
        public float GetCurrentValue(float valueMultiplier)
        {
            return GetValueAtLevel(Level, valueMultiplier);
        }
        
        public float GetCurrentPrice(float priceMultiplier)
        {
            return GetPriceAtLevel(Level, priceMultiplier);
        }

      

        public void Load(DataValue<int> value)
        {
            level = value.Value;
            value.OnMyValueChanged += HandleValueChange;
        }

        private void HandleValueChange(DataValueTypes vt, int value) 
        {
            SetLevel(value);
        }
        // --- Editor Helpers ---
        
        private void OnValidate()
        {
            // Ensure array sizes match numberOfLevels in Manual and ManualInfinite modes
            if (CanShowManualProps())
            {
                // Ensure non-negative and non-zero levels for Manual
                numberOfLevels = Mathf.Max(1, numberOfLevels); 
                
                // Value Array Check
                if (manualValuePoints == null || manualValuePoints.Length != numberOfLevels)
                {
                    Array.Resize(ref manualValuePoints, numberOfLevels);
                }

                // Price Array Check
                if (manualPricePoints == null || manualPricePoints.Length != numberOfLevels)
                {
                    Array.Resize(ref manualPricePoints, numberOfLevels);
                }
            }
        }
    }
}