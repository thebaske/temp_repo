using System;
using System.Collections.Generic;
using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Gameplay;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class LevelLoaderManager : MonoBehaviour
    {
        [SerializeField] private List<LevelConfig> levelsToLoad;
        [SerializeField] private IntValue currentLevelSo;
        [SerializeField] private IntValue totalCompletedLevelsSo;
        [SerializeField] private IntValue customLevel;
        [SerializeField] private BoolValue loadCustomLevel;

        [Header("Settings")] 
        [SerializeField] private int levelToLoopBackTo;
        
        public LevelPrefab CurrentLevelPrefab { get; private set; }
        public LevelConfig CurrentLevelConfig { get; private set; }
        public int CurrentLevel { get; private set; }
        public int TotalCompletedLevels { get; private set; }
        
        public Action OnLevelLoaded;
        
        public static LevelLoaderManager Instance { get; private set; }
        
        private void Awake()
        {
            Instance = this;

            if (loadCustomLevel.Value)
            {
                currentLevelSo.Value = customLevel.Value;
                loadCustomLevel.Value = false;
            }
            
            currentLevelSo.LoadData();
            totalCompletedLevelsSo.LoadData();
            
            LoadLevel();
        }

        private void LoadLevel()
        {
            CurrentLevelConfig = levelsToLoad[currentLevelSo.Value - 1];
            CurrentLevel = currentLevelSo.Value;
            TotalCompletedLevels = totalCompletedLevelsSo.Value;

            if (CurrentLevelConfig == null)
            {
                Debug.LogError($"Couldn't find level config for level: {currentLevelSo.Value}");
            }
            
            CurrentLevelPrefab = Instantiate(CurrentLevelConfig.levelPrefab);
            OnLevelLoaded?.Invoke();
        }

        public void UnlockNextLevel()
        {
            currentLevelSo.Value++;
            totalCompletedLevelsSo.Value++;
            
            if (currentLevelSo.Value > levelsToLoad.Count)
                currentLevelSo.Value = levelToLoopBackTo;
        }

        public int GetNextLevelValue()
        {
            int nextLevel = currentLevelSo.Value + 1;
            
            if (nextLevel > levelsToLoad.Count)
                nextLevel = levelToLoopBackTo;

            return nextLevel;
        }
        
        public int GetCurrentLevelSoValue() => currentLevelSo.Value;
    }
}
