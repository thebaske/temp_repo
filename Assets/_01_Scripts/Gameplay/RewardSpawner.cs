using System;
using System.Collections;
using System.Collections.Generic;
using _01_Scripts.GameDataSystemScripts;
using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class RewardSpawner : MonoBehaviour
    {
        [Header("Game end reward spawn")] 
        [SerializeField] private float moveToUiDuration;
        [SerializeField] private Ease movetoUiEase;
        
        private List<RewardCoin> _spawnedCoins = new List<RewardCoin>();
        private List<RewardCoin> _spawnedGems = new List<RewardCoin>();
        
        public static RewardSpawner Instance { get; private set; } 
        
        private void Awake()
        {
            Instance = this;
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
                rewardCoin.transform.DOMove(targetPos, moveToUiDuration).SetEase(movetoUiEase)
                    .SetLink(gameObject)
                    .OnComplete(() => rewardCoin.gameObject.SetActive(false));
            }

            DOVirtual.DelayedCall(moveToUiDuration, () => onComplete?.Invoke()).SetLink(gameObject);
        }

        public void MoveAllSpawnedGems(Vector3 targetPos, Action onComplete = null)
        {
            foreach (RewardCoin rewardCoin in _spawnedGems)
            {
                rewardCoin.EnableCollider(false);
                rewardCoin.transform.DOMove(targetPos, moveToUiDuration).SetEase(movetoUiEase)
                    .SetLink(gameObject)
                    .OnComplete(() => rewardCoin.gameObject.SetActive(false));
            }

            DOVirtual.DelayedCall(moveToUiDuration, () => onComplete?.Invoke()).SetLink(gameObject);
        }
    }
}
