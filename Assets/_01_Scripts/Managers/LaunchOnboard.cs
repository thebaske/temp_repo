using System;
using System.Collections;
using _01_Scripts.Gameplay;
using _01_Scripts.Interfaces;
using GameSystems;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class LaunchOnboard : MonoBehaviour, ISaveData
    {
        [SerializeField] private PlayFlowManagement playFlowManagement;
        [SerializeField] private GameObject backButton;
        
        private bool _isOnboardCompleted;

        private void Awake()
        {
            LoadData();
        }

        private void Start()
        {
            StartCoroutine(AwaitInstance());
        }

        IEnumerator AwaitInstance()
        {
            while (SaveCaller.Instance == null)
            {
                yield return null;
            }
            SaveCaller.Instance.AddSaver(this);
            
            if (_isOnboardCompleted)
                StartRegular();
            else
                StartOnboard();
        }
        private void OnDisable()
        {
            Projectile.Instance.OnLaunched -= OnLaunched;   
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
