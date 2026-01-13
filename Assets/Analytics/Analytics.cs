using System;
using System.Collections.Generic;

using UnityEngine;
namespace Analytics
{
    public class Analytics : MonoBehaviour
    {
        
        public Dictionary<string, object> parameters;

                
        private void OnEnable()
        {
            Subscribe();
            
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        public void Subscribe()
        {
           
        }

        public void LevelStart()
        {
            //prosledi level..  0 1 2 3 4 5 6 7 8 9 10 .....  bez obzira sto rotiramo 3 nivoa
            if (!PlayerPrefs.HasKey("TotalLevel"))
            {
                PlayerPrefs.SetInt("TotalLevel", 1);
            }
            int level = PlayerPrefs.GetInt("TotalLevel", 1);
            parameters= new Dictionary<string, object>();
            parameters.Add("missionName", $"Level_{level}");
            DDBDbug.Log($"_Analytics: LEVEL START {level}");
            // First level must be 1, not 0
            //TTPGameProgression.FirebaseEvents.MissionStarted(level, parameters);
        }
        public void Victory()
        {
            DDBDbug.LogMedium("_Analytics:  VICTORY");
              // CLIK MissionCompleted
              //TTPGameProgression.FirebaseEvents.MissionComplete(parameters);
              int level = PlayerPrefs.GetInt("TotalLevel", 1);
              level += 1;
              PlayerPrefs.SetInt("TotalLevel", level);

        }
        private void Fail()
        {
            Debug.LogError("Analytics - FAIL");
            
            //TTPGameProgression.FirebaseEvents.MissionFailed(parameters);
        }
        public void Unsubscribe()
        {
           
        }
    }
}
