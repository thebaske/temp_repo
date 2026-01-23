using System;
using System.Collections;
using _01_Scripts.Gameplay;
using _01_Scripts.Managers;
using DG.Tweening;
using UnityEngine;

namespace GameSystems
{
    public class UpgradeReactor : MonoBehaviour
    {
        [SerializeField] private float reactorScale;
        [SerializeField] private Vector3 startScale;
        private void OnEnable()
        {
            StartCoroutine(AwaitUpgradeFetcher());
        }

        IEnumerator AwaitUpgradeFetcher()
        {
            while (UpgradesFetcher.Instance == null)
            {
                yield return null;
            }
            UpgradesFetcher.Instance.OnUpgradeHappenedEvent += ReactToUpgrade;
        }

        private void OnDisable()
        {
            if (UpgradesFetcher.Instance != null)
            {
                UpgradesFetcher.Instance.OnUpgradeHappenedEvent -= ReactToUpgrade;
            }
        }

        public void ReactToUpgrade(UpgradeProgress progress)
        {
            
            transform.DOScale(startScale * reactorScale, 0.12f).OnComplete(() =>
            {
                transform.DOScale(startScale, 0.12f).OnComplete(() =>
                {
                    transform.localScale = startScale;
                });
                
            });
        }
    }
}
