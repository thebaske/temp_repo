using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Interfaces;
using _01_Scripts.Ui;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace _01_Scripts.Managers
{
    public class DailyTasksManager : MonoBehaviour, ISaveData
    {
        [Header("References")] 
        [SerializeField] private CanvasDailyTasks canvasDailyTasks;
        [SerializeField] private Image taskClaimableNotificationIcon;
        [SerializeField] private List<DailyTaskSO.DailyTaskType> requiredTaskTypes;
        [SerializeField] private List<DailyTaskSO> allDailyTasks;
        
        // ----- Private -----
        [Space]
        [SerializeField, ReadOnly] private List<DailyTaskSO> currentTasks;
        [SerializeField, ReadOnly] private List<DailyTaskSO> completedTasks;
        [SerializeField, ReadOnly] private List<DailyTaskSO> claimedTasks;
        
        private List<CurrentTasksSaveData> _currentTasksSaveData;
        private DateTime _lastGeneratedTasksDate;
        
        public static DailyTasksManager Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
            LoadData();
        }

        private void Start()
        {
            SaveCaller.Instance.AddSaver(this);
            Setup();
            StartCoroutine(UpdateTimerRoutine());
        }

        private void Setup()
        {
            // Check daily tasks here, if its a new day generate new tasks and wipe the old ones
            // If its the same day load saved data
            DateTime date = DateTime.Now.Date;
            
            // Not today, generate new tasks
            if (_lastGeneratedTasksDate != date)
            {
                // Purge old tasks
                DeleteTasksSavedData();
                GenerateNewDailyTasks();
            }
            // Same day
            else
            {
                // Load saved data
                LoadSavedDailyTasks();
            }
        }

        private void GenerateNewDailyTasks()
        {
            DateTime date = DateTime.Now.Date;
            _lastGeneratedTasksDate = date;
            
            currentTasks = GenerateTasksForDate(canvasDailyTasks.GetDailyTaskUiCount(), date);
            
            // Fill those task cards
            for (var i = 0; i < currentTasks.Count; i++)
            {
                DailyTaskUi dailyTaskUi = canvasDailyTasks.GetDailyTaskUiByIndex(i);
                    
                dailyTaskUi.Setup(currentTasks[i], 0, false);
            }
        }

        private List<DailyTaskSO> GenerateTasksForDate(int taskCount, DateTime date)
        {
            if (allDailyTasks == null || allDailyTasks.Count == 0)
                return new List<DailyTaskSO>();

            // Example: 20260526
            int seed = date.Year * 10000 +
                       date.Month * 100 +
                       date.Day;

            System.Random rng = new System.Random(seed);
            
            List<DailyTaskSO> result = new();
            HashSet<DailyTaskSO.DailyTaskType> usedTypes = new();

            // ------------------------------------------------------------------
            // Add required task types first
            // ------------------------------------------------------------------
            foreach (DailyTaskSO.DailyTaskType requiredType in requiredTaskTypes)
            {
                List<DailyTaskSO> candidates = allDailyTasks
                    .Where(task => task.taskType == requiredType)
                    .ToList();

                if (candidates.Count == 0)
                {
                    Debug.LogWarning(
                        $"No DailyTaskSO found for required type {requiredType}");
                    continue;
                }

                DailyTaskSO selectedTask =
                    candidates[rng.Next(candidates.Count)];

                result.Add(selectedTask);
                usedTypes.Add(requiredType);
            }
            
            // ------------------------------------------------------------------
            // Fill remaining slots with unique types
            // ------------------------------------------------------------------
            List<DailyTaskSO> remainingTasks = allDailyTasks
                .Where(task => !usedTypes.Contains(task.taskType))
                .ToList();

            // Fisher-Yates shuffle
            for (int i = remainingTasks.Count - 1; i > 0; i--)
            {
                int swapIndex = rng.Next(i + 1);

                (remainingTasks[i], remainingTasks[swapIndex]) =
                    (remainingTasks[swapIndex], remainingTasks[i]);
            }

            foreach (DailyTaskSO task in remainingTasks)
            {
                if (result.Count >= taskCount)
                    break;

                if (usedTypes.Contains(task.taskType))
                    continue;

                result.Add(task);
                usedTypes.Add(task.taskType);
            }

            return result;
        }

        private void LoadSavedDailyTasks()
        {
            // If we have something saved
            if (_currentTasksSaveData != null && _currentTasksSaveData.Count > 0)
            {
                // Fill those task cards
                for (var i = 0; i < _currentTasksSaveData.Count; i++)
                {
                    var currentTaskSaveData = _currentTasksSaveData[i];
                    DailyTaskSO taskSettings = allDailyTasks[currentTaskSaveData.taskIndexInAllTasks];
                    
                    DailyTaskUi dailyTaskUi = canvasDailyTasks.GetDailyTaskUiByIndex(i);
                    
                    dailyTaskUi.Setup(taskSettings, currentTaskSaveData.taskProgress, currentTaskSaveData.taskClaimed);
                    
                    currentTasks.Add(taskSettings);
                }
            }
        }

        private IEnumerator UpdateTimerRoutine()
        {
            while (true)
            {
                canvasDailyTasks.UpdateDailyTaskTimeLeft(GetResetTimerText());

                yield return new WaitForSeconds(1f);
            }
        }

        private static string GetResetTimerText()
        {
            DateTime now = DateTime.Now;
            DateTime nextReset = now.Date.AddDays(1);

            TimeSpan remaining = nextReset - now;

            return $"{remaining.Hours}h {remaining.Minutes}m";
        }

        public void InformThatTaskIsCompleted(DailyTaskSO task)
        {
            completedTasks.Add(task);
            taskClaimableNotificationIcon.enabled = true;
        }

        public void InformThatTaskIsClaimed(DailyTaskSO task)
        {
            completedTasks.Remove(task);
            claimedTasks.Add(task);
            
            if (completedTasks.Count == 0)
                taskClaimableNotificationIcon.enabled = false;
        }
        
        public void SaveData()
        {
            _currentTasksSaveData.Clear();
            
            foreach (DailyTaskSO taskSettings in currentTasks)
            {
                DailyTaskUi dailyTaskUi = canvasDailyTasks.GetDailyTaskUiBasedOnTask(taskSettings);
                
                DailyTaskSO dailyTaskSoFromUi = dailyTaskUi.GetMyTask();
                int indexForTask = 0;
                
                for (int i = 0; i < allDailyTasks.Count; i++)
                {
                    if (dailyTaskSoFromUi == allDailyTasks[i])
                    {
                        indexForTask = i;
                        break;
                    }
                }
                
                _currentTasksSaveData.Add(new CurrentTasksSaveData(indexForTask, dailyTaskUi.GetTaskProgress(), dailyTaskUi.IsTaskClaimed()));
            }
            
            ES3.Save("CurrentTasksSaveData", _currentTasksSaveData);
            ES3.Save("LastGeneratedTasksDate", _lastGeneratedTasksDate);
        }

        public void LoadData()
        {
            if (ES3.KeyExists("CurrentTasksSaveData"))
                _currentTasksSaveData = ES3.Load<List<CurrentTasksSaveData>>("CurrentTasksSaveData");
            else
                _currentTasksSaveData = new List<CurrentTasksSaveData>();
            
            _lastGeneratedTasksDate = ES3.Load<DateTime>("LastGeneratedTasksDate", DateTime.MinValue.Date);
        }

        public void ResetData()
        {
            DeleteTasksSavedData();
        }

        private void DeleteTasksSavedData()
        {
            _currentTasksSaveData.Clear();
            
            if (ES3.KeyExists("CurrentTasksSaveData"))
                ES3.DeleteKey("CurrentTasksSaveData");
        }
        
        [Serializable]
        private class CurrentTasksSaveData
        {
            public int taskIndexInAllTasks;
            public int taskProgress;
            public bool taskClaimed;

            public CurrentTasksSaveData(int taskIndexInAllTasks, int taskProgress, bool taskClaimed)
            {
                this.taskIndexInAllTasks = taskIndexInAllTasks;
                this.taskProgress = taskProgress;
                this.taskClaimed = taskClaimed;
            }
        }
    }
}
