using _01_Scripts.Gameplay;
using _01_Scripts.Managers;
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
        
        public static GameFinishLineCanvas Instance { get; private set; }
        
        private void Awake()
        {
            Instance = this;
            
            premiumCurrencyRewardHolder.SetActive(false);
            newSledHolder.SetActive(false);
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

            RewardSpawner.Instance.MoveAllSpawnedGems(Camera.main.ScreenToWorldPoint(screenPosOfUI), () =>
            {
                Bank.Instance.AddPremiumGems(GameManager.Instance.PremiumReward);
                
                HidePremiumCurrencyReward();
                ShowNewSled();
            });
        }

        public void CollectNewSledAndRestart()
        {
            LoadingCanvasManager.Instance.OpenLoadingScreen();
            SceneLoaderManager.Instance.LoadScene(SceneLoaderManager.SceneID.Game);
        }
    }
}
