using System;
using System.Collections.Generic;
using System.Linq;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using GameSystems.SlingShot;
using UnityEngine;
using UnityEngine.Events;

namespace _01_Scripts.Gameplay
{
    public class UpgradeModel : MonoBehaviour
    {
        // ---- Settings ----
        [SerializeField] private UpgradeTypes upgradeTypeToReactTo;
        [SerializeField] private GameObject modelHolder;
        public int unlockTier;
        [SerializeField] private bool useIfTierIsGreaterToo;
        [SerializeField] private UpgradeShowcaseSettings upgradeShowcaseSettings;
        
        // ---- Private ----
        private List<Rigidbody> _rigidBodiesToActivate;
        private List<Collider> _collidersToActivate = new List<Collider>();
        private UpgradeProgress _upgradeToReactTo;
        private List<UpgradeModel> _upgradeModelsToDisableOnActivation = new List<UpgradeModel>();
        private ProjectileController _projectileController;
        
        public bool IsModelActive { get; private set; }
        
        // ---- Events ----
        public Action OnModelActivated;
        public UnityEvent OnUpgradeToThisModelEvent;
        public UnityEvent OnCrashedActivated;
        
        private void Start()
        {
            _upgradeToReactTo = UpgradesFetcher.Instance.FetchUpgrade(upgradeTypeToReactTo);
            _upgradeToReactTo.OnCameraShowcaseReached += OnCameraShowcaseReached;
            _upgradeToReactTo.OnTierChanged += UpgradeToReactToOnOnTierChanged;
            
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

            if (useIfTierIsGreaterToo)
            {
                ActivateModel(_upgradeToReactTo.CurrentTier >= unlockTier);
            }
            else
            {
                ActivateModel(_upgradeToReactTo.CurrentTier == unlockTier);
            }
            
            Projectile.Instance.OnCrashed += OnCrashed;
            InjectorMaster.GetDependency<ProjectileController>(InjectPC);
        }

        private void UpgradeToReactToOnOnTierChanged(UpgradeProgress arg1, int newTier)
        {
            if (newTier == unlockTier)
                _upgradeToReactTo.DoUpgradeShowcase(upgradeShowcaseSettings);
        }

        private void InjectPC(ProjectileController p)
        {
            _projectileController = p;
        }
        
        private void OnDisable()
        {
            _upgradeToReactTo.OnCameraShowcaseReached -= OnCameraShowcaseReached;
            _upgradeToReactTo.OnTierChanged -= UpgradeToReactToOnOnTierChanged;
            Projectile.Instance.OnCrashed -= OnCrashed;
        }

        private void OnCameraShowcaseReached()
        {
            if (IsModelActive && _upgradeToReactTo.CurrentTier != unlockTier && !useIfTierIsGreaterToo)
            {
                ActivateModel(false);
            }
            else if (!IsModelActive && _upgradeToReactTo.CurrentTier == unlockTier)
            {
                ActivateModel(true);
                OnUpgradeToThisModelEvent?.Invoke();
            }
        }

        public void ActivateModel(bool value)
        {
            if (value)
            {
                foreach (var upgradeModel in _upgradeModelsToDisableOnActivation)
                {
                    upgradeModel.ActivateModel(false);
                }
            }
            
            modelHolder.SetActive(value);

            IsModelActive = value;
            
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
                    
                    if (IsModelScaleValid(_rigidBodiesToActivate[i].transform))
                        _rigidBodiesToActivate[i].isKinematic = false;
                }
                
                for (int i = 0; i < _collidersToActivate.Count; i++)
                {
                    if (IsModelScaleValid(_collidersToActivate[i].transform))
                        _collidersToActivate[i].enabled = true;
                }
                
                OnCrashedActivated?.Invoke();
            }
        }

        private bool IsModelScaleValid(Transform trans)
        {
            Vector3 scale = trans.localScale;
            
            if (scale == Vector3.zero) return false;

            if (scale.x < 0 || scale.y < 0 || scale.z < 0) return false;
            
            return Mathf.Abs(scale.x - scale.y) < 0.01f &&
                   Mathf.Abs(scale.x - scale.z) < 0.01f;
        }
        
        public void AddUpgradeModelToDisableOnActivation(UpgradeModel upgradeModel)
        {
            _upgradeModelsToDisableOnActivation.Add(upgradeModel);
        }

        public List<Rigidbody> GetRigidbodiesToActivate() => _rigidBodiesToActivate;
    }
}
