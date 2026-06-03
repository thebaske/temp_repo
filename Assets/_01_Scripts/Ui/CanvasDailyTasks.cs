using System;
using System.Collections.Generic;
using _01_Scripts.GameDataSystemScripts;
using TMPro;
using UnityEngine;

namespace _01_Scripts.Ui
{
    public class CanvasDailyTasks : MonoBehaviour
    {
        [SerializeField] private Canvas canvas;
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
            canvas.enabled = true;
        }
        
        public void ClosePanel()
        {
            canvas.enabled = false;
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
