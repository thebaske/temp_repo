using _01_Scripts.GameDataSystemScripts;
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
        [SerializeField] private GameObject taskRewardHolder;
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
            
            if (_isTaskClaimed)
            {
                UpdateDailyTaskUiToClaimed();
            }
            else
            {
                // Task completed, not claimed
                if (_taskProgress >= task.taskAmountToComplete)
                {
                    UpdateDailyTaskUiToCompleted();
                }
                else
                {
                    UpdateDailyTaskUiToInProgress();
                }
            }
        }

        private void UpdateDailyTaskUiToClaimed()
        {
            completedBackgroundImg.enabled = false;
            claimedTransparentCover.enabled = true;
            taskClaimedCheck.enabled = true;
            taskClaimBtn.enabled = false;
                
            taskRewardHolder.SetActive(false);
            taskProgressBarHolder.SetActive(false);
            taskStatusTxt.text = "COMPLETED!";
        }

        private void UpdateDailyTaskUiToCompleted()
        {
            completedBackgroundImg.enabled = true;
            claimedTransparentCover.enabled = false;
            taskClaimedCheck.enabled = false;
            taskClaimBtn.enabled = true;
            
            taskRewardHolder.SetActive(true);
            taskProgressBarHolder.SetActive(false);
            taskStatusTxt.text = "CLAIM REWARD!";
        }
        
        private void UpdateDailyTaskUiToInProgress()
        {
            completedBackgroundImg.enabled = false;
            claimedTransparentCover.enabled = false;
            taskClaimedCheck.enabled = false;
            taskClaimBtn.enabled = false;
            
            taskRewardHolder.SetActive(true);
            taskProgressBarHolder.SetActive(true);
            taskStatusTxt.text = "";
            
            taskProgressBarImg.fillAmount = _taskProgress / (float) _myTask.taskAmountToComplete;
            taskProgressTxt.text = $"{_taskProgress}/{_myTask.taskAmountToComplete}";
        }

        public DailyTaskSO GetMyTask() => _myTask;
        
        public int GetTaskProgress() => _taskProgress;
        
        public bool IsTaskCompleted() => _isTaskCompleted;
        
        public bool IsTaskClaimed() => _isTaskClaimed;
    }
}
