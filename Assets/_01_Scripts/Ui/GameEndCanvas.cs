using System;
using _01_Scripts.Managers;
using _01_Scripts.UI;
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
        [SerializeField] private GameObject premiumCurrencyRewardHolder;
        [SerializeField] private Image coinImage;
        [SerializeField] private float coinFillUpDuration;
        [SerializeField] private float restartDelay;

        private bool _isCollected;
        
        public static GameEndCanvas Instance { get; private set; }
        
        private void Awake()
        {
            Instance = this;
            premiumCurrencyRewardHolder.SetActive(false);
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
            premiumCurrencyRewardHolder.SetActive(true);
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
            
            CoinsParticlePlayer.Instance.PlayParticleInUiPos(coinImage.transform.position, () =>
            {
                Bank.Instance.AddMoney(GameManager.Instance.TotalReward + AirTimeDisplay.Instance.TotalReward);
                
                DOVirtual.DelayedCall(restartDelay, () =>
                {
                    SceneLoaderManager.Instance.LoadScene(SceneLoaderManager.SceneID.Game);
                }, false).SetLink(gameObject);
            });
        }
    }
}
