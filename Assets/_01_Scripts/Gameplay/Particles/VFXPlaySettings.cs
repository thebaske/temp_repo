using UnityEngine;

namespace _01_Scripts.Gameplay.Particles
{
    public struct VFXPlaySettings
    {
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 scale;

        public static VFXPlaySettings FromTransform(Transform t)
        {
            return new VFXPlaySettings
            {
                position = t.position,
                rotation = t.rotation,
                scale = t.lossyScale
            };
        }
    }
}