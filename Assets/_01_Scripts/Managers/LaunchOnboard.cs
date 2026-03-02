using System;
using _00_Scriptables.Gameplay.GameplaySettings;
using _01_Scripts.Gameplay;
using _01_Scripts.Interfaces;
using BasicTools.InjectorMaster;
using DG.Tweening;
using GameSystems;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class LaunchOnboard : MonoBehaviour, ISaveData
    {
        [SerializeField] private PlayFlowManagement playFlowManagement;
        [SerializeField] private GameObject backButton;
        
        private bool _isOnboardCompleted;
        private GameplaySettings _gameplaySettings;

        private void Awake()
        {
            LoadData();
        }

        private void Start()
        {
            SaveCaller.Instance.AddSaver(this);
            
            if (_isOnboardCompleted)
                StartRegular();
            else
                StartOnboard();
        }

        private void OnEnable()
        {
            InjectorMaster.GetDependency<GameplaySettingsProvider>(provider => _gameplaySettings = provider.gameplaySettings);
        }

        private void OnDisable()
        {
            Projectile.Instance.OnLaunched -= OnLaunched;   
        }

        private void StartOnboard()
        {
            GameManager.Instance.PrepareForLaunch();
            backButton.SetActive(false);

            float delay = _gameplaySettings.generalDelaysAndIntervals.launchOnboardLoadingScreenHideDelay;

            DOVirtual.DelayedCall(delay, () =>
            {
                LoadingCanvasManager.Instance.ShowLoadingCanvas(false);
            }, false);
            
            Projectile.Instance.OnLaunched += OnLaunched;
        }

        private void OnLaunched()
        {
            _isOnboardCompleted = true;
        }

        private void StartRegular()
        {
            playFlowManagement.SetState(PlayState.PrePlay);
            LoadingCanvasManager.Instance.ShowLoadingCanvas(false);
        }

        public void SaveData()
        {
            ES3.Save($"{transform.name}_isOnboardCompleted", _isOnboardCompleted);
        }

        public void LoadData()
        {
            _isOnboardCompleted = ES3.Load($"{transform.name}_isOnboardCompleted", false);
        }

        public void ResetData()
        {
            _isOnboardCompleted = false;
            ES3.DeleteKey($"{transform.name}_isOnboardCompleted");
        }
    }
}
