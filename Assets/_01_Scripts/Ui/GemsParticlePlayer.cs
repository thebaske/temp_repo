using System;
using AssetKits.ParticleImage;
using UnityEngine;

namespace _01_Scripts.UI
{
    public class GemsParticlePlayer : MonoBehaviour
    {
        [SerializeField] private ParticleImage particleToSpawn;
        
        public static GemsParticlePlayer Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }
        
        public void PlayParticleInUiPos(Vector3 pos, Transform attractor, int burstCount)
        {
            ParticleImage spawnedParticle = Instantiate(particleToSpawn, pos, Quaternion.identity, transform);
            
            spawnedParticle.attractorTarget = attractor;
            spawnedParticle.rectTransform.position = pos;
            spawnedParticle.onLastParticleFinished.AddListener(() => Destroy(spawnedParticle.gameObject));
            
            spawnedParticle.SetBurst(0, 0, burstCount);
            
            spawnedParticle.Play();
        }
    }
}