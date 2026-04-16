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
            
            float forceForward = 1;
            float forceUpward = 1f;
            
            float duration = 2;
            if (pControler != null)
            {
                forceForward = pControler.GetGeyserForce().x;
                forceUpward = pControler.GetGeyserForce().y;
                duration = pControler.GetGeyserDuration();
            }
            
            Vector3 worldDirection = transform.TransformDirection(localForceDirection.normalized);
            Vector3 forwardForce = worldDirection.normalized * forceForward;
            Vector3 upwardFOrce = Vector3.up * forceUpward;
            Projectile.Instance.LastBoostSource = BoostSourceType.Geyser;
            Projectile.Instance.ApplyOutsideTimedForce((forwardForce + upwardFOrce), duration, ForceMode.Acceleration, true);
            Vector2 gain = pControler.GetGeyserBoostGain();
            Projectile.Instance.ApplyBoostGain(gain.x, gain.y);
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
