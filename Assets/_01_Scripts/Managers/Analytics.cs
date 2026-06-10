using System;
using System.Collections.Generic;
using _01_Scripts.Gameplay;
using _01_Scripts.Interfaces;
//using Tabtale.TTPlugins;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class Analytics : MonoBehaviour, ISaveData
    {
        public static Analytics Instance { get; private set; }

        private const int LevelsPerCycle = 10;
        private const int PercentStep = 10;
        
        private int _currentLevel;
        private int _noOfChestsOpened;

        private bool _levelStarted;
        private bool _levelFinished;

        private bool _setupDone;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            try
            { 
                //TTPCore.Setup();
            }
            catch (Exception e)
            {
                var errorParams = new Dictionary<string, object>();
                errorParams.Add("skd_error", e);
                //TTPAnalytics.LogEvent("sdk_setup_error", errorParams, false, false);
                
                Console.WriteLine(e);
                throw;
            }
        }

        private void Start()
        {
            Setup();
        }

        private void Setup()
        {
            if (_setupDone) return;
            
            SaveCaller.Instance.AddSaver(this);
            LoadData();

            _setupDone = true;
        }

        public void CallGameStart()
        {
            // Call setup again just in case that sdk error stops it from being called in start
            Setup();
            
            LevelStarted(_currentLevel);
        }

        public void CallGameEnd()
        {
            // Don' call game end if level started is not called, this is an error
            if (!_levelStarted)
            {
                var errorParams = new Dictionary<string, object>();
                errorParams.Add("progress_error", "Calling game end before level started!");
                //TTPAnalytics.LogEvent("level_end_error", errorParams, false, false);
                return;
            }
            
            int requiredPercent = GetRequiredPercent();

            int reachedPercent = Mathf.FloorToInt(DistanceTracker.Instance.CurrentPercent);
            
            if (reachedPercent >= requiredPercent)
            {
                LevelCompleted(_currentLevel);
                _currentLevel++;
            }
            else
            {
                LevelFailed(_currentLevel);
            }
            
            SaveData();
        }

        // When level has passed - 100% reached - trigger all not trigger events before 100%
        public void CallGameCompleted()
        {
            // Don' call game completed if level started is not called, this is an error
            if (!_levelStarted)
            {
                var errorParams = new Dictionary<string, object>();
                errorParams.Add("progress_error", "Calling game completed before level started!");
                //TTPAnalytics.LogEvent("level_completed_error", errorParams, false, false);
                return;
            }
            
            int startLevel = _currentLevel;

            // Determine cycle boundary (10, 20, 30, etc.)
            int cycleIndex = (_currentLevel - 1) / LevelsPerCycle;
            int endOfCycleLevel = (cycleIndex + 1) * LevelsPerCycle;

            for (int level = startLevel; level <= endOfCycleLevel; level++)
            {
                // Complete current level
                LevelCompleted(level);

                // If not the last in cycle start next level
                if (level < endOfCycleLevel)
                {
                    LevelStarted(level + 1);
                }
            }

            // Move progression to next level after cycle
            _currentLevel = endOfCycleLevel + 1;
            
            SaveData();
        }

        private int GetRequiredPercent()
        {
            int levelInCycle = (_currentLevel - 1) % LevelsPerCycle + 1;
            return levelInCycle * PercentStep;
        }

        private void LevelStarted(int level)
        {
            if (_levelStarted) return;

            _levelStarted = true;
            _levelFinished = false;
            
            Debug.Log($"#analytics LevelStarted: playerLevel={level}");
            // CLIK MissionStarted
            var parameters = new Dictionary<string, object>();
            parameters.Add("missionName", $"Level_{level}");

            // First level must be 1, not 0
            //TTPGameProgression.FirebaseEvents.MissionStarted(level, parameters);
        }

        private void LevelCompleted(int level)
        {
            if (_levelFinished) return;

            _levelFinished = true;
            _levelStarted = false;
            
            Debug.Log($"#analytics LevelCompleted: playerLevel={level}");
            // CLIK MissionComplete
            var parameters = new Dictionary<string, object>();
            parameters.Add("missionName", $"Level_{level}");

            //TTPGameProgression.FirebaseEvents.MissionComplete(parameters);
        }

        private void LevelFailed(int level)
        {
            if (_levelFinished) return;

            _levelFinished = true;
            _levelStarted = false;
            
            Debug.Log($"#analytics LevelFailed: playerLevel={level}");
            // CLIK MissionFailed
            var parameters = new Dictionary<string, object>();
            parameters.Add("missionName", $"Level_{level}");

            //TTPGameProgression.FirebaseEvents.MissionFailed(parameters);
        }

        public void CallChestOpened()
        {
            _noOfChestsOpened++;
            Debug.Log($"#analytics ChestOpened: _noOfChestsOpened={_noOfChestsOpened}");

            var parameters = new Dictionary<string, object>();
            parameters.Add("chestNumber", _noOfChestsOpened);
            //TTPAnalytics.LogEvent("chest_opened", parameters, false, false);

            SaveData();
        }

        public void SaveData()
        {
            ES3.Save("_currentLevel", _currentLevel);
            ES3.Save("_noOfChestsOpened", _noOfChestsOpened);
        }

        public void LoadData()
        {
            _currentLevel = ES3.Load("_currentLevel", 1);
            _noOfChestsOpened = ES3.Load("_noOfChestsOpened", _noOfChestsOpened);
        }

        public void ResetData()
        {
        }
    }
}
