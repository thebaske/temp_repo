using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.Gameplay.Particles
{
    public class ParticlePlayer : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private Transform particlePlayPoint;
        [SerializeField] private VFXConfig particleConfig;
        [SerializeField] private Vector3 customScale = Vector3.one;

        [Button]
        public void PlayParticle()
        {
            ParticleManager.Instance.Play(particleConfig, new VFXPlaySettings
            {
                position =  particlePlayPoint.position, 
                rotation = particlePlayPoint.rotation,
                scale = customScale
            });
        }

        [Button]
        public void TestDo()
        {
            var obj2 = new GameObject($"Model Holder");
            obj2.transform.SetParent(transform);
            
            Transform trans = GetComponentInChildren<ParticleSystem>(true).transform;
            trans.SetParent(transform);
            trans.localScale = Vector3.one;
            Debug.LogWarning(trans.name);
            
            var obj = new GameObject($"Particle Point");
            obj.transform.SetParent(transform);
            obj.transform.localPosition = trans.localPosition;
            obj.transform.localRotation = trans.localRotation;
            obj.transform.localScale = trans.localScale;
            
            particlePlayPoint = obj.transform;
        }
    }
}
