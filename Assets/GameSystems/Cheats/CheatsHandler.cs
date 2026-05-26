using System;
using _00_Scriptables.Gameplay.GameplaySettings;
using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Gameplay;
using _01_Scripts.Managers;
using BasicTools;
using IngameDebugConsole;
using UnityEngine;

namespace GameSystems.Cheats
{
    public class CheatsHandler : MonoBehaviour
    {
        [SerializeField] private BoolValue useCheatValue;
        [SerializeField] private SceneLoaderManager.SceneID sceneToLoad;
        [SerializeField]private float lastTimeStamp = 0f;
        [SerializeField] private int counter;
        [SerializeField] private IntValue currentLevelSo;
        [SerializeField] private GameObject cheatPanel;
        [SerializeField] private Bank bank;
        [SerializeField] private GameplaySettings settings;
        [SerializeField] private GameObject loadLevelSelection;

        private ulong _moneyAmountToGiveDefault = 50000;
        
        private UpgradeProgress _slingshotUpgrade;
        private UpgradeProgress _gliderUpgrade;
        private UpgradeProgress _boardUpgrade;
        private UpgradeProgress _multiplierUpgrade;
        
        private void Start()
        {
            if (!useCheatValue.Value)
                gameObject.SetActive(false);
            else
            {
                _slingshotUpgrade = UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Slingshot);
                _gliderUpgrade = UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Glider);
                _boardUpgrade = UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Board);
                _multiplierUpgrade = UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Income);
            }
        }

        public void AddMoney()
        {
            ulong moneyToGive = _moneyAmountToGiveDefault;

            if (_slingshotUpgrade.CurrentPrice > moneyToGive)
                moneyToGive = _slingshotUpgrade.CurrentPrice;
            
            if (_gliderUpgrade.CurrentPrice > moneyToGive)
                moneyToGive = _gliderUpgrade.CurrentPrice;
            
            if (_boardUpgrade.CurrentPrice > moneyToGive)
                moneyToGive = _boardUpgrade.CurrentPrice;
            
            if (_multiplierUpgrade.CurrentPrice > moneyToGive)
                moneyToGive = _multiplierUpgrade.CurrentPrice;
            
            bank.AddMoney(moneyToGive);
        }

        public void HandleSlingShotUpgrade(float value)
        {
            float level = BTools.RemapValues(0f, 1f, 0f, 65, value);
            settings.projectileSettings.d_SlingShot = level;
        }
        
        public void HandleGliderUpgrade(float value)
        {
            float level = BTools.RemapValues(0f, 1f, 0f, 65, value);
            settings.projectileSettings.d_Glider = level;
        }
        
        public void HandleBoardUpgrade(float value)
        {
            float level = BTools.RemapValues(0f, 1f, 0f, 65, value);
            settings.projectileSettings.d_board = level;
        }

        public void UseDebug(bool value)
        {
            settings.projectileSettings.EnableDebug = value;
        }
        
        public void AddGems()
        {
            bank.AddGems(20);
        }

        public void ResetWorldCoins()
        {
            CoinSave.Instance.ResetData();
            SceneLoaderManager.Instance.LoadScene(sceneToLoad);
        }
        
        public void ResetMoney()
        {
            bank.ResetData();
        }

        public void ResetStats()
        {
            SaveCaller.Instance.ResetAll();
            SceneLoaderManager.Instance.LoadScene(sceneToLoad);
        }

        public void ToggleLoadLevelSelection()
        {
            loadLevelSelection.SetActive(!loadLevelSelection.activeSelf);
        }

        public void LoadLevel(int level)
        {
            currentLevelSo.Value = level;
            currentLevelSo.SaveData();
         
            CoinSave.Instance.ResetData();
            SceneLoaderManager.Instance.LoadScene(sceneToLoad);
        }

        public void CompleteLevel()
        {
            GameManager.Instance.CallLevelFinished();
        }

        public void ToggleConsole()
        {
            if (DebugLogManager.Instance.IsLogWindowVisible)
                DebugLogManager.Instance.HideLogWindow();
            else
                DebugLogManager.Instance.ShowLogWindow();
        }
        
        public void Click()
        {
            if (Time.time - lastTimeStamp < 2f)
            {
                counter++;
                
            }
            else
            {
                counter = 0;
                cheatPanel.SetActive(false);
                
            }

            if (counter == 4 && !cheatPanel.activeSelf)
            {
                cheatPanel.SetActive(true);
            }
            else if (cheatPanel.activeSelf)
            {
                cheatPanel.SetActive(false);
                counter = 0;
            }
            
            lastTimeStamp = Time.time;
        }
    }
}
