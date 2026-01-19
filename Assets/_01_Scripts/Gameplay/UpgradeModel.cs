using System;
using System.Collections.Generic;
using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class UpgradeModel : MonoBehaviour
    {
        [SerializeField] private UpgradeTypes upgradeTypeToReactTo;
        [SerializeField] private GameObject modelHolder;
        [SerializeField] private List<Rigidbody> rigidBodiesToActivate;
        private List<Collider> _collidersToActivate = new List<Collider>();
        [SerializeField] private int unlockTier;
        public bool IsActive => _isActive;
        private bool _isActive;
        private UpgradeProgress _upgradeToReactTo;

        private void Start()
        {
            _upgradeToReactTo = UpgradesFetcher.Instance.FetchUpgrade(upgradeTypeToReactTo);
            _upgradeToReactTo.OnTierChanged += UpgradeToReactToOnOnTierChanged;
            
            foreach (Rigidbody rb in rigidBodiesToActivate)
            {
                Collider col = rb.GetComponent<Collider>();
                _collidersToActivate.Add(col);
                col.enabled = false;
                
                rb.isKinematic = true;
            }

            if (_upgradeToReactTo.CurrentTier == unlockTier)
            {
                _isActive = true;
                ActivateModel(true);
            }
            else
            {
                _isActive = false;
                ActivateModel(false);
            }
            
            Projectile.Instance.OnCrashed += OnCrashed;
        }

        private void OnDisable()
        {
            _upgradeToReactTo.OnTierChanged -= UpgradeToReactToOnOnTierChanged;
            Projectile.Instance.OnCrashed -= OnCrashed;
        }

        private void UpgradeToReactToOnOnTierChanged(UpgradeProgress arg1, int arg2)
        {
            if (_isActive && arg2 != unlockTier)
            {
                _isActive = false;
                ActivateModel(false);
            }
            else if (!_isActive && arg2 == unlockTier)
            {
                _isActive = true;
                ActivateModel(true);
            }
        }

        public void ActivateModel(bool value)
        {
            modelHolder.SetActive(value);
        }
        public void OnCrashed()
        {
            if (_isActive)
            {
                for (var i = 0; i < rigidBodiesToActivate.Count; i++)
                {
                    rigidBodiesToActivate[i].transform.parent = null;
                    rigidBodiesToActivate[i].isKinematic = false;
                    _collidersToActivate[i].enabled = true;
                }
            }
        }
    }
}
