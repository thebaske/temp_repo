using _01_Scripts.Gameplay;
using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.GameDataSystemScripts
{
    [CreateAssetMenu(fileName = "RewardSpawnSettingsSo", menuName = "Gameplay/RewardSpawnSettingsSo")]
    public class RewardSpawnSettingsSo : ScriptableObject
    {
        public RewardCoin rewardCoinPrefab;
        public int coinsPerWave;
        public int wavesCount;
        public float moveUpDistance;
        public float moveUpDuration;
        public Ease moveUpEase;
        public Vector2 xOffsetMinMaxRandom;
        public Vector2 zOffsetMinMaxRandom;
        public float delayBetweenWaves;
        public float delayBetweenCoins;
        
        public float GetRandomXOffset() => Random.Range(xOffsetMinMaxRandom.x, xOffsetMinMaxRandom.y);
        public float GetRandomZOffset() => Random.Range(zOffsetMinMaxRandom.x, zOffsetMinMaxRandom.y);
    }
}
