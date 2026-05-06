using System;
using _01_Scripts.GameDataSystemScripts;
using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.Gameplay.Gameplay_Settings
{
    [Serializable]
    public class RewardSettings
    {
        public float rewardPerMeter;
        public int coinPerAirTime;
        public float coinAirTimeDistanceMultiplier;
        public float airTimeDisplayFadeDuration;
        public float airTimeDisplayDelay;
        public int levelEndGemReward;
        public float levelEndSpawnRewardDelay;
        public float moveToUiDuration;
        public Ease movetoUiEase;
        [Header("Reward Drop Settings")]
        public RewardSpawnSettingsSo crashCoinRewardSettings;
        public RewardSpawnSettingsSo crashGemRewardSettings;
        public RewardSpawnSettingsSo levelWonGemRewardSettings;
    }
}
