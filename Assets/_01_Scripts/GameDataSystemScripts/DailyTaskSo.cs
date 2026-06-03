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
        public DailyTaskType taskType;
        public RewardType rewardType;
        public int rewardAmount;
        public GameEvent eventToListenTo;
        
        public UnityAction OnTaskCompleted;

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
            OpenChest
        }
        
        public enum RewardType
        {
            Gems,
            PremiumGems,
            WoodenChest
        }
    }
}