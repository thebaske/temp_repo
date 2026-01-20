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
        public bool IsModelActive => modelHolder.activeInHierarchy;
        //private bool _isModelActive;
        private UpgradeProgress _upgradeToReactTo;
        private bool initialized;
        public bool IsInitialized => initialized;
        public bool enableOnlyWhenUsed = false;
        private void Start()
        {
            _upgradeToReactTo = UpgradesFetcher.Instance.FetchUpgrade(upgradeTypeToReactTo);
            _upgradeToReactTo.OnTierChanged += UpgradeToReactToOnOnTierChanged;
            
            foreach (Rigidbody rb in rigidBodiesToActivate)
            {
                Collider col = rb.GetComponent<Collider>();
                if (col != null)
                {
                    _collidersToActivate.Add(col);
                    col.enabled = false;
                }
                
                rb.isKinematic = true;
            }

            if (_upgradeToReactTo.CurrentTier == unlockTier)
            {
                if (!enableOnlyWhenUsed)
                {
                    //_isModelActive = true;
                    ActivateModel(true);
                }
            }
            else
            {
                //_isModelActive = false;
                ActivateModel(false);
            }
            
            Projectile.Instance.OnCrashed += OnCrashed;
            initialized = true;
        }

        private void OnDisable()
        {
            _upgradeToReactTo.OnTierChanged -= UpgradeToReactToOnOnTierChanged;
            Projectile.Instance.OnCrashed -= OnCrashed;
        }

        private void UpgradeToReactToOnOnTierChanged(UpgradeProgress arg1, int arg2)
        {
            if (IsModelActive && arg2 != unlockTier)
            {
                //_isModelActive = false;
                ActivateModel(false);
            }
            else if (!IsModelActive && arg2 == unlockTier)
            {
                //_isModelActive = true;
                ActivateModel(true);
            }
        }

        public void ActivateModel(bool value)
        {
            modelHolder.SetActive(value);
        }

        public bool TryGetRigidBodiesToActivate(out Rigidbody[] result)
        {
            if (rigidBodiesToActivate != null && rigidBodiesToActivate.Count > 0)
            {
                result = rigidBodiesToActivate.ToArray();
                return true;
            }

            result = default;
            return false;
        }
        public void OnCrashed()
        {
            if (IsModelActive)
            {
                for (var i = 0; i < rigidBodiesToActivate.Count; i++)
                {
                    rigidBodiesToActivate[i].transform.parent = null;
                    rigidBodiesToActivate[i].isKinematic = false;
                    if (_collidersToActivate != null && _collidersToActivate.Count < i)
                    {
                        _collidersToActivate[i].enabled = true;
                    }
                }
            }
        }
    }
}
