using System;
using System.Collections.Generic;
using _01_Scripts.GameDataSystemScripts;

namespace _01_Scripts.Gameplay.Gameplay_Settings
{
    [Serializable]
    public class RopeUpgradeSettings : UpgradeSettings
    {
        public List<RopeUpgradeTiersSo> ropeUpgrades;
    }
}
