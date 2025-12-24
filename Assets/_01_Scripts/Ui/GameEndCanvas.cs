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
        [SerializeField] private Image coinImage;
        [SerializeField] private float coinFillUpDuration;
        [SerializeField] private float restartDelay;
        
        public static GameEndCanvas Instance { get; private set; }
        
        private void Awake()
        {
            Instance = this;
        }

        public void OpenPanel()
        {
            panelHolder.SetActive(true);
        }
        
        public void ClosePanel()
        {
            panelHolder.SetActive(false);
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

        public void CollectCoinsAndRestartScene()
        {
            CoinsParticlePlayer.Instance.PlayParticleInUiPos(coinImage.transform.position, () =>
            {
                Bank.Instance.AddMoney(GameManager.Instance.TotalReward);
                
                DOVirtual.DelayedCall(restartDelay, () =>
                {
                    SceneLoaderManager.Instance.LoadScene(SceneLoaderManager.SceneID.Game);
                }, false).SetLink(gameObject);
            });
        }
    }
}
