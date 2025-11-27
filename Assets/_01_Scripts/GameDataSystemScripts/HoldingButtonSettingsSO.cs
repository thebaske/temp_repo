using System;
using UnityEngine;

namespace _01_Scripts.GameDataSystemScripts
{
    [Serializable]
    [CreateAssetMenu(fileName = "HoldingButtonSettingsSO", menuName = "Gameplay/HoldingButtonSettingsSO")]
    public class HoldingButtonSettingsSO : ScriptableObject
    {
        public float initialDelay = 0.5f; // Initial delay before starting rapid upgrade
        public float repeatRate = 0.1f;   // Rate at which upgrades happen
        public float minRepeatRate = 0.01f; // Minimum rate to cap the speed increase
        public float speedIncreaseRate = 0.95f; // Factor by which the repeat rate decreases
    }
}
