using System.Collections.Generic;
//using Tabtale.TTPlugins;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class Analytics : MonoBehaviour
    {
        public static Analytics Instance { get; private set; }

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
            int mojlevel = PlayerPrefs.GetInt("mojLevel", 1);
            CallLevelStarted(mojlevel);
            Debug.Log("#analytics Game Start mojlevel " + mojlevel);
        }

        public void CallGameEnd()
        {
            int mojlevel = PlayerPrefs.GetInt("mojLevel", 1);

            Debug.Log("#analytics Game End mojlevel " + mojlevel);
            CallLevelCompleted(mojlevel);
            mojlevel++;
            PlayerPrefs.SetInt("mojLevel", mojlevel);
            
        }
    }
}
