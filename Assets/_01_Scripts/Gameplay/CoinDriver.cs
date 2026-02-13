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
        [SerializeField] private List<CoinData> allCoins = new List<CoinData>();
        [SerializeField] private int amountOfCoins = 0;
        private PlayFlowManagement playFlow;

        private struct CoinData
        {
            public Coin coin;
            public MeshRenderer mRenderer;
            public Vector3 position;

            public CoinData(Coin c)
            {
                coin = c;
                mRenderer = coin.GetMeshRenderer();
                /*if (!c.transform.TryGetComponent(out mRenderer))
                {
                    mRenderer = null;
                }*/

                position = c.transform.position;
            }
        }

        private void OnEnable()
        {
            if (allCoins == null)
            {
                allCoins = new List<CoinData>();
            }

            if (player == null)
            {
                InjectorMaster.GetDependency<Projectile>(InjectProjectile);
            }

            InjectorMaster.CreateDependency(this);
            InjectorMaster.GetDependency<PlayFlowManagement>(InjectPlayFlow);
        }

        private void InjectPlayFlow(PlayFlowManagement obj)
        {
            playFlow = obj;
            playFlow.OnPlayStateChanged += SetPlayState;
        }

        public void InjectCoin(Coin c)
        {
            if (!c.gameObject.activeSelf)
            {
                return;
            }

            CoinData cn = new CoinData(c);
            allCoins.Add(cn);
            amountOfCoins = allCoins.Count;
        }

        private void InjectProjectile(Projectile obj)
        {
            player = obj;
        }

        void SetPlayState(PlayState state)
        {
            playState = state;
        }

        private void CheckCoins()
        {
            for (int i = 0; i < allCoins.Count; i++)
            {
                float distance = Vector3.Distance(player.transform.position, allCoins[i].position);
                if (distance < 1500)
                {
                    allCoins[i].mRenderer.enabled = true;
                    if (allCoins[i].coin.transform.childCount > 0)
                    {
                        allCoins[i].coin.transform.GetChild(0).gameObject.SetActive(true);
                    }
                }
                else
                {
                    allCoins[i].mRenderer.enabled = false;
                    if (allCoins[i].coin.transform.childCount > 0)
                    {
                        allCoins[i].coin.transform.GetChild(0).gameObject.SetActive(false);
                    }
                }

                if (distance < minMaxDistance.y)
                {
                    allCoins[i].coin.RotateDriver(Time.deltaTime);
                    float remapped = BTools.RemapValues(minMaxDistance.x, minMaxDistance.y, 0f, 1f,
                        Mathf.Clamp(distance, minMaxDistance.x, minMaxDistance.y));
                    allCoins[i].coin.transform.localScale = Vector3.Lerp(minScale, maxScale, remapped);
                    if (distance <= autoPickupDistance)
                    {
                        allCoins[i].coin.transform.position =
                            Vector3.Lerp(allCoins[i].coin.transform.position, player.transform.position,
                                12 * Time.deltaTime);
                    }
                }

                if (player.transform.position.z > allCoins[i].position.z)
                {
                    allCoins[i].coin.gameObject.SetActive(false);
                    //gameObject.SetActive(false);
                }
            }
        }

        private void DeactivateCoins()
        {
            for (int i = 0; i < allCoins.Count; i++)
            {
                allCoins[i].mRenderer.enabled = false;
                if (allCoins[i].coin.transform.childCount > 0)
                {
                    allCoins[i].coin.transform.GetChild(0).gameObject.SetActive(false);
                }
            }
        }

        private PlayState playState;

        private void LateUpdate()
        {
            if (player != null && playState != PlayState.PrePlay)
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