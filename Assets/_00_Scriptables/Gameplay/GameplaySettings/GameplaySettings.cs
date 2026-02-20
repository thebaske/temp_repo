using _01_Scripts.Gameplay.Gameplay_Settings;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _00_Scriptables.Gameplay.GameplaySettings
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "GameplaySettings/Settings")]
    public class GameplaySettings : ScriptableObject
    {
        public ProjectileSettings projectileSettings;
        public VelocityUsageSettings velocityUsageSettings;
        
        [Space] 
        [FoldoutGroup("Upgrades")] public UpgradeSettings slingshotUpgradeSettings;
        [FoldoutGroup("Upgrades")] public UpgradeSettings gliderUpgradeSettings;
        [FoldoutGroup("Upgrades")] public UpgradeSettings boardUpgradeSettings;
        [FoldoutGroup("Upgrades")] public UpgradeSettings boosterUpgradeSettings;
        [FoldoutGroup("Upgrades")] public UpgradeSettings multiplierUpgradeSettings;
        
#if UNITY_EDITOR
        private void OnValidate()
        {
            slingshotUpgradeSettings.ReactToOnValidate();
            gliderUpgradeSettings.ReactToOnValidate();
            boardUpgradeSettings.ReactToOnValidate();
            multiplierUpgradeSettings.ReactToOnValidate();
            boosterUpgradeSettings.ReactToOnValidate();
        }
#endif
    }
}

