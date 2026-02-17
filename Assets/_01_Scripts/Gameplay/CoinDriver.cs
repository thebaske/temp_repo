using System;
using System.Collections.Generic;
using _01_Scripts.Managers;
using BasicTools;
using BasicTools.InjectorMaster;
using GameSystems;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class CoinDriver : MonoBehaviour
    {
        [SerializeField] private Vector2 minMaxDistance;

        [SerializeField] private Vector3 minScale, maxScale;
        [SerializeField] private float autoPickupDistance = 30f;
        [SerializeField] private Projectile player;
        [SerializeField] private List<Coin> allCoins;
        
        private PlayFlowManagement _playFlow;
        private PlayState _playState;

        private void OnEnable()
        {
            if (player == null)
            {
                InjectorMaster.GetDependency<Projectile>(InjectProjectile);
            }

            InjectorMaster.CreateDependency(this);
            InjectorMaster.GetDependency<PlayFlowManagement>(InjectPlayFlow);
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

            allCoins.Add(c);
        }

        private void InjectProjectile(Projectile obj)
        {
            player = obj;
        }

        private void SetPlayState(PlayState state)
        {
            _playState = state;
        }

        private void CheckCoins()
        {
            for (int i = 0; i < allCoins.Count; i++)
            {
                Coin coin = allCoins[i];
                
                float distance = Vector3.Distance(player.transform.position, coin.transform.position);

                // Render coin if close enough
                coin.EnableRenderer(distance < 1500);

                if (distance < minMaxDistance.y)
                {
                    coin.RotateDriver(Time.deltaTime);
                    
                    float remapped = BTools.RemapValues(minMaxDistance.x, minMaxDistance.y, 0f, 1f,
                        Mathf.Clamp(distance, minMaxDistance.x, minMaxDistance.y));
                    
                    coin.transform.localScale = Vector3.Lerp(minScale, maxScale, remapped);
                    
                    if (!coin.IsBeingCollected && distance <= autoPickupDistance)
                    {
                        coin.CollectToPlayer(player.transform, 0.5f);
                    }
                }

                if (player.transform.position.z > coin.transform.position.z)
                {
                    if (!coin.IsBeingCollected)
                        coin.gameObject.SetActive(false);
                }
            }
        }

        private void DeactivateCoins()
        {
            for (int i = 0; i < allCoins.Count; i++)
            {
                allCoins[i].EnableRenderer(false);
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