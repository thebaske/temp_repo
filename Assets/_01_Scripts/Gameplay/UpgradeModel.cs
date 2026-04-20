using System;
using System.Collections.Generic;
using System.Linq;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using GameSystems.SlingShot;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;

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
                Vector3 parentPos = transform.position;
                for (var i = 0; i < _rigidBodiesToActivate.Count; i++)
                {
                    parentPos = _rigidBodiesToActivate[i].transform.parent.position;
                    _rigidBodiesToActivate[i].transform.parent = null;
                    
                    if (_rigidBodiesToActivate[i].transform.localScale != Vector3.zero)
                        _rigidBodiesToActivate[i].isKinematic = false;
                    
                    _rigidBodiesToActivate[i].AddExplosionForce(_projectileController.ModelForce, parentPos + (Vector3.back + Vector3.down), 6);
                    _rigidBodiesToActivate[i].AddTorque(Random.insideUnitSphere * Random.Range(150, 180));
                }
                
                _projectileController.EnableBreakEffect();

                for (int i = 0; i < _collidersToActivate.Count; i++)
                {
                    if (_collidersToActivate[i].transform.localScale != Vector3.zero)
                        _collidersToActivate[i].enabled = true;
                }
            }
        }
        
        public void AddUpgradeModelToDisableOnActivation(UpgradeModel upgradeModel)
        {
            _upgradeModelsToDisableOnActivation.Add(upgradeModel);
        }
    }
}
