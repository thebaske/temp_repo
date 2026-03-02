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
    public class CoinDriver : MonoBehaviour
    {
        private Vector2 _minMaxDistance;
        private Vector3 _minScale, _maxScale;
        private float _autoPickupDistance;
        private List<Coin> _allCoins;
        private Projectile _projectile;
        private PlayFlowManagement _playFlow;
        private PlayState _playState;

        private void OnEnable()
        {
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

        public void InjectCoin(Coin c)
        {
            if (!c.gameObject.activeSelf)
            {
                return;
            }

            _allCoins.Add(c);
        }

        private void SetPlayState(PlayState state)
        {
            _playState = state;
        }

        private void CheckCoins()
        {
            for (int i = 0; i < _allCoins.Count; i++)
            {
                Coin coin = _allCoins[i];
                
                float distance = Vector3.Distance(_projectile.transform.position, coin.transform.position);

                // Render coin if close enough
                coin.EnableRenderer(distance < 1500);

                if (distance < _minMaxDistance.y)
                {
                    coin.RotateDriver(Time.deltaTime);
                    
                    float remapped = BTools.RemapValues(_minMaxDistance.x, _minMaxDistance.y, 0f, 1f,
                        Mathf.Clamp(distance, _minMaxDistance.x, _minMaxDistance.y));
                    
                    coin.transform.localScale = Vector3.Lerp(_minScale, _maxScale, remapped);
                    
                    if (!coin.IsBeingCollected && distance <= _autoPickupDistance)
                    {
                        coin.CollectToPlayer(_projectile.transform);
                    }
                }

                if (_projectile.transform.position.z > coin.transform.position.z)
                {
                    if (!coin.IsBeingCollected)
                        coin.gameObject.SetActive(false);
                }
            }
        }

        private void DeactivateCoins()
        {
            for (int i = 0; i < _allCoins.Count; i++)
            {
                _allCoins[i].EnableRenderer(false);
            }
        }

        private void LateUpdate()
        {
            if (_playState != PlayState.PrePlay)
            {
                CheckCoins();
            }
            else
            {
                DeactivateCoins();
            }
        }
    }
}