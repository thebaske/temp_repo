using System;
using _01_Scripts.Gameplay;
using GameSystems;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class LaunchOnboard : MonoBehaviour
    {
        [SerializeField] private PlayFlowManagement playFlowManagement;
        [SerializeField] private GameObject backButton;
        
        private string _launchOnboardComplete;

        private void Start()
        {
            int onboardComplete = PlayerPrefs.GetInt(_launchOnboardComplete, 0);
            
            if (onboardComplete == 1)
                StartRegular();
            else
                StartOnboard();
        }

        private void StartOnboard()
        {
            GameManager.Instance.PrepareForLaunch();
            backButton.SetActive(false);
            LoadingCanvasManager.Instance.ShowLoadingCanvas(false);
            
            Projectile.Instance.OnLaunched += OnLaunched;
        }

        private void OnLaunched()
        {
            Projectile.Instance.OnLaunched -= OnLaunched;
            
            PlayerPrefs.SetInt(_launchOnboardComplete, 1);
            PlayerPrefs.Save();
        }

        private void StartRegular()
        {
            playFlowManagement.SetState(PlayState.PrePlay);
            LoadingCanvasManager.Instance.ShowLoadingCanvas(false);
        }
    }
}
