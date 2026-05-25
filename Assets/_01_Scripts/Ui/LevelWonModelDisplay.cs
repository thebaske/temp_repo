using System;
using System.Collections.Generic;
using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Ui
{
    public class LevelWonModelDisplay : MonoBehaviour
    {
        [SerializeField] private GameObject renderCam;
        [SerializeField] private List<GameObject> showcaseModelsPerLevel;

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
            
            int modelIndex = LevelLoaderManager.Instance.GetCurrentLevelSoValue() - 1;
            showcaseModelsPerLevel[modelIndex].SetActive(true);
        }
    }
}
