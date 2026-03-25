using System;
using System.Collections.Generic;
using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class CharacterTrinketLoader : MonoBehaviour
    {
        [SerializeField] private int levelToLoadOn;
        [SerializeField] private List<TrinketAndParent> trinketsToLoad;
        
        private List<UpgradeModel> _spawnedTrinkets = new List<UpgradeModel>();
        
        private void Start()
        {
            int currentLevel = LevelLoaderManager.Instance.CurrentLevel;

            if (currentLevel == levelToLoadOn)
            {
                foreach (TrinketAndParent trinketAndParent in trinketsToLoad)
                {
                    // Instantiate
                    UpgradeModel spawnedTrinket = Instantiate(trinketAndParent.trinket, trinketAndParent.parent);
                    spawnedTrinket.transform.localPosition = Vector3.zero;
                    spawnedTrinket.transform.localRotation = Quaternion.identity;
                    
                    foreach (UpgradeModel modelToDisable in trinketAndParent.trinketsToDisableOnActivation)
                    {
                        foreach (UpgradeModel spawnedTrinketModel in _spawnedTrinkets)
                        {
                            if (spawnedTrinketModel.unlockTier == modelToDisable.unlockTier)
                            {
                                spawnedTrinket.AddUpgradeModelToDisableOnActivation(spawnedTrinketModel);
                            }
                            else if (spawnedTrinketModel.unlockTier > modelToDisable.unlockTier)
                                break;
                        }
                    }
                    
                    // Add to tracking list
                    _spawnedTrinkets.Add(spawnedTrinket);
                }
            }
        }

        [Serializable]
        private class TrinketAndParent
        {
            public UpgradeModel trinket;
            public Transform parent;
            public List<UpgradeModel> trinketsToDisableOnActivation;
        }
    }
}
