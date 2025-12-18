using System;
using System.Collections.Generic;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class UpgradeModel : MonoBehaviour
    {
        [SerializeField] private UpgradeProgress upgradeToReactTo;
        [SerializeField] private GameObject modelHolder;
        [SerializeField] private List<Rigidbody> rigidBodiesToActivate;
        private List<Collider> _collidersToActivate = new List<Collider>();
        [SerializeField] private int unlockTier;

        private bool _isActive;
        
        private void OnEnable()
        {
            upgradeToReactTo.OnTierChanged += UpgradeToReactToOnOnTierChanged;
        }

        private void OnDisable()
        {
            upgradeToReactTo.OnTierChanged -= UpgradeToReactToOnOnTierChanged;
            Projectile.Instance.OnCrashed -= OnCrashed;
        }

        private void UpgradeToReactToOnOnTierChanged(UpgradeProgress arg1, int arg2)
        {
            if (_isActive && arg2 != unlockTier)
            {
                _isActive = false;
                modelHolder.SetActive(false);
            }
            else if (!_isActive && arg2 == unlockTier)
            {
                _isActive = true;
                modelHolder.SetActive(true);
            }
        }

        private void Start()
        {
            foreach (Rigidbody rb in rigidBodiesToActivate)
            {
                Collider col = rb.GetComponent<Collider>();
                _collidersToActivate.Add(col);
                col.enabled = false;
                
                rb.isKinematic = true;
            }

            if (upgradeToReactTo.CurrentTier == unlockTier)
            {
                _isActive = true;
                modelHolder.SetActive(true);
            }
            else
            {
                _isActive = false;
                modelHolder.SetActive(false);
            }
            
            Projectile.Instance.OnCrashed += OnCrashed;
        }

        private void OnCrashed()
        {
            if (_isActive)
            {
                for (var i = 0; i < rigidBodiesToActivate.Count; i++)
                {
                    rigidBodiesToActivate[i].transform.parent = null;
                    rigidBodiesToActivate[i].isKinematic = false;
                    rigidBodiesToActivate[i].interpolation = RigidbodyInterpolation.Interpolate;
                    _collidersToActivate[i].enabled = true;
                }
            }
        }
    }
}
