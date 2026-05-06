using System;
using System.Collections;
using _01_Scripts.Managers;
using BasicTools;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class BoosterOnProjectile : MonoBehaviour
    {
        private static readonly int UseBoost = Animator.StringToHash("UseBoost");

        [Header("References")]
        [SerializeField] private Animator boosterAnimator;
        [SerializeField] private UpgradeModel upgradeModel;
        
        private BoosterUpgrade _boosterUpgrade;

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
                boosterAnimator.SetTrigger(UseBoost);
                SoundManager.Instance.PlayBoosterSfx();
            }
            else
            {
                boosterAnimator.enabled = false;
                BoosterUsed();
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
