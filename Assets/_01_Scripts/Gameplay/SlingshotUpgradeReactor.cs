using System;
using System.Collections.Generic;
using _01_Scripts.Managers;
using GameSystems.RopeSystem;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class SlingshotUpgradeReactor : MonoBehaviour
    {
        [SerializeField] private RopeRenderSpawner ropeRenderSpawner;
        [SerializeField] private UpgradeTypes upgradeTypeToReactTo;
        
        [SerializeField] public List<UpgradeTier> upgrades;

        private UpgradeProgress _upgradeToReactTo;
        private List<RopeRenderer> _currentRopeRenderers = new List<RopeRenderer>();
        private int _currentUpgradeIndex;
        private Material _lastMatToApplyToRopes;
        
        public enum UpgradeType
        {
            AddRope,
            ChangeMaterial
        }

        [Serializable]
        public class UpgradeTier
        {
            [EnumToggleButtons]
            public UpgradeType upgradeType;

            [ShowIf(nameof(IsChangeMaterial))]
            [Required]
            public Material material;

            private bool IsChangeMaterial()
            {
                return upgradeType == UpgradeType.ChangeMaterial;
            }
        }

        private void Start()
        {
            _upgradeToReactTo = UpgradesFetcher.Instance.FetchUpgrade(upgradeTypeToReactTo);
            _upgradeToReactTo.OnCameraShowcaseReached += OnCameraShowcaseReached;

            _currentRopeRenderers.Add(ropeRenderSpawner.GetDefaultRenderer());
            _lastMatToApplyToRopes = _currentRopeRenderers[0].GetDefaultMat();
            
            ApplyUpgradesSoFar();
        }

        private void OnDisable()
        {
            _upgradeToReactTo.OnCameraShowcaseReached -= OnCameraShowcaseReached;
        }
        
        private void OnCameraShowcaseReached()
        {
            ProcessNewUpgrade();
        }

        private void ProcessNewUpgrade()
        {
            _currentUpgradeIndex = Mathf.Min(_upgradeToReactTo.CurrentTier - 1, upgrades.Count - 1);
            
            UpgradeTier upgradeTier = upgrades[_currentUpgradeIndex];
            
            if (upgradeTier.upgradeType == UpgradeType.AddRope)
            {
                RopeRenderer ropeRenderer = ropeRenderSpawner.AddRopeRenderer();
                _currentRopeRenderers.Add(ropeRenderer);
                
                // Apply material used so far
                ropeRenderer.ChangeMaterialInuse(_lastMatToApplyToRopes);
            }
            else
            {
                _lastMatToApplyToRopes = upgrades[_currentUpgradeIndex].material;
                
                // Apply new material on all ropes
                foreach (RopeRenderer ropeRenderer in _currentRopeRenderers)
                {
                    ropeRenderer.ChangeMaterialInuse(_lastMatToApplyToRopes);
                }
            }
        }

        private void ApplyUpgradesSoFar()
        {
            int upTo = _upgradeToReactTo.CurrentTier;
            if (upTo > upgrades.Count)
                upTo = upgrades.Count;

            _currentUpgradeIndex = upTo;
            
            for (int i = 0; i < upTo; i++)
            {
                if (upgrades[i].upgradeType == UpgradeType.AddRope)
                {
                    RopeRenderer ropeRenderer = ropeRenderSpawner.AddRopeRenderer();
                    _currentRopeRenderers.Add(ropeRenderer);
                }
                else
                {
                    _lastMatToApplyToRopes = upgrades[i].material;
                }
            }

            if (_currentUpgradeIndex > 0)
            {
                foreach (RopeRenderer ropeRenderer in _currentRopeRenderers)
                {
                    ropeRenderer.ChangeMaterialInuse(_lastMatToApplyToRopes);
                }
            }
        }
    }
}
