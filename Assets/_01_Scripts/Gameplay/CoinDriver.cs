using System;
using System.Collections.Generic;
using _01_Scripts.Gameplay.Gameplay_Settings;
using _01_Scripts.Managers;
using BasicTools;
using BasicTools.InjectorMaster;
using GameSystems;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class CoinDriver : MonoBehaviour
    {
        [SerializeField] private GameObject coinVisualPrefab;
        [SerializeField] private int poolSize = 50;
        [SerializeField] private int expandBatchSize = 10;

        [SerializeField, ReadOnly] private int _totalCreated;
        [SerializeField, ReadOnly] private int _currentlyInUse;
        [SerializeField, ReadOnly] private int _peakInUse;
        [SerializeField, ReadOnly] private int _availableInPool;
        
        private Queue<GameObject> _visualPool = new Queue<GameObject>();
        
        private Vector2 _minMaxDistance;
        private Vector3 _minScale, _maxScale;
        private float _autoPickupDistance;
        private List<Coin> _allCoins;
        private Projectile _projectile;
        private Transform _projectileTrans;
        private PlayFlowManagement _playFlow;
        private PlayState _playState;

        private void OnEnable()
        {
            _allCoins = new List<Coin>();
            
            InjectorMaster.CreateDependency(this);
            InjectorMaster.GetDependency<PlayFlowManagement>(InjectPlayFlow);
            InjectorMaster.GetDependency<Projectile>(InjectProjectile);
            InjectorMaster.GetDependency<GameplaySettingsProvider>(InjectCoinDriverSettings);
            
            InitializePool();
        }

        private void InjectProjectile(Projectile projectile)
        {
            _projectile = projectile;
            _projectileTrans = _projectile.transform;
        }

        private void InjectCoinDriverSettings(GameplaySettingsProvider gameplaySettingsProvider)
        {
            CoinDriverSettings coinDriverSettings = gameplaySettingsProvider.gameplaySettings.coinDriverSettings;
            _minMaxDistance = coinDriverSettings.minMaxDistance;
            _minScale = coinDriverSettings.minScale;
            _maxScale = coinDriverSettings.maxScale;
            _autoPickupDistance = coinDriverSettings.autoPickupDistance;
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
        
        private void InitializePool()
        {
            if (_visualPool.Count > 0)
                return;

            ExpandPool(poolSize);
        }
        
        private void ExpandPool(int amount)
        {
            for (int i = 0; i < amount; i++)
            {
                GameObject v = Instantiate(coinVisualPrefab, transform);
                v.SetActive(false);
                _visualPool.Enqueue(v);
            }

            _totalCreated += amount;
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
                
                if (coin.IsDisabled) continue;
                
                float distance = Vector3.Distance(_projectileTrans.position, coin.MyPos);

                // Render coin if close enough
                bool shouldHaveVisual = distance < 1500;
                
                // ASSIGN
                if (shouldHaveVisual)
                {
                    if (!coin.HasVisual)
                    {
                        GameObject visual = GetVisual();
                        
                        visual.transform.SetParent(coin.transform);
                        visual.transform.localPosition = Vector3.zero;
                        visual.transform.localRotation = Quaternion.identity;
                        visual.transform.localScale = Vector3.one;
                        visual.SetActive(true);

                        coin.SetVisual(visual);
                    }
                }
                // REMOVE
                else
                {
                    if (coin.HasVisual)
                    {
                        ReturnVisual(coin.GetVisual());
                        coin.ClearVisual();
                    }
                }

                // ONLY if visible
                if (shouldHaveVisual)
                {
                    if (distance < _minMaxDistance.y)
                    {
                        coin.RotateDriver(Time.deltaTime);

                        float remapped = BTools.RemapValues(
                            _minMaxDistance.x,
                            _minMaxDistance.y,
                            0f,
                            1f,
                            Mathf.Clamp(distance, _minMaxDistance.x, _minMaxDistance.y)
                        );

                        coin.transform.localScale = Vector3.Lerp(_minScale, _maxScale, remapped);

                        if (!coin.IsBeingCollected && distance <= _autoPickupDistance)
                        {
                            coin.CollectToPlayer(_projectileTrans);
                        }
                    }
                    
                    // PASSED PLAYER CLEANUP
                    if (_projectileTrans.position.z > coin.MyPos.z)
                    {
                        if (!coin.IsBeingCollected)
                        {
                            if (coin.HasVisual)
                            {
                                ReturnVisual(coin.GetVisual());
                                coin.ClearVisual();
                            }

                            coin.IsDisabled = true;
                            //coin.gameObject.SetActive(false);
                        }
                    }
                }
            }
        }

        private void DeactivateCoins()
        {
            /*for (int i = 0; i < _allCoins.Count; i++)
            {
                _allCoins[i].EnableRenderer(false);
            }*/
            
            for (int i = 0; i < _allCoins.Count; i++)
            {
                Coin coin = _allCoins[i];

                if (coin.HasVisual)
                {
                    ReturnVisual(coin.GetVisual());
                    coin.ClearVisual();
                }
            }
        }

        private GameObject GetVisual()
        {
            if (_visualPool.Count == 0)
                ExpandPool(expandBatchSize);

            GameObject visual = _visualPool.Dequeue();

            _currentlyInUse++;
            if (_currentlyInUse > _peakInUse)
                _peakInUse = _currentlyInUse;

            return visual;
        }

        private void ReturnVisual(GameObject visual)
        {
            visual.transform.SetParent(transform);
            visual.SetActive(false);

            _visualPool.Enqueue(visual);

            _currentlyInUse--;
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

#if UNITY_EDITOR
            _availableInPool = _visualPool.Count;
#endif
        }
    }
}