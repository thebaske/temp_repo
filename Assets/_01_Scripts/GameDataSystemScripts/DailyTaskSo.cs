using System;
using DataSystem;
using UnityEngine;
using UnityEngine.Events;

namespace _01_Scripts.GameDataSystemScripts
{
    [Serializable]
    [CreateAssetMenu(fileName = "DailyTaskSO", menuName = "Gameplay/DailyTaskSO")]
    public class DailyTaskSO : ScriptableObject
    {
        public Sprite taskIcon;
        public string taskDescription;
        public int taskAmountToComplete;
        public TaskProgressType taskProgressType;
        public DailyTaskType taskType;
        public DailyTaskDifficulty taskDifficulty;
        [Space]
        public RewardType rewardType;
        public int rewardAmount;
        public float rewardAmountMultiplier;
        [Space]
        public GameEvent eventToListenTo;
        
        public UnityAction OnTaskCompleted;

        public enum TaskProgressType
        {
            Additive,
            LargestValue
        }
        
        public enum DailyTaskType
        {
            OpenApp,
            ReachSpeed,
            UpgradeSlingshot,
            UpgradeGlider,
            UpgradeBoard,
            UpgradeIncome,
            UpgradeBooster,
            CompleteLevel,
            UseJumpPad,
            UseSlingshot,
            OpenChest,
            SurfTotal,
            GlideTotal,
            CollectCoins,
            CollectGems,
            UseBooster
        }
        
        public enum RewardType
        {
            Gems,
            PremiumGems,
            WoodenChest
        }
        
        public enum DailyTaskDifficulty
        {
            Easy, Medium, Hard
        }
    }
}