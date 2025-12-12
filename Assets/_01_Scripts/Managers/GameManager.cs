using System;
using _01_Scripts.Gameplay;
using _01_Scripts.Ui;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private SlingshotController slingshotController;

        private void Start()
        {
            DistanceTracker.Instance.EnableDistanceTrackerUi(false);
        }

        public void PrepareForLaunch()
        {
            CamController.Instance.UseLaunchCam();
            UpgradesCanvas.Instance.ClosePanel();
            DistanceTracker.Instance.EnableDistanceTrackerUi(true);
            
            slingshotController.CanLaunch = true;
        }
    }
}
