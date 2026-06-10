using System;
using System.Collections;
using _01_Scripts.Gameplay;
using _01_Scripts.Gameplay.Gameplay_Settings;
using _01_Scripts.Ui;
using BasicTools.InjectorMaster;
using DataSystem;
using DG.Tweening;
using GameSystems;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private GameEvent onGameOpenedEvent;
        [SerializeField] private GameEvent onLevelCompletedEvent;
        [SerializeField] private GameEvent onUseSlingshotEvent;
        
        public int TotalReward { get; private set; }
        public int TotalAirTimeReward { get; private set; }
        public int PremiumReward { get; private set; }

        public int Attempts
        {
            get
            {
                return PlayerPrefs.GetInt("Attempts", 0);
            }
            set
            {
                PlayerPrefs.SetInt("Attempts", value);
            }
        }

        public int CoinAmountCollectedDuringRun { get; private set; }
        public int GemAmountCollectedDuringRun { get; private set; }
        
        private PlayFlowManagement _playFlowManagement;
        private UpgradeProgress _multiplierUpgrade;
        private RewardSettings _rewardSettings;
        private RewardSpawner _rewardSpawner;
        private HapticCaller.RapidHapticHandle _coinDropRapidHapticHandle;

        private bool _onCrashStopped;
        
        public Action OnLevelWon;
        public Action OnLaunchReady;
        
        public static GameManager Instance { get; private set; }
        
        private void Awake()
        {
            Instance = this;
            InjectorMaster.CreateDependency(this);
        }

        private void OnEnable()
        {
            InjectorMaster.GetDependency<PlayFlowManagement>(management => _playFlowManagement = management);
            InjectorMaster.GetDependency<GameplaySettingsProvider>(provider => _rewardSettings = provider.gameplaySettings.rewardSettings);
            InjectorMaster.GetDependency<RewardSpawner>(spawner => _rewardSpawner = spawner);
        }

        private void Start()
        {
            DistanceTracker.Instance.EnableDistanceTrackerUi(false);
            _multiplierUpgrade = UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Income);
            
            Projectile.Instance.OnLaunched += OnLaunched;
            Projectile.Instance.OnCrashStopped += OnCrashStopped;

            DOVirtual.DelayedCall(1f, () =>
            {
                onGameOpenedEvent.RaiseInt(1);
            }, false);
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
            
            if (_playFlowManagement != null)
            {
                _playFlowManagement.SetState(PlayState.Play);
            }
            
            onUseSlingshotEvent.RaiseInt(1);
        }

        private void OnCrashStopped()
        {
            if (_onCrashStopped) return;

            _onCrashStopped = true;
            
            TotalReward = (int)((DistanceTracker.Instance.CurrentDistance * _rewardSettings.rewardPerMeter) * _multiplierUpgrade.GetValue());
            TotalAirTimeReward = (int)((AirTimeDisplay.Instance.TotalReward * DistanceTracker.Instance.CurrentDistance) * _rewardSettings.coinAirTimeDistanceMultiplier);
            
            _coinDropRapidHapticHandle = HapticCaller.Instance.PlayRapidHaptic(HapticCaller.HapticType.Light, 0.1f);
            _rewardSpawner.SpawnCoinReward(Projectile.Instance.GetRagdollRoot().transform.position, _rewardSettings.crashCoinRewardSettings, () =>
            {
                GameEndCanvas.Instance.OpenPanel();
                GameEndCanvas.Instance.SetRewardText(TotalReward);
                GameEndCanvas.Instance.SetAirTimeRewardText(TotalAirTimeReward);
                
                HapticCaller.Instance.StopRapidHaptic(_coinDropRapidHapticHandle);
                _coinDropRapidHapticHandle = null;
            });
            
            CurrencyCanvas.Instance.OpenPanel();

            if (GemAmountCollectedDuringRun > 0)
            {
                // In ui set the gems amount to current amount - GemAmountCollectedDuringRun. So that when particles get collected we update it to current amount
                CurrencyCanvas.Instance.gemsValueSetter.SetValueText((Bank.Instance.GetGemsAmount() - GemAmountCollectedDuringRun).ToString());
                
                _rewardSpawner.SpawnGemReward(Projectile.Instance.GetRagdollRoot().transform.position, _rewardSettings.crashGemRewardSettings);
                GameEndCanvas.Instance.ShowPremiumCurrencyReward(GemAmountCollectedDuringRun);
            }
            
            Analytics.Instance.CallGameEnd();
            if (_playFlowManagement != null)
            {
                _playFlowManagement.SetState(PlayState.Finish);
            }
        }

        public void PrepareForLaunch()
        {
            CamController.Instance.UseLaunchCam(() => OnLaunchReady?.Invoke());
            UpgradesCanvas.Instance.ClosePanel();
            CurrencyCanvas.Instance.ClosePanel();
            
            if (_playFlowManagement != null)
            {
                _playFlowManagement.SetState(PlayState.Launch);
            }
        }

        private bool _levelFinishedCalled;

        public void CallLevelFinished()
        {
            if (_levelFinishedCalled) return;

            _levelFinishedCalled = true;
            
            if (_playFlowManagement != null)
            {
                _playFlowManagement.SetState(PlayState.Finish);
            }
            
            Projectile.Instance.SetToPassiveMode();
            
            Bank.Instance.ResetMoney();
            LevelLoaderManager.Instance.UnlockNextLevel();
            CoinSave.Instance.ResetData();
            DistanceTracker.Instance.ResetData();
            
            PremiumReward = _rewardSettings.levelEndGemReward;
            
            Vector3 rewardSpawnPos = Projectile.Instance.GetRagdollRoot().transform.position;

            Analytics.Instance.CallGameCompleted();
            
            OnLevelWon?.Invoke();
            onLevelCompletedEvent.RaiseInt(1);
            
            DOVirtual.DelayedCall(_rewardSettings.levelEndSpawnRewardDelay, () =>
            {
                CurrencyCanvas.Instance.OpenPanel();
                
                _rewardSpawner.SpawnGemReward(rewardSpawnPos, _rewardSettings.levelWonGemRewardSettings, () =>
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
