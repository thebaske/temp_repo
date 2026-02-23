using System;
using _01_Scripts.Gameplay;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using TMPro;
using UnityEngine;

namespace _01_Scripts.Ui
{
    public class GameFinishLineCanvas : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject panelHolder;
        [SerializeField] private TMP_Text premiumCurrencyRewardTxt;
        [SerializeField] private GameObject premiumCurrencyRewardHolder;
        [SerializeField] private RectTransform gemCurrencyIcon;
        [SerializeField] private GameObject newSledHolder;

        private bool _isCollected;
        private RewardSpawner _rewardSpawner;
        
        
        public static GameFinishLineCanvas Instance { get; private set; }
        
        private void Awake()
        {
            Instance = this;
            
            premiumCurrencyRewardHolder.SetActive(false);
            newSledHolder.SetActive(false);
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
        
        public void HidePremiumCurrencyReward()
        {
            premiumCurrencyRewardHolder.SetActive(false);
        }
        
        public void ShowNewSled()
        {
            newSledHolder.SetActive(true);
        }

        public void CollectReward()
        {
            if (_isCollected) return;

            _isCollected = true;

            SoundManager.Instance.PlayGameEndRewardCollectSfx();

            Vector3 screenPosOfUI = gemCurrencyIcon.position;
            screenPosOfUI.z = 10f;

            _rewardSpawner.MoveAllSpawnedGems(Camera.main.ScreenToWorldPoint(screenPosOfUI), () =>
            {
                Bank.Instance.AddGems(GameManager.Instance.PremiumReward);
                
                HidePremiumCurrencyReward();
                ShowNewSled();
            });
        }

        public void CollectNewSledAndRestart()
        {
            LoadingCanvasManager.Instance.ShowLoadingCanvas(true);
            SceneLoaderManager.Instance.LoadScene(SceneLoaderManager.SceneID.Game);
        }
    }
}
