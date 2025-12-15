using System;
using _01_Scripts.Gameplay;
using _01_Scripts.Ui;
using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class GameManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SlingshotController slingshotController;

        [Header("Settings")] 
        [SerializeField] private int rewardPerMeter;
        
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
            DOVirtual.DelayedCall(1f, () =>
            {
                int totalReward = (int)DistanceTracker.Instance.CurrentDistance * rewardPerMeter;
                
                Bank.Instance.AddMoney(totalReward);
                GameEndCanvas.Instance.OpenPanel();
                GameEndCanvas.Instance.SetRewardText(totalReward);
            });
        }

        public void PrepareForLaunch()
        {
            CamController.Instance.UseLaunchCam();
            UpgradesCanvas.Instance.ClosePanel();
            CurrencyCanvas.Instance.ClosePanel();
            DistanceTracker.Instance.EnableDistanceTrackerUi(true);
            
            slingshotController.CanLaunch = true;
        }
    }
}
