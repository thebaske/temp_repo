using System;
using System.Collections.Generic;
using _01_Scripts.Gameplay.Gameplay_Settings;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _00_Scriptables.Gameplay.GameplaySettings
{
    public enum VelocityMechanicType
    {
        VelocitySpend,      // Surface-based velocity spending (0_main)
        DistanceEnvelope    // Distance-based envelope system (current)
    }

    [CreateAssetMenu(fileName = "GameSettings", menuName = "GameplaySettings/Settings")]
    public class GameplaySettings : ScriptableObject
    {
        [Header("AB Test")]
        public VelocityMechanicType activeVelocityMechanic = VelocityMechanicType.DistanceEnvelope;

        public ProjectileSettings projectileSettings;
        public VelocityUsageSettings velocityUsageSettings;
        public RewardSettings rewardSettings;
        public CoinDriverSettings coinDriverSettings;
        public CoinDriverSettings gemDriverSettings;
        [Space] 
        [FoldoutGroup("Upgrades")] public RopeUpgradeSettings slingshotUpgradeSettings;
        [FoldoutGroup("Upgrades")] public UpgradeSettings gliderUpgradeSettings;
        [FoldoutGroup("Upgrades")] public UpgradeSettings boardUpgradeSettings;
        [FoldoutGroup("Upgrades")] public BoosterUpgradeSettings boosterUpgradeSettings;
        [FoldoutGroup("Upgrades")] public MultiplierUpgradeSettings multiplierUpgradeSettings;
        [Space]
        [FoldoutGroup("Upgrades")] public UpgradesShakerSettings upgradesShakerSettings;
        [Space]
        
        [FoldoutGroup("Ages")] public List<AgeTextsData> ages;
        [FoldoutGroup("Other")] public GeneralGameplaySettings generalGameplaySettings;

        [Serializable]
        public class GeneralGameplaySettings
        {
            [Header("Speed FOV")]
            public Vector2 speedFovMinMaxFov;
            public float speedFovBoostChangeSpeed;
            public float speedFovUnBoostChangeSpeed;
            [Header("Speed Particle")]
            public float speedParticleMinSpeedThreshold;
            public float speedParticleMaxSpeedThreshold;
            public float speedParticleMinRate;
            public float speedParticleMaxRate;
            
            [Header("Delays And Intervals")]
            public float launchOnboardLoadingScreenHideDelay;
            public float surfaceContactAudioFadeSpeed;
            public float sandHapticPlayInterval;
            public float ragdollLaunchForce;
        }
        
#if UNITY_EDITOR
        private void OnValidate()
        {
            projectileSettings.ActiveMechanic = activeVelocityMechanic;
            velocityUsageSettings.ActiveMechanic = activeVelocityMechanic;
            slingshotUpgradeSettings.ReactToOnValidate();
            gliderUpgradeSettings.ReactToOnValidate();
            boardUpgradeSettings.ReactToOnValidate();
            multiplierUpgradeSettings.ReactToOnValidate();
            boosterUpgradeSettings.ReactToOnValidate();
        }
#endif
    }
}

