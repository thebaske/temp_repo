using System;
using System.Collections.Generic;
using _01_Scripts.GameDataSystemScripts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _01_Scripts.Ui
{
    public class CanvasDailyTasks : MonoBehaviour
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private ScrollRect scrollRect;
        [SerializeField] private TMP_Text dailyTaskTimeLeftTxt;
        [SerializeField] private List<DailyTaskUi> dailyTaskUis;

        private void Awake()
        {
            // Setup canvas
            canvas.enabled = true;
            canvas.enabled = false;
        }

        public void OpenPanel()
        {
            UpdateDailyTaskUisOrder();
            canvas.enabled = true;
            scrollRect.verticalNormalizedPosition = 1f;
        }
        
        public void ClosePanel()
        {
            canvas.enabled = false;
        }

        private void UpdateDailyTaskUisOrder()
        {
            foreach (DailyTaskUi dailyTaskUi in dailyTaskUis)
            {
                dailyTaskUi.SetOrderBasedOnState();
            }
        }

        public void UpdateDailyTaskTimeLeft(string timeLeft)
        {
            dailyTaskTimeLeftTxt.text = timeLeft;
        }
        
        public int GetDailyTaskUiCount() => dailyTaskUis.Count;
        
        public DailyTaskUi GetDailyTaskUiByIndex(int index) => dailyTaskUis[index];

        public DailyTaskUi GetDailyTaskUiBasedOnTask(DailyTaskSO dailyTaskSo)
        {
            foreach (DailyTaskUi dailyTaskUi in dailyTaskUis)
            {
                if (dailyTaskUi.GetMyTask() == dailyTaskSo)
                    return dailyTaskUi;
            }
            
            Debug.LogError("Couldn't find daily task ui with given daily task!");
            return null;
        }
    }
}
