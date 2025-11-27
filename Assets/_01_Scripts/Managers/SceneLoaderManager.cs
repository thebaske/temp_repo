using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _01_Scripts.Managers
{
    public class SceneLoaderManager : MonoBehaviour
    {
        public enum SceneID
        {
            Preload,
            Menu,
            Game,
            // Add more scenes here
        }
        
        public Action OnSceneToBeLoaded;
        
        public static SceneLoaderManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void LoadScene(SceneID sceneID, bool async = false, LoadSceneMode mode = LoadSceneMode.Single)
        {
            OnSceneToBeLoaded?.Invoke();
            
            string sceneName = sceneID.ToString();

            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"Scene '{sceneName}' is not in build settings!");
                return;
            }

            if (async)
                SceneManager.LoadSceneAsync(sceneName, mode);
            else
                SceneManager.LoadScene(sceneName, mode);
        }
    }
}