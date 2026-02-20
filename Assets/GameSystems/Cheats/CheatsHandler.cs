using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Gameplay;
using _01_Scripts.Managers;
using DG.Tweening;
using IngameDebugConsole;
using UnityEngine;

namespace GameSystems.Cheats
{
    public class CheatsHandler : MonoBehaviour
    {
        [SerializeField] private SceneLoaderManager.SceneID sceneToLoad;
        [SerializeField]private float lastTimeStamp = 0f;
        [SerializeField] private int counter;
        [SerializeField] private IntValue currentLevelSo;

        [SerializeField] private GameObject cheatPanel;
        [SerializeField] private Bank bank;
        [SerializeField] private int moneyAmountToGive;
        
        public void AddMoney()
        {
            bank.AddMoney(moneyAmountToGive);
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
