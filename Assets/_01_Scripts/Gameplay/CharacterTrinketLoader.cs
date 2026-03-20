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
        
        private void Start()
        {
            int currentLevel = LevelLoaderManager.Instance.CurrentLevel;

            if (currentLevel == levelToLoadOn)
            {
                foreach (TrinketAndParent trinket in trinketsToLoad)
                {
                    Transform spawnedTrans = Instantiate(trinket.trinket, trinket.parent).transform;
                    spawnedTrans.localPosition = Vector3.zero;
                    spawnedTrans.localRotation = Quaternion.identity;
                }
            }
        }

        [Serializable]
        private class TrinketAndParent
        {
            public GameObject trinket;
            public Transform parent;
        }
    }
}
