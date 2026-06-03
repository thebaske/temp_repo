using System.Collections.Generic;
using _01_Scripts.GameDataSystemScripts;
using TMPro;
using UnityEngine;

namespace _01_Scripts.Ui
{
    public class CanvasDailyTasks : MonoBehaviour
    {
        [SerializeField] private GameObject panelHolder;
        [SerializeField] private TMP_Text dailyTaskTimeLeftTxt;
        [SerializeField] private List<DailyTaskUi> dailyTaskUis;

        public void OpenPanel()
        {
            panelHolder.SetActive(true);
        }
        
        public void ClosePanel()
        {
            panelHolder.SetActive(false);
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
