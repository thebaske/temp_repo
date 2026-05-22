using System;
using System.Collections;
using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class BoosterOnProjectile : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Animator boosterAnimator;
        [SerializeField] private UpgradeModel upgradeModel;
        
        private BoosterUpgrade _boosterUpgrade;
        private HapticCaller.RapidHapticHandle _boosterUseRapidHapticHandle;

        private void Start()
        {
            _boosterUpgrade = (BoosterUpgrade)UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Booster);
            _boosterUpgrade.UsingBoosterEvent += UsingBoosterEvent;
        }

        private void OnEnable()
        {
            upgradeModel.OnModelActivated += OnModelActivated;
        }

        private void OnDisable()
        {
            upgradeModel.OnModelActivated -= OnModelActivated;
            _boosterUpgrade.UsingBoosterEvent -= UsingBoosterEvent;
        }

        private void OnModelActivated()
        {
            Projectile.Instance.projectileAnimationSwitcher.SetBoosterAnimator(boosterAnimator);
        }

        private void UsingBoosterEvent(bool state)
        {
            if (upgradeModel.IsModelActive)
                UseBooster(state);
        }
        
        private void UseBooster(bool state)
        {
            if (state)
            {
                SoundManager.Instance.PlayBoosterSfx();
                _boosterUseRapidHapticHandle = HapticCaller.Instance.PlayRapidHaptic(HapticCaller.HapticType.Light, 0.1f);
            }
            else
            {
                boosterAnimator.enabled = false;
                BoosterUsed();
                
                HapticCaller.Instance.StopRapidHaptic(_boosterUseRapidHapticHandle);
                _boosterUseRapidHapticHandle = null;
            }
        }

        private void BoosterUsed()
        {
            upgradeModel.OnCrashed();
            
            Projectile projectile = Projectile.Instance;
            
            if (upgradeModel.TryGetRigidBodiesToActivate(out Rigidbody[] bodies))
            {
                for (int i = 0; i < bodies.Length; i++)
                {
                    bodies[i].velocity = (projectile.transform.right + projectile.ProjectileVelocity + Vector3.up);
                }
            }
        }
    }
}
