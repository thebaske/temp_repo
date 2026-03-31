using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.Gameplay.Particles
{
    public class ParticlePlayer : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private Transform particlePlayPoint;
        [SerializeField] private VFXConfig particleConfig;
        public bool useCustomShapeScale;
        [SerializeField, ShowIf("useCustomShapeScale")] private Vector3 customShapeScale;

        [Button]
        public void PlayParticle()
        {
            var settings = new VFXPlaySettings();
            settings.position = particlePlayPoint.position;
            settings.rotation = particlePlayPoint.rotation;
            settings.shapeScale = particleConfig.particlePrefab.shape.scale;
            
            if (useCustomShapeScale)
                settings.shapeScale = customShapeScale;
            
            ParticleManager.Instance.Play(particleConfig, settings);
        }
    }
}
