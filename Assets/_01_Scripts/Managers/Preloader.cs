using System;
using System.Collections;
using _01_Scripts.GameDataSystemScripts;
using DG.Tweening;
//using Tabtale.TTPlugins;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class Preloader : MonoBehaviour
    {
        public bool useLogging;
        public bool useInGameConsole;
        public bool useCheat;
        public BoolValue useCheatValue;
        public GameObject inGameConsole;
        public GameObject graphy;
        
        private void Awake()
        {
            
            
            // Default settings we want
            Application.targetFrameRate = 60;
            Debug.unityLogger.logEnabled = useLogging;

            // Put save file in cache for access
            if (ES3.GetFiles().Length == 0)
                ES3.Save("Test", 0);
            
            ES3.CacheFile();

            if (useInGameConsole)
            {
                inGameConsole.SetActive(true);
                graphy.SetActive(true);
            }
            else
            {
                Destroy(inGameConsole.gameObject);
                Destroy(graphy.gameObject);
            }
            
            useCheatValue.Value = useCheat;
        }

        private void Start()
        {
            StartCoroutine(StarCall());
        }

        private void OnInitFinished(bool success, bool consents)
        {
            Debug.Log($"Voodoo SDK Initialization Complete - Success: {success}, Consents: {consents}");
            
            if (success)
            {
                // SDK initialized successfully
                // Add any additional initialization logic here if needed
                StartCoroutine(StarCall());
            }
            else
            {
                StartCoroutine(StarCall());

                Debug.LogWarning("TinySauce SDK failed to initialize");
            }
        }

        private IEnumerator StarCall()
        {
            // Small delay for stuff to load
            yield return new WaitForSeconds(1f);
            
            SoundManager.Instance.backgroundMusicController.RestoreVolume();
            SceneLoaderManager.Instance.LoadScene(SceneLoaderManager.SceneID.Game);
        }
    }
}
