using System;
using System.Collections;
using System.Collections.Generic;
using _00_Scriptables.Gameplay.GameplaySettings;
using _01_Scripts.Gameplay.Gameplay_Settings;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using DG.Tweening;
using GameSystems;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class UpgradesShaker : MonoBehaviour
    {
        [Header("Upgrades")]
        [SerializeField] private List<UpgradeUi> upgrades;

        private Coroutine _loopRoutine;
        private Tween _currentTween;
        private int _lastShakenIndex = -1;
        private bool _stopRequested;
        private PlayFlowManagement _playFlow;
        private UpgradesShakerSettings _upgradesShakerSettings;
        
        private void OnEnable()
        {
            InjectorMaster.GetDependency<PlayFlowManagement>(InjectPlayFlow);
            InjectorMaster.GetDependency<GameplaySettingsProvider>(InjectGameplaySettingsProvider);
            // try
            // {
            //     InjectorMaster.GetDependency<GameplaySettingsProvider>(provider => _upgradesShakerSettings = provider.gameplaySettings.upgradesShakerSettings);
            // }
            // catch (Exception e)
            // {
            //     
            //     
            //     
            // }
        }

        private void InjectGameplaySettingsProvider(GameplaySettingsProvider obj)
        {
            _upgradesShakerSettings = obj.gameplaySettings.upgradesShakerSettings;
        }

        private void InjectPlayFlow(PlayFlowManagement obj)
        {
            _playFlow = obj;
            _playFlow.OnPlayStateChanged += HandlePlayStateChanged;
            HandlePlayStateChanged(_playFlow.CurrentPlayState);
        }
        
        private void HandlePlayStateChanged(PlayState ps)
        {
            if ((_upgradesShakerSettings.validPlayStates & ps) == ps)
                StartShaking();
            else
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
                yield return new WaitForSeconds(_upgradesShakerSettings.checkInterval);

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
                _upgradesShakerSettings.shakeDuration,
                _upgradesShakerSettings.shakeStrength,
                _upgradesShakerSettings.shakeVibrato,
                _upgradesShakerSettings.shakeRandomness,
                false,
                true
            ).SetEase(_upgradesShakerSettings.shakeEase);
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
