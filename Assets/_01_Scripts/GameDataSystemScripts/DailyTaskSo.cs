using System;
using DataSystem;
using Sirenix.OdinInspector;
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

        public UnityAction OnTaskCompleted;
        
        [Space]
        public bool rewardMoney;
        [ShowIf("rewardMoney")]
        public int moneyReward;

        public bool rewardGems;
        [ShowIf("rewardGems")]
        public int gemsReward;
        
        public bool rewardPremiumGems;
        [ShowIf("rewardPremiumGems")]
        public int premiumGemsReward;
        
        public GameEvent eventToListenTo;
        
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
            UseSlingshot
        }
    }
}