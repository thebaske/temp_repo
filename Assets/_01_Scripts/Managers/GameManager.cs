using System;
using _01_Scripts.GameDataSystemScripts;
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
        [SerializeField] private RewardSpawner rewardSpawner;
        [SerializeField] private RewardSpawnSettingsSo crashCoinReward;
        [SerializeField] private RewardSpawnSettingsSo crashGemReward;
        [SerializeField] private RewardSpawnSettingsSo levelWonGemReward;

        [Header("Settings")] 
        [SerializeField] private int rewardPerMeter;
        [SerializeField] private float launchControlsDelay;
        [SerializeField] private float premiumCurrencyRewardChance;
        [SerializeField] private int premiumCurrencyRewardAmountMin;
        [SerializeField] private int premiumCurrencyRewardAmountMax;
        
        [Header("Level end settings")]
        [SerializeField] private int levelEndGemReward;
        [SerializeField] private float levelEndSpawnRewardDelay;
        
        private PlayFlowManagement playFlowManagement;
        public int TotalReward { get; private set; }
        public int PremiumReward { get; private set; }

        private UpgradeProgress _multiplierUpgrade;

        public Action OnLevelWon;
        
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
            
            bool givePremiumReward = Random.Range(0f, 100f) < premiumCurrencyRewardChance;
            PremiumReward = givePremiumReward ? Random.Range(premiumCurrencyRewardAmountMin, premiumCurrencyRewardAmountMax) : 0;
            
            if (givePremiumReward)
                rewardSpawner.SpawnGemReward(Projectile.Instance.GetRagdollRoot().transform.position, crashGemReward);

            rewardSpawner.SpawnCoinReward(Projectile.Instance.GetRagdollRoot().transform.position, crashCoinReward, () =>
            {
                GameEndCanvas.Instance.OpenPanel();
                GameEndCanvas.Instance.SetRewardText(TotalReward);
                
                if (givePremiumReward)
                {
                    GameEndCanvas.Instance.ShowPremiumCurrencyReward(PremiumReward);
                }
            });
            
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

        public void CallLevelFinished()
        {
            if (playFlowManagement != null)
            {
                playFlowManagement.SetState(PlayState.Finish);
            }
            
            Projectile.Instance.SetToPassiveMode();
            
            Bank.Instance.ResetMoney();
            LevelLoaderManager.Instance.UnlockNextLevel();
            CoinSave.Instance.ResetData();
            
            PremiumReward = levelEndGemReward;
            
            Vector3 rewardSpawnPos = Projectile.Instance.GetRagdollRoot().transform.position;

            OnLevelWon?.Invoke();
            
            DOVirtual.DelayedCall(levelEndSpawnRewardDelay, () =>
            {
                CurrencyCanvas.Instance.OpenPanel();
                
                rewardSpawner.SpawnGemReward(rewardSpawnPos, levelWonGemReward, () =>
                {
                    GameFinishLineCanvas.Instance.OpenPanel();
                    GameFinishLineCanvas.Instance.ShowPremiumCurrencyReward(PremiumReward);
                });
            }).SetLink(gameObject);
        }
    }
}
