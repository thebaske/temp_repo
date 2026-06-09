using System;
using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Managers;
using _01_Scripts.UI;
using BasicTools.InjectorMaster;
using GameSystems.ChestReward;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.ProceduralImage;

namespace _01_Scripts.Ui
{
    public class DailyTaskUi : MonoBehaviour
    {
        [Header("References")] 
        [SerializeField] private Image activeBackgroundImg;
        [SerializeField] private ProceduralImage iconHolder;
        [SerializeField] private TMP_Text taskDescriptionTxt;
        [SerializeField] private Image taskRewardIconHolder;
        [SerializeField] private TMP_Text taskRewardTxt;
        [SerializeField] private GameObject taskProgressBarHolder;
        [SerializeField] private TMP_Text taskProgressTxt;
        [SerializeField] private Image taskProgressBarImg;
        [Space]
        [SerializeField] private Image completedBackgroundImg;
        [SerializeField] private ProceduralImage taskClaimedCheck;
        [SerializeField] private TMP_Text taskStatusTxt;
        [SerializeField] private Button taskClaimBtn;
        [Space]
        [SerializeField] private Image claimedTransparentCover;
        
        [Header("Settings")]
        [SerializeField] private Sprite rewardGemsSprite;
        [SerializeField] private Sprite rewardPremiumGemsSprite;
        [SerializeField] private Sprite rewardWoodenChestSprite;
        
        private DailyTaskSO _myTask;
        private int _taskProgress;
        private bool _isTaskCompleted;
        private bool _isTaskClaimed;

        public void Setup(DailyTaskSO task, int progress, bool claimed)
        {
            _myTask = task;
            _taskProgress = progress;
            _isTaskClaimed = claimed;

            // General for all
            iconHolder.sprite = task.taskIcon;
            taskDescriptionTxt.text = task.taskDescription;
            activeBackgroundImg.enabled = true;
            taskRewardTxt.text = task.rewardAmount.ToString();

            switch (task.rewardType)
            {
                case DailyTaskSO.RewardType.Gems:
                    taskRewardIconHolder.sprite = rewardGemsSprite;
                    break;
                case DailyTaskSO.RewardType.PremiumGems:
                    taskRewardIconHolder.sprite = rewardPremiumGemsSprite;
                    break;
                case DailyTaskSO.RewardType.WoodenChest:
                    taskRewardIconHolder.sprite = rewardWoodenChestSprite;
                    taskRewardTxt.enabled = false;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            if (_isTaskClaimed)
            {
                UpdateDailyTaskUiToClaimed();
                DailyTasksManager.Instance.InformThatTaskIsClaimed(_myTask);
            }
            else
            {
                // Task completed, not claimed
                if (_taskProgress >= task.taskAmountToComplete)
                {
                    _isTaskCompleted = true;
                    UpdateDailyTaskUiToCompleted();
                    DailyTasksManager.Instance.InformThatTaskIsCompleted(_myTask);
                }
                else
                {
                    UpdateDailyTaskUiToInProgress();
                    _myTask.eventToListenTo.OnRaiseInt += OnTaskEventUpdate;
                }
            }
        }

        private void OnTaskEventUpdate(int progressAmount)
        {
            switch (_myTask.taskProgressType)
            {
                case DailyTaskSO.TaskProgressType.Additive:
                    _taskProgress += progressAmount;
                    break;
                case DailyTaskSO.TaskProgressType.LargestValue:
                    if (progressAmount > _taskProgress)
                        _taskProgress = progressAmount;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            UpdateTaskProgress();

            if (_taskProgress >= _myTask.taskAmountToComplete)
            {
                _isTaskCompleted = true;
                UpdateDailyTaskUiToCompleted();
                _myTask.eventToListenTo.OnRaiseInt -= OnTaskEventUpdate;
                DailyTasksManager.Instance.InformThatTaskIsCompleted(_myTask);
            }
        }

        private void OnDestroy()
        {
            if (_myTask == null) return;
            _myTask.eventToListenTo.OnRaiseInt -= OnTaskEventUpdate;
        }

        private void UpdateDailyTaskUiToClaimed()
        {
            completedBackgroundImg.enabled = false;
            claimedTransparentCover.enabled = true;
            taskClaimedCheck.enabled = true;
            taskClaimBtn.enabled = false;

            taskRewardIconHolder.enabled = false;
            taskRewardTxt.enabled = false;
            taskProgressBarHolder.SetActive(false);
            taskStatusTxt.text = "COMPLETED!";
        }

        private void UpdateDailyTaskUiToCompleted()
        {
            completedBackgroundImg.enabled = true;
            claimedTransparentCover.enabled = false;
            taskClaimedCheck.enabled = false;
            taskClaimBtn.enabled = true;
            
            taskRewardIconHolder.enabled = true;
            taskRewardTxt.enabled = true;
            taskProgressBarHolder.SetActive(false);
            taskStatusTxt.text = "CLAIM REWARD!";
        }
        
        private void UpdateDailyTaskUiToInProgress()
        {
            completedBackgroundImg.enabled = false;
            claimedTransparentCover.enabled = false;
            taskClaimedCheck.enabled = false;
            taskClaimBtn.enabled = false;
            
            taskRewardIconHolder.enabled = true;
            taskRewardTxt.enabled = true;
            taskProgressBarHolder.SetActive(true);
            taskStatusTxt.text = "";
            
            UpdateTaskProgress();
        }

        private void UpdateTaskProgress()
        {
            taskProgressBarImg.fillAmount = _taskProgress / (float) _myTask.taskAmountToComplete;
            taskProgressTxt.text = $"{_taskProgress}/{_myTask.taskAmountToComplete}";
        }

        public void SetOrderBasedOnState()
        {
            if (_isTaskClaimed)
                transform.SetAsLastSibling();
            else if (_isTaskCompleted)
            {
                transform.SetAsFirstSibling();
            }
        }

        public void ClaimTask()
        {
            if (_isTaskClaimed) return;
            
            _isTaskClaimed = true;

            switch (_myTask.rewardType)
            {
                case DailyTaskSO.RewardType.Gems:
                    GemsParticlePlayer.Instance.PlayParticleInUiPos(taskRewardIconHolder.transform.position, CurrencyCanvas.Instance.GetGemsIconTransform(), _myTask.rewardAmount);
                    Bank.Instance.AddCurrency(Bank.Currency.Gems, _myTask.rewardAmount);
                    break;
                case DailyTaskSO.RewardType.PremiumGems:
                    Bank.Instance.AddCurrency(Bank.Currency.PremiumGems, _myTask.rewardAmount);
                    break;
                case DailyTaskSO.RewardType.WoodenChest:
                    InjectorMaster.GetDependency<ChestTimer>(GetChestTimer);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            UpdateDailyTaskUiToClaimed();
            DailyTasksManager.Instance.InformThatTaskIsClaimed(_myTask);
        }
        
        [Button]
        public void DebugForceFinishTask()
        {
            OnTaskEventUpdate(_myTask.taskAmountToComplete);
        }

        [Button]
        public void AddProgress()
        {
            OnTaskEventUpdate(_myTask.taskAmountToComplete / 10);
        }

        private void GetChestTimer(ChestTimer chestTimer)
        {
            chestTimer.OpenChestDailyRW(1, _myTask.rewardAmountMultiplier);
        }

        public DailyTaskSO GetMyTask() => _myTask;
        
        public int GetTaskProgress() => _taskProgress;
        
        public bool IsTaskCompleted() => _isTaskCompleted;
        
        public bool IsTaskClaimed() => _isTaskClaimed;
    }
}
