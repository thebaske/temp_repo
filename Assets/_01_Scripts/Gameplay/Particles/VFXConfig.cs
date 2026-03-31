using UnityEngine;

namespace _01_Scripts.Gameplay.Particles
{
    [CreateAssetMenu(menuName = "VFX/VFX Config")]
    public class VFXConfig : ScriptableObject
    {
        [Header("Identification")]
        public ParticleSystem particlePrefab;
        public int poolSize;
    }
}