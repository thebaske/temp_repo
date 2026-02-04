using System;
using System.Collections.Generic;
using System.Linq;
using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class UpgradeModel : MonoBehaviour
    {
        [SerializeField] private UpgradeTypes upgradeTypeToReactTo;
        [SerializeField] private GameObject modelHolder;
        [SerializeField] private int unlockTier;
        
        private List<Rigidbody> _rigidBodiesToActivate;
        private List<Collider> _collidersToActivate = new List<Collider>();
        private UpgradeProgress _upgradeToReactTo;
        private bool _initialized;
        public bool enableOnlyWhenUsed;
        
        public bool IsModelActive => modelHolder.activeInHierarchy;
        public bool IsInitialized => _initialized;
        
        public Action OnModelActivated;

        private void Start()
        {
            _upgradeToReactTo = UpgradesFetcher.Instance.FetchUpgrade(upgradeTypeToReactTo);
            _upgradeToReactTo.OnCameraShowcaseReached += OnCameraShowcaseReached;
            
            _rigidBodiesToActivate = GetComponentsInChildren<Rigidbody>(true).ToList();
            
            foreach (Rigidbody rb in _rigidBodiesToActivate)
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
                    ActivateModel(true);
                }
            }
            else
            {
                ActivateModel(false);
            }
            
            Projectile.Instance.OnCrashed += OnCrashed;
            _initialized = true;
        }

        private void OnDisable()
        {
            _upgradeToReactTo.OnCameraShowcaseReached -= OnCameraShowcaseReached;
            Projectile.Instance.OnCrashed -= OnCrashed;
        }

        private void OnCameraShowcaseReached()
        {
            if (IsModelActive && _upgradeToReactTo.CurrentTier != unlockTier)
            {
                ActivateModel(false);
            }
            else if (!IsModelActive && _upgradeToReactTo.CurrentTier == unlockTier)
            {
                ActivateModel(true);
            }
        }

        public void ActivateModel(bool value)
        {
            modelHolder.SetActive(value);
            
            if (value) OnModelActivated?.Invoke();
        }

        public bool TryGetRigidBodiesToActivate(out Rigidbody[] result)
        {
            if (_rigidBodiesToActivate != null && _rigidBodiesToActivate.Count > 0)
            {
                result = _rigidBodiesToActivate.ToArray();
                return true;
            }

            result = null;
            return false;
        }
        
        public void OnCrashed()
        {
            if (IsModelActive)
            {
                for (var i = 0; i < _rigidBodiesToActivate.Count; i++)
                {
                    _rigidBodiesToActivate[i].transform.parent = null;
                    _rigidBodiesToActivate[i].isKinematic = false;
                    if (_collidersToActivate != null && _collidersToActivate.Count < i)
                    {
                        _collidersToActivate[i].enabled = true;
                    }
                }
            }
        }
    }
}
