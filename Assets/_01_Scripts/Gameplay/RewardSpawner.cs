using System;
using System.Collections;
using System.Collections.Generic;
using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Gameplay.Gameplay_Settings;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class RewardSpawner : MonoBehaviour
    {
        private List<RewardCoin> _spawnedCoins = new List<RewardCoin>();
        private List<RewardCoin> _spawnedGems = new List<RewardCoin>();

        private RewardSettings _rewardSettings;
        
        private void Awake()
        {
            InjectorMaster.CreateDependency(this);
        }

        private void OnEnable()
        {
            InjectorMaster.GetDependency<GameplaySettingsProvider>(InjectGameplaySettings);
        }

        private void InjectGameplaySettings(GameplaySettingsProvider obj)
        {
            _rewardSettings = obj.gameplaySettings.rewardSettings;
        }

        public void SpawnCoinReward(Vector3 spawnPos, RewardSpawnSettingsSo rewardSpawnSettingsSo, Action onComplete = null)
        {
            StartCoroutine(CoinSpawnRoutine(spawnPos, rewardSpawnSettingsSo, _spawnedCoins, onComplete));
        }

        public void SpawnGemReward(Vector3 spawnPos, RewardSpawnSettingsSo rewardSpawnSettingsSo, Action onComplete = null)
        {
            StartCoroutine(CoinSpawnRoutine(spawnPos, rewardSpawnSettingsSo, _spawnedGems, onComplete));
        }

        private IEnumerator CoinSpawnRoutine(Vector3 spawnPos, RewardSpawnSettingsSo rewardSpawnSettingsSo, List<RewardCoin> listToUse, Action onComplete)
        {
            int remainingWaves = rewardSpawnSettingsSo.wavesCount;

            // Start all waves
            for (int i = 0; i < rewardSpawnSettingsSo.wavesCount; i++)
            {
                StartCoroutine(CoinSpawnWave(spawnPos, rewardSpawnSettingsSo, listToUse, () =>
                {
                    remainingWaves--;
                }));

                yield return new WaitForSeconds(rewardSpawnSettingsSo.delayBetweenWaves);
            }

            // Wait until all waves finish
            yield return new WaitUntil(() => remainingWaves <= 0);

            onComplete?.Invoke();
        }

        private IEnumerator CoinSpawnWave(Vector3 spawnPos, RewardSpawnSettingsSo rewardSpawnSettingsSo, List<RewardCoin> listToUse, Action onWaveComplete = null)
        {
            for (int j = 0; j < rewardSpawnSettingsSo.coinsPerWave; j++)
            {
                RewardCoin rewardCoin = Instantiate(rewardSpawnSettingsSo.rewardCoinPrefab, spawnPos, Quaternion.identity);
                listToUse.Add(rewardCoin);

                rewardCoin.MoveUpAndEnableCollider(
                    new Vector3(rewardSpawnSettingsSo.GetRandomXOffset(),
                        rewardSpawnSettingsSo.moveUpDistance,
                        rewardSpawnSettingsSo.GetRandomZOffset()),
                    rewardSpawnSettingsSo.moveUpDuration,
                    rewardSpawnSettingsSo.moveUpEase
                );

                yield return new WaitForSeconds(rewardSpawnSettingsSo.delayBetweenCoins);
            }

            onWaveComplete?.Invoke();
        }

        public void MoveAllSpawnedCoins(Vector3 targetPos, Action onComplete = null)
        {
            foreach (RewardCoin rewardCoin in _spawnedCoins)
            {
                rewardCoin.EnableCollider(false);
                rewardCoin.transform.DOMove(targetPos, _rewardSettings.moveToUiDuration).SetEase(_rewardSettings.movetoUiEase)
                    .SetLink(gameObject)
                    .OnComplete(() => rewardCoin.gameObject.SetActive(false));
            }

            DOVirtual.DelayedCall(_rewardSettings.moveToUiDuration, () => onComplete?.Invoke()).SetLink(gameObject);
        }

        public void MoveAllSpawnedGems(Vector3 targetPos, Action onComplete = null)
        {
            foreach (RewardCoin rewardCoin in _spawnedGems)
            {
                rewardCoin.EnableCollider(false);
                rewardCoin.transform.DOMove(targetPos, _rewardSettings.moveToUiDuration).SetEase(_rewardSettings.movetoUiEase)
                    .SetLink(gameObject)
                    .OnComplete(() => rewardCoin.gameObject.SetActive(false));
            }

            DOVirtual.DelayedCall(_rewardSettings.moveToUiDuration, () => onComplete?.Invoke()).SetLink(gameObject);
        }
    }
}
