using System;
using System.Collections.Generic;
using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class CharacterCustomizer : MonoBehaviour
    {
        [SerializeField] private SkinnedMeshRenderer skinnedMeshRenderer;
        [SerializeField] private List<MatLevel> matLevels;

        private void Start()
        {
            int currentLevel = LevelLoaderManager.Instance.CurrentLevel;

            foreach (MatLevel matLevel in matLevels)
            {
                if (matLevel.levelToUseOn == currentLevel)
                {
                    // Replace mat
                    var mats = skinnedMeshRenderer.materials;
                    mats[matLevel.matIndex] = matLevel.matToUse;
                    skinnedMeshRenderer.materials = mats;
                }
            }
        }

        [Serializable]
        public class MatLevel
        {
            public Material matToUse;
            public int levelToUseOn;
            public int matIndex;
        }
    }
}
