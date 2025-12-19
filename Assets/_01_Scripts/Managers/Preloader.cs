using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class Preloader : MonoBehaviour
    {
        public bool useLogging;
        public bool useInGameConsole;
        public GameObject inGameConsole;
        
        private void Awake()
        {
            // TTPCore.Setup();
            
            // Default settings we want
            Application.targetFrameRate = 60;
            Debug.unityLogger.logEnabled = useLogging;

            // Put save file in cache for access
            if (ES3.GetFiles().Length == 0)
                ES3.Save("Test", 0);
            
            ES3.CacheFile();
            
            inGameConsole.SetActive(useInGameConsole);
            
            //TinySauce.SubscribeOnInitFinishedEvent(OnInitFinished);
        }

        private IEnumerator Start()
        {
            // Small delay for stuff to load
            yield return new WaitForSeconds(1f);
            
            SoundManager.Instance.backgroundMusicController.RestoreVolume();
            SceneLoaderManager.Instance.LoadScene(SceneLoaderManager.SceneID.Game);
        }

        private void OnInitFinished(bool success, bool consents)
        {
            Debug.Log($"Voodoo SDK Initialization Complete - Success: {success}, Consents: {consents}");
            
            if (success)
            {
                // SDK initialized successfully
                // Add any additional initialization logic here if needed
                SceneLoaderManager.Instance.LoadScene(SceneLoaderManager.SceneID.Game);

            }
            else
            {
                SceneLoaderManager.Instance.LoadScene(SceneLoaderManager.SceneID.Game);

                Debug.LogWarning("TinySauce SDK failed to initialize");
            }
        }

    }
}
