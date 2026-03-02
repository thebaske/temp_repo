using System;
using UnityEngine;

namespace _01_Scripts.Gameplay.Gameplay_Settings
{
    [Serializable]
    public class CoinDriverSettings
    {
        public Vector2 minMaxDistance;
        public Vector3 minScale, maxScale;
        public float autoPickupDistance;
    }
}
