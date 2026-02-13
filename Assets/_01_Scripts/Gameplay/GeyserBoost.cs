using System;
using System.Collections;
using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class GeyserBoost : JumpBoostPad
    {
        [Header("Settings")]
        [SerializeField] private float hapticPlayIntervals;
        
        private Coroutine _hapticCoroutine;
        private bool _activated;
        private float _contactSfxVolume;
        
        protected override void OnTriggerEnter(Collider other)
        {
            if (_activated) return;

            _contactSfxVolume = 0f;
            
            _activated = true;
            
            if (_hapticCoroutine == null)
                _hapticCoroutine = StartCoroutine(HapticFeedbackRoutine());

            _contactSfxVolume = 1f;

            SoundManager.Instance.PlayGeyserSfx();
            
            Vector3 worldDirection = transform.TransformDirection(localForceDirection.normalized);
            Projectile.Instance.ApplyOutsideForce(worldDirection * forceStrength);
        }

        private void OnTriggerExit(Collider other)
        {
            if (!_activated) return;
            
            _activated = false;
            
            if (_hapticCoroutine != null) StopCoroutine(_hapticCoroutine);
        }

        private IEnumerator HapticFeedbackRoutine()
        {
            while (true)
            {
                HapticCaller.Instance.PlayLightHaptic();
                yield return new WaitForSeconds(hapticPlayIntervals);
            }
        }
    }
}
