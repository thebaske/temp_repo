using System;
using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Gameplay;
using _01_Scripts.Ui;
using BasicTools.InjectorMaster;
using DG.Tweening;
using GameSystems;
using UnityEngine;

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
        
        [Header("Level end settings")]
        [SerializeField] private int levelEndGemReward;
        [SerializeField] private float levelEndSpawnRewardDelay;
        
        private PlayFlowManagement playFlowManagement;
        public int TotalReward { get; private set; }
        public int PremiumReward { get; private set; }
        
        public int CoinAmountCollectedDuringRun { get; private set; }
        public int GemAmountCollectedDuringRun { get; private set; }
        
        private UpgradeProgress _multiplierUpgrade;

        public Action OnLevelWon;
        public Action OnLaunchReady;
        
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
            Analytics.Instance.CallGameStart();
            
            DistanceTracker.Instance.EnableDistanceTrackerUi(true);
            if (playFlowManagement != null)
            {
                playFlowManagement.SetState(PlayState.Play);
            }
        }

        private void OnCrashStopped()
        {
            TotalReward = (int)((DistanceTracker.Instance.CurrentDistance * rewardPerMeter) * _multiplierUpgrade.GetValue());

            rewardSpawner.SpawnCoinReward(Projectile.Instance.GetRagdollRoot().transform.position, crashCoinReward, () =>
            {
                GameEndCanvas.Instance.OpenPanel();
                GameEndCanvas.Instance.SetRewardText(TotalReward);
            });
            
            CurrencyCanvas.Instance.OpenPanel();

            if (GemAmountCollectedDuringRun > 0)
            {
                // In ui set the gems amount to current amount - GemAmountCollectedDuringRun. So that when particles get collected we update it to current amount
                CurrencyCanvas.Instance.gemsValueSetter.SetValueText((Bank.Instance.GetGemsAmount() - GemAmountCollectedDuringRun).ToString());
                
                rewardSpawner.SpawnGemReward(Projectile.Instance.GetRagdollRoot().transform.position, crashGemReward);
                GameEndCanvas.Instance.ShowPremiumCurrencyReward(GemAmountCollectedDuringRun);
            }
            
            Analytics.Instance.CallGameEnd();
            if (playFlowManagement != null)
            {
                playFlowManagement.SetState(PlayState.Finish);
            }
        }

        public void PrepareForLaunch()
        {
            CamController.Instance.UseLaunchCam(() => OnLaunchReady?.Invoke());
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
            DistanceTracker.Instance.ResetData();
            
            PremiumReward = levelEndGemReward;
            
            Vector3 rewardSpawnPos = Projectile.Instance.GetRagdollRoot().transform.position;

            Analytics.Instance.CallGameCompleted();
            
            OnLevelWon?.Invoke();
            
            DOVirtual.DelayedCall(levelEndSpawnRewardDelay, () =>
            {
                CurrencyCanvas.Instance.OpenPanel();
                
                rewardSpawner.SpawnGemReward(rewardSpawnPos, levelWonGemReward, () =>
                {
                    Bank.Instance.ResetMoney();
                    GameFinishLineCanvas.Instance.OpenPanel();
                    GameFinishLineCanvas.Instance.ShowPremiumCurrencyReward(PremiumReward);
                });
            }).SetLink(gameObject);
        }

        public void RestartLevel()
        {
            Analytics.Instance.CallGameEnd();
            SceneLoaderManager.Instance.LoadScene(SceneLoaderManager.SceneID.Game);
        }

        public void CurrencyCollectedOnRun(Bank.Currency currency, int amount)
        {
            switch (currency)
            {
                case Bank.Currency.Money:
                    CoinAmountCollectedDuringRun += amount;
                    break;
                case Bank.Currency.Gems:
                    GemAmountCollectedDuringRun += amount;
                    break;
            }
        }
    }
}
