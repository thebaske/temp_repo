using System;
using System.Collections.Generic;
using _01_Scripts.Gameplay.Gameplay_Settings;
using BasicCore.Helpers.TrackValue;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _00_Scriptables.Gameplay.GameplaySettings
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "GameplaySettings/Settings")]
    public class GameplaySettings : ScriptableObject
    {
        public ProjectileSettings projectileSettings;
        public VelocityUsageSettings velocityUsageSettings;
        public RewardSettings rewardSettings;
        [TrackProperty]public bool UseJoystickNavigation;
        [Space] 
        [FoldoutGroup("Upgrades")] public UpgradeSettings slingshotUpgradeSettings;
        [FoldoutGroup("Upgrades")] public UpgradeSettings gliderUpgradeSettings;
        [FoldoutGroup("Upgrades")] public UpgradeSettings boardUpgradeSettings;
        [FoldoutGroup("Upgrades")] public UpgradeSettings boosterUpgradeSettings;
        [FoldoutGroup("Upgrades")] public UpgradeSettings multiplierUpgradeSettings;
        [Space]
        [FoldoutGroup("Upgrades")] public UpgradesShakerSettings upgradesShakerSettings;
        [Space]
        
        [FoldoutGroup("Ages")] public List<AgeTextsData> ages;
        [FoldoutGroup("Other")] public OtherSetting otherSetting;
        public bool UseGlideDistance = false;

        [Serializable]
        public class OtherSetting
        {
            public float launchOnboardLoadingScreenHideDelay;
        }
        
        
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

