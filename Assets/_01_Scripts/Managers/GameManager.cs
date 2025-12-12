using System;
using _01_Scripts.Gameplay;
using _01_Scripts.Ui;
using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private SlingshotController slingshotController;

        private void Start()
        {
            DistanceTracker.Instance.EnableDistanceTrackerUi(false);
            
            Projectile.Instance.OnCrashStopped += OnCrashStopped;
        }

        private void OnDisable()
        {
            Projectile.Instance.OnCrashStopped -= OnCrashStopped;
        }

        private void OnCrashStopped()
        {
            DOVirtual.DelayedCall(1f, () => { GameEndCanvas.Instance.OpenPanel(); });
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
