using System;
using System.Collections.Generic;
using _01_Scripts.Gameplay;
//using Tabtale.TTPlugins;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class Analytics : MonoBehaviour
    {
        public static Analytics Instance { get; private set; }

        private const int LevelsPerCycle = 10;
        private const int PercentStep = 10;
        
        private int _currentLevel;
        private int _noOfChestsOpened;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
           // TTPCore.Setup();
           
           _currentLevel = PlayerPrefs.GetInt("_currentLevel", 1);
           _noOfChestsOpened = PlayerPrefs.GetInt("_noOfChestsOpened", 0);
        }
        public Dictionary<string, object> parameters;

        /// <summary>
        /// Call when a level starts.
        /// MissionStarted(level)
        /// The first level is 1 (not 0).
        /// </summary>
        public void CallLevelStarted(int level)
        {
            Debug.Log($"#analytics LevelStarted: playerLevel={level}");

            // CLIK MissionStarted
            parameters= new Dictionary<string, object>();
            parameters.Add("missionName", $"Level_{level}");

            // First level must be 1, not 0
          // TTPGameProgression.FirebaseEvents.MissionStarted(level, parameters);
        }

        /// <summary>
        /// Call when a level is successfully completed.
        /// After MissionComplete, you should increment the mission ID on the game side.
        /// </summary>
        public void CallLevelCompleted(int level)
        {
            Debug.Log($"#analytics LevelCompleted: playerLevel={level}");

            // CLIK MissionComplete
            var parameters = new Dictionary<string, object>();
            parameters.Add("missionName", $"Level_{level}");

          // TTPGameProgression.FirebaseEvents.MissionComplete(parameters);
        }

        /// <summary>
        /// Call when a level is failed (pre-revive or final fail).
        /// After MissionFailed, DO NOT increment mission ID.
        /// </summary>
        public void CallLevelFailed(int level)
        {
            Debug.Log($"#analytics LevelFailed: playerLevel={level}");

            // CLIK MissionFailed
             var parameters = new Dictionary<string, object>();
             parameters.Add("missionName", $"Level_{level}");

          //  TTPGameProgression.FirebaseEvents.MissionFailed(parameters);
        }

        public void CallGameStart()
        {
            LevelStarted(_currentLevel);
        }

        public void CallGameEnd()
        {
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
            
            PlayerPrefs.SetInt("_currentLevel", _currentLevel);
            PlayerPrefs.Save();
        }

        // When level has passed - 100% reached - trigger all not trigger events before 100%
        public void CallGameCompleted()
        {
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
        }

        private int GetRequiredPercent()
        {
            int levelInCycle = (_currentLevel - 1) % LevelsPerCycle + 1;
            return levelInCycle * PercentStep;
        }

        private void LevelStarted(int level)
        {
            Debug.Log($"#analytics LevelStarted: playerLevel={level}");
        }

        private void LevelCompleted(int level)
        {
            Debug.Log($"#analytics LevelCompleted: playerLevel={level}");
        }

        private void LevelFailed(int level)
        {
            Debug.Log($"#analytics LevelFailed: playerLevel={level}");
        }

        public void CallChestOpened()
        {
            _noOfChestsOpened++;
            Debug.Log($"#analytics ChestOpened: _noOfChestsOpened={_noOfChestsOpened}");
            
            PlayerPrefs.SetInt("_noOfChestsOpened", _noOfChestsOpened);
            PlayerPrefs.Save();
        }
    }
}
