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

        // Current game level - We have level 1 or level 2 for now
        private int _currentLevel;
        private int _currentStep;

        private bool _hasStarted;
        
        public void CallGameStart()
        {
            _currentLevel = LevelLoaderManager.Instance.CurrentLevel;
            _currentStep = 0;
            LevelStarted(_currentLevel, _currentStep);

            _hasStarted = true;

            /*int mojlevel = PlayerPrefs.GetInt("mojLevel", 1);
            CallLevelStarted(mojlevel);
            Debug.Log("#analytics Game Start mojlevel " + mojlevel);*/
        }

        private void Update()
        {
            if (!_hasStarted) return;
            
            TrackLevelPercent();
        }

        private void TrackLevelPercent()
        {
            int currentPercent = Mathf.FloorToInt(DistanceTracker.Instance.CurrentPercent);

            // Convert percent to 10% step (0, 10, 20, ...)
            int newStep = (currentPercent / 10) * 10;

            // No change
            if (newStep <= _currentStep)
                return;

            // Complete previous step
            LevelCompleted(_currentLevel, _currentStep);

            // Start new step
            _currentStep = newStep;
            LevelStarted(_currentLevel, _currentStep);
        }
        
        public void CallGameEnd()
        {
            /*int mojlevel = PlayerPrefs.GetInt("mojLevel", 1);

            Debug.Log("#analytics Game End mojlevel " + mojlevel);
            CallLevelCompleted(mojlevel);
            mojlevel++;
            PlayerPrefs.SetInt("mojLevel", mojlevel);*/
            
        }

        private void LevelStarted(int level, int percent)
        {
            Debug.Log($"LevelStarted_{level}_{percent}");
        }
        
        private void LevelCompleted(int level, int percent)
        {
            Debug.Log($"LevelCompleted_{level}_{percent}");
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
