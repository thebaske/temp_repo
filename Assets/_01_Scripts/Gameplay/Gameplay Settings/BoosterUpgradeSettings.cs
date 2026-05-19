using System;
using System.Collections.Generic;
using UnityEngine;

namespace _01_Scripts.Gameplay.Gameplay_Settings
{
    [Serializable]
    public class BoosterUpgradeSettings : UpgradeSettings
    {
        [Header("Fixed pricing")]
        public List<PricesForLevel> pricesForLevels;
        
        [Serializable]
        public class PricesForLevel
        {
            public List<int> prices;
        }
    }
}
