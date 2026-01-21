using System;
using System.Collections;
using System.Collections.Generic;
using _01_Scripts.Interfaces;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class SaveCaller : MonoBehaviour
    {
        [ShowInInspector, ReadOnly] private List<ISaveData> _dataSavers;
        [ShowInInspector, ReadOnly] private List<ISaveData> _persistantDataSavers;

        private WaitForSeconds _waitForSaveSeconds;
        
        public static SaveCaller Instance { get; private set; }
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            
            _waitForSaveSeconds = new WaitForSeconds(120f);
            
            _dataSavers = new List<ISaveData>();
            _persistantDataSavers = new List<ISaveData>();
            
            DontDestroyOnLoad(gameObject);
        }

        public void ResetAll()
        {
            for (int i = 0; i < _dataSavers.Count; i++)
            {
                _dataSavers[i].ResetData();
            }

            for (int i = 0; i < _persistantDataSavers.Count; i++)
            {
                _persistantDataSavers[i].ResetData();
            }
            PlayerPrefs.DeleteAll();
            ES3.DeleteFile();
        }
        private void Start()
        {
            SceneLoaderManager.Instance.OnSceneToBeLoaded += OnSceneToBeLoaded;
            //StartCoroutine(SaveValueEverySeconds());
        }

        private void OnDisable()
        {
            SceneLoaderManager.Instance.OnSceneToBeLoaded -= OnSceneToBeLoaded;
        }

        private void OnSceneToBeLoaded()
        {
            SaveAllData();
            _dataSavers.Clear();
        }

        private void OnApplicationQuit()
        {
            SaveAllData();
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
                SaveAllData();
        }

        private IEnumerator SaveValueEverySeconds()
        {
            while (true)
            {
                yield return _waitForSaveSeconds;
                SaveAllData();
            }
        }

        public void AddSaver(ISaveData saver)
        {
            if (!_dataSavers.Contains(saver))
                _dataSavers.Add(saver);
        }
        
        public void AddSaverPersistant(ISaveData saver)
        {
            if (!_persistantDataSavers.Contains(saver))
                _persistantDataSavers.Add(saver);
        }

        private void SaveAllData()
        {
            foreach (ISaveData persistantDataSaver in _persistantDataSavers)
            {
                persistantDataSaver.SaveData();
            }
            
            foreach (ISaveData dataSaver in _dataSavers)
            {
                dataSaver.SaveData();
            }
            
            ES3.StoreCachedFile();
        }

        public void SaveAndQuit()
        {
            SaveAllData();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
