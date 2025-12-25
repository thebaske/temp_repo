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
        [SerializeField] private float launchCOntrolsDelay;
        
        public int TotalReward { get; private set; }

        public static GameManager Instance { get; private set; }
        
        private void Awake()
        {
            Instance = this;
        }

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
            TotalReward = (int)DistanceTracker.Instance.CurrentDistance * rewardPerMeter;
            
            DOVirtual.DelayedCall(rewardScreenShowDelay, () =>
            {
                GameEndCanvas.Instance.OpenPanel();
                GameEndCanvas.Instance.SetRewardText(TotalReward);
            }, false).SetLink(gameObject);
            
            CurrencyCanvas.Instance.OpenPanel();
            
            Analytics.Instance.CallGameEnd();
        }

        public void PrepareForLaunch()
        {
            Analytics.Instance.CallGameStart();
            
            CamController.Instance.UseLaunchCam();
            UpgradesCanvas.Instance.ClosePanel();
            CurrencyCanvas.Instance.ClosePanel();
            
            DOVirtual.DelayedCall(launchCOntrolsDelay, () =>
            {
                slingshotController.CanLaunch = true;
            }, false).SetLink(gameObject);
        }
    }
}
