using System;
using System.Collections.Generic;
using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class LoaderBasedOnLevel : MonoBehaviour
    {
        [SerializeField] private Transform parentForObject;
        [SerializeField] private List<LevelObject> levelObjects;

        private void Start()
        {
            int currentLevel = LevelLoaderManager.Instance.CurrentLevel;

            foreach (LevelObject levelObject in levelObjects)
            {
                if (levelObject.level == currentLevel)
                {
                    Transform spawnedTrans = Instantiate(levelObject.prefabToSpawn, parentForObject).transform;
                    spawnedTrans.localPosition = Vector3.zero;
                    spawnedTrans.localRotation = Quaternion.identity;
                    break;
                }
            }
        }

        [Serializable]
        public class LevelObject
        {
            public GameObject prefabToSpawn;
            public int level;
        }
    }
}
