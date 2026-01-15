using System;
using _01_Scripts.Gameplay;
using _01_Scripts.Ui;
using BasicTools.InjectorMaster;
using DG.Tweening;
using GameSystems;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _01_Scripts.Managers
{
    public class GameManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SlingshotController slingshotController;

        [Header("Settings")] 
        [SerializeField] private int rewardPerMeter;
        [SerializeField] private float rewardScreenShowDelay;
        [SerializeField] private float launchControlsDelay;
        [SerializeField] private float premiumCurrencyRewardChance;
        [SerializeField] private int premiumCurrencyRewardAmountMin;
        [SerializeField] private int premiumCurrencyRewardAmountMax;
        
        private PlayFlowManagement playFlowManagement;
        public int TotalReward { get; private set; }

        private UpgradeProgress _multiplierUpgrade;
        
        public static GameManager Instance { get; private set; }
        
        private void Awake()
        {
            Instance = this;
            InjectorMaster.GetDependency<PlayFlowManagement>(InjectPfm);
        }
        
        private void InjectPfm(PlayFlowManagement obj)
        {
            playFlowManagement = obj;
        }

        private void Start()
        {
            Analytics.Instance.CallGameStart();
            
            DistanceTracker.Instance.EnableDistanceTrackerUi(false);
            _multiplierUpgrade = UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Income);
            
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
            if (playFlowManagement != null)
            {
                playFlowManagement.SetState(PlayState.Play);
            }
        }

        private void OnCrashStopped()
        {
            TotalReward = (int)((DistanceTracker.Instance.CurrentDistance * rewardPerMeter) * _multiplierUpgrade.GetValue());

            int premiumReward = Random.Range(premiumCurrencyRewardAmountMin, premiumCurrencyRewardAmountMax);
            
            DOVirtual.DelayedCall(rewardScreenShowDelay, () =>
            {
                GameEndCanvas.Instance.OpenPanel();
                GameEndCanvas.Instance.SetRewardText(TotalReward);
                
                if (Random.Range(0f, 100f) < premiumCurrencyRewardChance)
                {
                    GameEndCanvas.Instance.ShowPremiumCurrencyReward(premiumReward);
                    Bank.Instance.AddPremiumGems(premiumReward);
                }
                
            }, false).SetLink(gameObject);
            
            CurrencyCanvas.Instance.OpenPanel();
            
            Analytics.Instance.CallGameEnd();
            if (playFlowManagement != null)
            {
                playFlowManagement.SetState(PlayState.Finish);
            }
        }

        public void PrepareForLaunch()
        {
            CamController.Instance.UseLaunchCam();
            UpgradesCanvas.Instance.ClosePanel();
            CurrencyCanvas.Instance.ClosePanel();
            if (playFlowManagement != null)
            {
                playFlowManagement.SetState(PlayState.Launch);
            }
            DOVirtual.DelayedCall(launchControlsDelay, () =>
            {
                slingshotController.CanLaunch = true;
            }, false).SetLink(gameObject);
        }
    }
}
