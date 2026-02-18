using System;
using System.Collections.Generic;
using BasicTools;
using BasicTools.InjectorMaster;
using GameSystems;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class GemDriver : MonoBehaviour
    {
        [SerializeField] private Vector2 minMaxDistance;

        [SerializeField] private Vector3 minScale, maxScale;
        [SerializeField] private float autoPickupDistance = 30f;
        [SerializeField] private List<GemWorld> allGems;

        private Projectile _projectile;
        private PlayFlowManagement _playFlow;
        private PlayState _playState;

        private void OnEnable()
        {
            InjectorMaster.CreateDependency(this);
            InjectorMaster.GetDependency<PlayFlowManagement>(InjectPlayFlow);
        }

        private void Start()
        {
            _projectile = Projectile.Instance;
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

            allGems.Add(gem);
        }

        private void SetPlayState(PlayState state)
        {
            _playState = state;
        }

        private void CheckGems()
        {
            for (int i = 0; i < allGems.Count; i++)
            {
                GemWorld gemWorld = allGems[i];
                
                float distance = Vector3.Distance(_projectile.transform.position, gemWorld.transform.position);

                if (distance < minMaxDistance.y)
                {
                    gemWorld.RotateDriver(Time.deltaTime);
                    
                    float remapped = BTools.RemapValues(minMaxDistance.x, minMaxDistance.y, 0f, 1f,
                        Mathf.Clamp(distance, minMaxDistance.x, minMaxDistance.y));
                    
                    gemWorld.transform.localScale = Vector3.Lerp(minScale, maxScale, remapped);
                    
                    if (!gemWorld.IsBeingCollected && distance <= autoPickupDistance)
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