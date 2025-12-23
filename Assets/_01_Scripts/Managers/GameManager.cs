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
        [SerializeField] private float rewardScreenShowDelay;
        
        private void Start()
        {
            DistanceTracker.Instance.EnableDistanceTrackerUi(false);
            
            Projectile.Instance.OnLaunched += OnLaunched;
            Projectile.Instance.OnCrashStopped += OnCrashStopped;
        }

        private void OnDisable()
        {
            Projectile.Instance.OnLaunched -= OnLaunched;
            Projectile.Instance.OnCrashStopped -= OnCrashStopped;
        }

        private void OnLaunched()
        {
            DistanceTracker.Instance.EnableDistanceTrackerUi(true);
        }

        private void OnCrashStopped()
        {
            int totalReward = (int)DistanceTracker.Instance.CurrentDistance * rewardPerMeter;
            Bank.Instance.AddMoney(totalReward);
            
            DOVirtual.DelayedCall(rewardScreenShowDelay, () =>
            {
                GameEndCanvas.Instance.OpenPanel();
                GameEndCanvas.Instance.SetRewardText(totalReward);
            }, false);
        }

        public void PrepareForLaunch()
        {
            CamController.Instance.UseLaunchCam();
            UpgradesCanvas.Instance.ClosePanel();
            CurrencyCanvas.Instance.ClosePanel();
            
            slingshotController.CanLaunch = true;
        }
    }
}
