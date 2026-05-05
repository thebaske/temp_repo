using System;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    [Serializable]
    public class UpgradeShowcaseSettings
    {
        public Vector3 camRot;
        public Transform trackTarget;
        public Vector3 trackedObjectOffset;
        public float camDistance;
    }
}
