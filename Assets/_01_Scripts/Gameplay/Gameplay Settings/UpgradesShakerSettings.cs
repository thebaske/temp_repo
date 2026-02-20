using System;
using DG.Tweening;
using GameSystems;
using UnityEngine;

namespace _01_Scripts.Gameplay.Gameplay_Settings
{
    [Serializable]
    public class UpgradesShakerSettings
    {
        public PlayState validPlayStates;
        public float checkInterval;

        [Header("Shake Settings")]
        public float shakeDuration;
        public float shakeStrength;
        public int shakeVibrato;
        public float shakeRandomness;
        public Ease shakeEase;
    }
}
