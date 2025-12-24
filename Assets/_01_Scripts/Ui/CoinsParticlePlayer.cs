using System;
using AssetKits.ParticleImage;
using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.UI
{
    public class CoinsParticlePlayer : MonoBehaviour
    {
        [SerializeField] private ParticleImage particle;
        [SerializeField] private float particleFinishCallDuration;
        
        private Transform _defaultAttractor;
        
        public static CoinsParticlePlayer Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            _defaultAttractor = particle.attractorTarget;
        }

        public void PlayParticleInDefaultPos(Action onComplete = null)
        {
            if (particle.isPlaying)
                particle.Stop();
            
            particle.rectTransform.localPosition = Vector3.zero;
            particle.Play();
            
            DOVirtual.DelayedCall(particleFinishCallDuration, () =>
            {
                onComplete?.Invoke();
            }, false).SetLink(gameObject);
        }
        
        public void PlayParticleInUiPos(Vector3 pos, Action onComplete, Transform attractor = null)
        {
            particle.attractorTarget = attractor != null ? attractor : _defaultAttractor;
            
            if (particle.isPlaying)
                particle.Stop();

            DOVirtual.DelayedCall(particleFinishCallDuration, () =>
            {
                onComplete?.Invoke();
            }, false).SetLink(gameObject);
            
            particle.rectTransform.position = pos;
            
            particle.Play();
        }
    }
}