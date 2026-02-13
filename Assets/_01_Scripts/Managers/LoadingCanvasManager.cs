using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _01_Scripts.Managers
{
    public class LoadingCanvasManager : MonoBehaviour
    {
        [SerializeField] private Canvas loadingCanvas;
        
        public static LoadingCanvasManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            ShowLoadingCanvas(true);
        }

        public void OpenLoadingScreen()
        {
            ShowLoadingCanvas(true);
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ShowLoadingCanvas(false);
        }
        
        private void ShowLoadingCanvas(bool state)
        {
            loadingCanvas.enabled = state;
        }
    }
}
