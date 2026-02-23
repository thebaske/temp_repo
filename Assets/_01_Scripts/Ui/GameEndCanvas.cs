using System;
using _01_Scripts.Gameplay;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _01_Scripts.Ui
{
    public class GameEndCanvas : MonoBehaviour
    {
        [SerializeField] private GameObject panelHolder;
        [SerializeField] private TMP_Text rewardTxt;
        [SerializeField] private TMP_Text airtimeRewardTxt;
        [SerializeField] private TMP_Text premiumCurrencyRewardTxt;
        [SerializeField] private RectTransform coinCurrencyIcon;
        [SerializeField] private RectTransform gemCurrencyIcon;
        [SerializeField] private Image coinImage;
        [SerializeField] private float coinFillUpDuration;

        private RewardSpawner _rewardSpawner;
        
        private bool _isCollected;
        
        public static GameEndCanvas Instance { get; private set; }
        
        private void Awake()
        {
            Instance = this;
        }

        private void OnEnable()
        {
            InjectorMaster.GetDependency<RewardSpawner>(InjectRewardSpawner);
        }
        private void InjectRewardSpawner(RewardSpawner spawner)
        {
            _rewardSpawner = spawner;
        }
        public void OpenPanel()
        {
            panelHolder.SetActive(true);
            
            SetAirTimeRewardText(AirTimeDisplay.Instance.TotalReward);
        }
        
        public void ClosePanel()
        {
            panelHolder.SetActive(false);
        }
        
        public void ShowPremiumCurrencyReward(int rewardAmount)
        {
            premiumCurrencyRewardTxt.text = rewardAmount.ToString();
        }

        public void SetRewardText(int rewardAmount)
        {
            int currentValue = 0;
            
            DOTween.To(
                () => currentValue,
                x =>
                {
                    currentValue = x;
                    rewardTxt.text = currentValue.ToString();
                },
                rewardAmount,
                coinFillUpDuration
            );
        }

        private void SetAirTimeRewardText(int rewardAmount)
        {
            int currentValue = 0;
            
            DOTween.To(
                () => currentValue,
                x =>
                {
                    currentValue = x;
                    airtimeRewardTxt.text = currentValue.ToString();
                },
                rewardAmount,
                coinFillUpDuration
            );
        }

        public void CollectCoinsAndRestartScene()
        {
            if (_isCollected) return;

            _isCollected = true;

            SoundManager.Instance.PlayGameEndRewardCollectSfx();

            Vector3 screenPosOfUI = coinCurrencyIcon.position;
            screenPosOfUI.z = 10f;

            int noOfFinished = 0;
            
            _rewardSpawner.MoveAllSpawnedCoins(Camera.main.ScreenToWorldPoint(screenPosOfUI), () =>
            {
                Bank.Instance.AddMoney(GameManager.Instance.TotalReward + AirTimeDisplay.Instance.TotalReward);
                noOfFinished++;
                
                if (noOfFinished == 2)
                    SceneLoaderManager.Instance.LoadScene(SceneLoaderManager.SceneID.Game);
            });

            screenPosOfUI = gemCurrencyIcon.position;
            screenPosOfUI.z = 10f;

            _rewardSpawner.MoveAllSpawnedGems(Camera.main.ScreenToWorldPoint(screenPosOfUI), () =>
            {
                // Gems are already collected in the bank as soon as they are picked up,
                // here we will just update the value to current state
                CurrencyCanvas.Instance.gemsValueSetter.RefreshValue();
                noOfFinished++;
                
                if (noOfFinished == 2)
                    SceneLoaderManager.Instance.LoadScene(SceneLoaderManager.SceneID.Game);
            });

            /*CoinsParticlePlayer.Instance.PlayParticleInUiPos(coinImage.transform.position, () =>
            {
                Bank.Instance.AddMoney(GameManager.Instance.TotalReward + AirTimeDisplay.Instance.TotalReward);

                DOVirtual.DelayedCall(restartDelay, () =>
                {
                    SceneLoaderManager.Instance.LoadScene(SceneLoaderManager.SceneID.Game);
                }, false).SetLink(gameObject);
            });*/
        }
    }
}
