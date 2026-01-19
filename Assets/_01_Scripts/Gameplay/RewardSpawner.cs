using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class RewardSpawner : MonoBehaviour
    {
        [Header("References")] 
        [SerializeField] private RewardCoin coinToSpawn;
        [SerializeField] private RewardCoin gemToSpawn;
        
        [Header("Settings")] 
        [SerializeField] private int noOfCoinsToSpawn;
        [SerializeField] private int noOfGemsToSpawn;
        [Space]
        [SerializeField] private float delayBetweenSpawns;
        [SerializeField] private float spawnMoveUpDistance;
        [SerializeField] private float spawnMoveUpDuration;
        [SerializeField] private Ease spawnMoveUpEase;
        [Space] 
        [SerializeField] private float moveToUiDuration;
        [SerializeField] private Ease movetoUiEase;

        private List<RewardCoin> _spawnedCoins = new List<RewardCoin>();
        private List<RewardCoin> _spawnedGems = new List<RewardCoin>();
        
        public static RewardSpawner Instance { get; private set; } 
        
        private void Awake()
        {
            Instance = this;
        }

        public void SpawnDefaultCoinReward(Vector3 spawnPos, Action onComplete = null)
        {
            StartCoroutine(CoinSpawnRoutine(spawnPos, noOfCoinsToSpawn, onComplete));
        }

        private IEnumerator CoinSpawnRoutine(Vector3 spawnPos, int noOfCoins, Action onComplete)
        {
            for (int i = 0; i < noOfCoins; i++)
            {
                RewardCoin rewardCoin = Instantiate(coinToSpawn, spawnPos, Quaternion.identity);
                _spawnedCoins.Add(rewardCoin);
                rewardCoin.MoveUpAndEnableCollider(spawnMoveUpDistance, spawnMoveUpDuration, spawnMoveUpEase);
                yield return new WaitForSeconds(delayBetweenSpawns);
            }
            
            onComplete?.Invoke();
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

        public void SpawnGemReward(Vector3 spawnPos, Action onComplete = null)
        {
            StartCoroutine(GemSpawnRoutine(spawnPos, noOfGemsToSpawn, onComplete));
        }
        
        private IEnumerator GemSpawnRoutine(Vector3 spawnPos, int noOfGems, Action onComplete)
        {
            for (int i = 0; i < noOfGems; i++)
            {
                RewardCoin rewardCoin = Instantiate(gemToSpawn, spawnPos, Quaternion.identity);
                _spawnedGems.Add(rewardCoin);
                rewardCoin.MoveUpAndEnableCollider(spawnMoveUpDistance, spawnMoveUpDuration, spawnMoveUpEase);
                yield return new WaitForSeconds(delayBetweenSpawns);
            }
            
            onComplete?.Invoke();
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
