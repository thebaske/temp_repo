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
            SceneLoaderManager.Instance.OnSceneToBeLoaded += OnSceneToBeLoaded;
        }

        private void OnSceneToBeLoaded()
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
            
            if (SceneLoaderManager.Instance != null)
                SceneLoaderManager.Instance.OnSceneToBeLoaded -= OnSceneToBeLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ShowLoadingCanvas(false);
        }
        
        public void ShowLoadingCanvas(bool state)
        {
            loadingCanvas.enabled = state;
        }
    }
}
