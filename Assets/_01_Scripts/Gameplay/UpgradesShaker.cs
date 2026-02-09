using System;
using System.Collections;
using System.Collections.Generic;
using _01_Scripts.Managers;
using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class UpgradesShaker : MonoBehaviour
    {
        [Header("Upgrades")]
        [SerializeField] private List<UpgradeUi> upgrades;

        [Header("Timing")]
        [SerializeField] private float checkInterval;

        [Header("Shake Settings")]
        [SerializeField] private float shakeDuration;
        [SerializeField] private float shakeStrength;
        [SerializeField] private int shakeVibrato;
        [SerializeField] private float shakeRandomness;

        private Coroutine _loopRoutine;
        private Tween _currentTween;
        private int _lastShakenIndex = -1;
        private bool _stopRequested;
        
        private void Start()
        {
            Projectile.Instance.OnLaunched += OnLaunched;
            
            StartShaking();
        }

        private void OnDisable()
        {
            Projectile.Instance.OnLaunched -= OnLaunched;
        }

        private void OnLaunched()
        {
            StopShaking();
        }

        private void StartShaking()
        {
            _stopRequested = false;

            if (_loopRoutine != null)
                StopCoroutine(_loopRoutine);

            _loopRoutine = StartCoroutine(ShakeLoop());
        }

        private void StopShaking()
        {
            _stopRequested = true;

            if (_loopRoutine != null)
            {
                StopCoroutine(_loopRoutine);
                _loopRoutine = null;
            }

            // Finish current shake
            if (_currentTween != null && _currentTween.IsActive())
            {
                _currentTween.Complete();
                _currentTween = null;
            }
        }
        
        private IEnumerator ShakeLoop()
        {
            while (!_stopRequested)
            {
                yield return new WaitForSeconds(checkInterval);

                var affordable = GetAffordableUpgradeIndices();
                if (affordable.Count == 0)
                    continue;

                int index = PickRandomIndex(affordable);
                _lastShakenIndex = index;

                Shake(upgrades[index].GetRectTransform());
            }
        }

        private void Shake(RectTransform rect)
        {
            if (_currentTween != null && _currentTween.IsActive())
                _currentTween.Complete();

            _currentTween = rect.DOShakeAnchorPos(
                shakeDuration,
                shakeStrength,
                shakeVibrato,
                shakeRandomness,
                false,
                true
            );
        }
        
        private List<int> GetAffordableUpgradeIndices()
        {
            ulong money = Bank.Instance.GetMoneyAmount();

            List<int> result = new List<int>();
            for (int i = 0; i < upgrades.Count; i++)
            {
                // Maxed
                if (!upgrades[i].GetUpgradeReference().HasNextTier && upgrades[i].GetUpgradeReference().IsMaxLevelOfTier)
                    continue;
                
                if (money >= upgrades[i].GetUpgradeReference().CurrentPrice)
                    result.Add(i);
            }
            return result;
        }

        private int PickRandomIndex(List<int> indices)
        {
            if (indices.Count == 1)
                return indices[0];

            int index;
            do
            {
                index = indices[UnityEngine.Random.Range(0, indices.Count)];
            }
            while (index == _lastShakenIndex);

            return index;
        }
    }
}
