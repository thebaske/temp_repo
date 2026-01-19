using System;
using System.Collections;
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
        [SerializeField] private float delayBetweenSpawns;

        [SerializeField] private float spawnMoveUpDistance;
        [SerializeField] private float spawnMoveUpDuration;
        [SerializeField] private Ease spawnMoveUpEase;

        public void SpawnDefaultCoinReward(Vector3 spawnPos)
        {
            StartCoroutine(CoinSpawnRoutine(spawnPos, noOfCoinsToSpawn));
        }

        private IEnumerator CoinSpawnRoutine(Vector3 spawnPos, int noOfCoins)
        {
            for (int i = 0; i < noOfCoins; i++)
            {
                RewardCoin rewardCoin = Instantiate(coinToSpawn, spawnPos, Quaternion.identity);
                rewardCoin.MoveUpAndEnableCollider(spawnMoveUpDistance, spawnMoveUpDuration, spawnMoveUpEase);
                yield return new WaitForSeconds(delayBetweenSpawns);
            }
        }

        public void SpawnGemReward(Vector3 spawnPos)
        {
            StartCoroutine(GemSpawnRoutine(spawnPos, noOfGemsToSpawn));
        }
        
        private IEnumerator GemSpawnRoutine(Vector3 spawnPos, int noOfGems)
        {
            for (int i = 0; i < noOfGems; i++)
            {
                RewardCoin rewardCoin = Instantiate(gemToSpawn, spawnPos, Quaternion.identity);
                rewardCoin.MoveUpAndEnableCollider(spawnMoveUpDistance, spawnMoveUpDuration, spawnMoveUpEase);
                yield return new WaitForSeconds(delayBetweenSpawns);
            }
        }
    }
}
