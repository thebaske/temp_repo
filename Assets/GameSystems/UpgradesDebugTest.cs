using System;
using _01_Scripts.Gameplay;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameSystems
{
    public class UpgradesDebugTest : MonoBehaviour
    {
        [SerializeField] [Range(0, 65)] private int board, glider, slingshot;
        [SerializeField] private BoardUpgrade boardUpgrade;
        [SerializeField] private SlingshotUpgrade slingshotUpgrade;
        [SerializeField] private GliderUpgrade gliderUpgrade;
        [SerializeField] private bool useDebug;

        [Button("Set levels")]
        private void SetLevel()
        {
            if (useDebug)
            {
                boardUpgrade.Debug_SetCurrentLevel(board);
                slingshotUpgrade.Debug_SetCurrentLevel(slingshot);
                gliderUpgrade.Debug_SetCurrentLevel(glider);
            }
        }
    }
}
