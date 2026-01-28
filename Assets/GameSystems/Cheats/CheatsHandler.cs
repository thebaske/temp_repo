using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Managers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace GameSystems.Cheats
{
    public class CheatsHandler : MonoBehaviour, IPointerDownHandler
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

        public void ResetWorldCoins()
        {
            CoinSave.Instance.ResetData();
            SceneLoaderManager.Instance.LoadScene(sceneToLoad);
        }
        
        public void ResetMoney()
        {
            bank.ResetMoney();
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
            
            SceneLoaderManager.Instance.LoadScene(sceneToLoad);
        }
        
        public void OnPointerDown(PointerEventData eventData)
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

            if (counter == 4)
            {
                cheatPanel.SetActive(true);
            }
            else
            {
                cheatPanel.SetActive(false);
            }
            lastTimeStamp = Time.time;
        }
    }
}
