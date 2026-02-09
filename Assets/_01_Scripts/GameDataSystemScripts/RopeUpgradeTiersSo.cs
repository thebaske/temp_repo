using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.GameDataSystemScripts
{
    [CreateAssetMenu(fileName = "RopeUpgradeTiersSo", menuName = "Gameplay/RopeUpgradeTiersSo")]
    public class RopeUpgradeTiersSo : ScriptableObject
    {
        [SerializeField] public List<UpgradeTier> upgrades;
        
        public enum UpgradeType
        {
            AddRope,
            ChangeMaterial
        }
        
        [Serializable]
        public class UpgradeTier
        {
            [EnumToggleButtons]
            public UpgradeType upgradeType;

            [ShowIf(nameof(IsChangeMaterial))]
            [Required]
            public Material material;

            private bool IsChangeMaterial()
            {
                return upgradeType == UpgradeType.ChangeMaterial;
            }
        }
    }
}
