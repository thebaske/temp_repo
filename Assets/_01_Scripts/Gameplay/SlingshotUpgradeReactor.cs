using System;
using System.Collections.Generic;
using _00_Scriptables.Gameplay.GameplaySettings;
using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Gameplay.Gameplay_Settings;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using GameSystems.RopeSystem;
using UnityEngine;
using UnityEngine.Events;

namespace _01_Scripts.Gameplay
{
    public class SlingshotUpgradeReactor : MonoBehaviour
    {
        [SerializeField] private RopeRenderSpawner ropeRenderSpawner;
        [SerializeField] private UpgradeTypes upgradeTypeToReactTo;
        
        private UpgradeProgress _upgradeToReactTo;
        private RopeUpgradeTiersSo _ropeUpgradeTiersSoToUse;
        
        private List<RopeRenderer> _currentRopeRenderers = new List<RopeRenderer>();
        private int _currentUpgradeIndex;
        private Material _lastMatToApplyToRopes;
        private RopeUpgradeSettings _ropeUpgradeSettings;

        public UnityEvent OnUpgradeCompletedEvent;

        private void Awake()
        {
            InjectorMaster.GetDependency<GameplaySettingsProvider>(provider => _ropeUpgradeSettings = provider.gameplaySettings.slingshotUpgradeSettings);
        }

        private void Start()
        {
            _upgradeToReactTo = UpgradesFetcher.Instance.FetchUpgrade(upgradeTypeToReactTo);
            _upgradeToReactTo.OnCameraShowcaseReached += OnCameraShowcaseReached;

            _currentRopeRenderers.Add(ropeRenderSpawner.GetDefaultRenderer());
            _lastMatToApplyToRopes = _currentRopeRenderers[0].GetDefaultMat();

            _ropeUpgradeTiersSoToUse = _ropeUpgradeSettings.ropeUpgrades[LevelLoaderManager.Instance.CurrentLevel - 1];
            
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
            _currentUpgradeIndex = Mathf.Min(_upgradeToReactTo.CurrentTier - 1, _ropeUpgradeTiersSoToUse.upgrades.Count - 1);
            
            RopeUpgradeTiersSo.UpgradeTier upgradeTier = _ropeUpgradeTiersSoToUse.upgrades[_currentUpgradeIndex];
            
            if (upgradeTier.upgradeType == RopeUpgradeTiersSo.UpgradeType.AddRope)
            {
                RopeRenderer ropeRenderer = ropeRenderSpawner.AddRopeRenderer();
                _currentRopeRenderers.Add(ropeRenderer);
                
                // Apply material used so far
                ropeRenderer.ChangeMaterialInuse(_lastMatToApplyToRopes);
            }
            else
            {
                _lastMatToApplyToRopes = _ropeUpgradeTiersSoToUse.upgrades[_currentUpgradeIndex].material;
                
                // Apply new material on all ropes
                foreach (RopeRenderer ropeRenderer in _currentRopeRenderers)
                {
                    ropeRenderer.ChangeMaterialInuse(_lastMatToApplyToRopes);
                }
            }
            
            OnUpgradeCompletedEvent?.Invoke();
        }

        private void ApplyUpgradesSoFar()
        {
            int upTo = _upgradeToReactTo.CurrentTier;
            if (upTo > _ropeUpgradeTiersSoToUse.upgrades.Count)
                upTo = _ropeUpgradeTiersSoToUse.upgrades.Count;

            _currentUpgradeIndex = upTo;
            
            for (int i = 0; i < upTo; i++)
            {
                if (_ropeUpgradeTiersSoToUse.upgrades[i].upgradeType == RopeUpgradeTiersSo.UpgradeType.AddRope)
                {
                    RopeRenderer ropeRenderer = ropeRenderSpawner.AddRopeRenderer();
                    _currentRopeRenderers.Add(ropeRenderer);
                }
                else
                {
                    _lastMatToApplyToRopes = _ropeUpgradeTiersSoToUse.upgrades[i].material;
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
