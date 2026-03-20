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
        [SerializeField] private float scaleDuration;

        private void Start()
        {
            UpgradesFetcher.Instance.OnUpgradeHappenedEvent += ReactToUpgrade;
        }

        private void OnDisable()
        {
            if (UpgradesFetcher.Instance != null)
            {
                UpgradesFetcher.Instance.OnUpgradeHappenedEvent -= ReactToUpgrade;
            }
        }

        private void ReactToUpgrade(UpgradeProgress progress)
        {
            transform.DOScale(startScale * reactorScale, scaleDuration).OnComplete(() =>
            {
                transform.DOScale(startScale, scaleDuration).OnComplete(() =>
                {
                    transform.localScale = startScale;
                });
            });
        }
    }
}
