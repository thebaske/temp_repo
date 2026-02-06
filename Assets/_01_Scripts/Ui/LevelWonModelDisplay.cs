using System;
using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Ui
{
    public class LevelWonModelDisplay : MonoBehaviour
    {
        [SerializeField] private GameObject renderCam;
        [SerializeField] private GameObject modelLvl1;
        [SerializeField] private GameObject modelLvl2;
        
        private void Start()
        {
            GameManager.Instance.OnLevelWon += OnLevelWon;
        }

        private void OnDisable()
        {
            GameManager.Instance.OnLevelWon -= OnLevelWon;
        }

        private void OnLevelWon()
        {
            renderCam.SetActive(true);
            
            if (LevelLoaderManager.Instance.GetCurrentLevelSoValue() == 1)
                modelLvl1.SetActive(true);
            else if (LevelLoaderManager.Instance.GetCurrentLevelSoValue() == 2)
                modelLvl2.SetActive(true);
        }
    }
}
