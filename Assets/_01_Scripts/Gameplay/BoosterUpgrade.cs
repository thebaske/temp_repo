using System.Collections;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class BoosterUpgrade : UpgradeProgress
    {
        [Header("Airborne Up Boost Timed")]
        [SerializeField] private float baseUpBoost;
        [SerializeField] private float upBoostPerLevel;
        [SerializeField] private float baseUpBoostTime;
        [SerializeField] private float upBoostTimePerLevel;

        private float _timer;
        
        protected override void OnLevelChangedInternal()
        {
        }

        protected override void OnTierChangedInternal()
        {
        }
        
        private IEnumerator TimerCoroutine()
        {
            _timer = baseUpBoostTime + upBoostTimePerLevel * GetTotalLevels();

            while (_timer > 0f)
            {
                _timer -= Time.deltaTime;
                yield return null;
            }

            _timer = 0f;
        }
        
        public float GetAirborneTimedBoost()
        {
            if (_timer > 0f) return baseUpBoost + upBoostPerLevel * GetTotalLevels();
            return 0f;
        }

        public void Use()
        {
            StartCoroutine(TimerCoroutine());
        }
    }
}
