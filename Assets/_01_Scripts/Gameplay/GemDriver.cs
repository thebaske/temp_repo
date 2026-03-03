using System;
using System.Collections.Generic;
using _01_Scripts.Gameplay.Gameplay_Settings;
using _01_Scripts.Managers;
using BasicTools;
using BasicTools.InjectorMaster;
using GameSystems;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class GemDriver : MonoBehaviour
    {
        private Vector2 _minMaxDistance;
        private Vector3 _minScale, _maxScale;
        private float _autoPickupDistance;
        private List<GemWorld> _allGems;
        private Projectile _projectile;
        private PlayFlowManagement _playFlow;
        private PlayState _playState;

        private void OnEnable()
        {
            _allGems = new List<GemWorld>();
            InjectorMaster.CreateDependency(this);
            InjectorMaster.GetDependency<PlayFlowManagement>(InjectPlayFlow);
            InjectorMaster.GetDependency<Projectile>(projectile => _projectile = projectile);
            InjectorMaster.GetDependency<GameplaySettingsProvider>(InjectGemDriverSettings);
        }

        private void InjectGemDriverSettings(GameplaySettingsProvider gameplaySettingsProvider)
        {
            CoinDriverSettings gemDriverSettings = gameplaySettingsProvider.gameplaySettings.gemDriverSettings;
            _minMaxDistance = gemDriverSettings.minMaxDistance;
            _minScale = gemDriverSettings.minScale;
            _maxScale = gemDriverSettings.maxScale;
            _autoPickupDistance = gemDriverSettings.autoPickupDistance;
        }

        private void InjectPlayFlow(PlayFlowManagement obj)
        {
            _playFlow = obj;
            _playFlow.OnPlayStateChanged += SetPlayState;
        }

        public void InjectGem(GemWorld gem)
        {
            if (!gem.gameObject.activeSelf)
            {
                return;
            }

            _allGems.Add(gem);
        }

        private void SetPlayState(PlayState state)
        {
            _playState = state;
        }

        private void CheckGems()
        {
            for (int i = 0; i < _allGems.Count; i++)
            {
                GemWorld gemWorld = _allGems[i];
                
                float distance = Vector3.Distance(_projectile.transform.position, gemWorld.transform.position);

                if (distance < _minMaxDistance.y)
                {
                    gemWorld.RotateDriver(Time.deltaTime);
                    
                    float remapped = BTools.RemapValues(_minMaxDistance.x, _minMaxDistance.y, 0f, 1f,
                        Mathf.Clamp(distance, _minMaxDistance.x, _minMaxDistance.y));
                    
                    gemWorld.transform.localScale = Vector3.Lerp(_minScale, _maxScale, remapped);
                    
                    if (!gemWorld.IsBeingCollected && distance <= _autoPickupDistance)
                    {
                        gemWorld.CollectToPlayer(_projectile.transform);
                    }
                }

                if (_projectile.transform.position.z > gemWorld.transform.position.z)
                {
                    if (!gemWorld.IsBeingCollected)
                        gemWorld.gameObject.SetActive(false);
                }
            }
        }

        private void LateUpdate()
        {
            if (_playState != PlayState.PrePlay)
            {
                CheckGems();
            }
        }
    }
}