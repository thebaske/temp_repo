using System;
using System.Collections;
using _01_Scripts.Ui;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class GliderUpgrade : UpgradeProgress
    {
        [Header("Airborne Forward Boost")]
        [SerializeField][Tooltip("Default forward boost force amount")] private float airborneForwardBoost = 0.3f;
        [SerializeField][Tooltip("Forward boost amount per increment")] private float airborneBoostPerLevel = 0.5f;
        [SerializeField][Tooltip("Forward boost reduction in % per upgrade lvl")][Range(0f, 100f)] private float forwardBoostReductionPercentPerLevel;
        [SerializeField][Tooltip("Threshold value X upgrade lvl (For example 10 x glider lvl 5 = 50). If projectile moves above this speed forward boost reduction % will take effect")] private float forwardBoostReductionPercentThresholdPerLevel;

        [Header("Uplift")]
        [SerializeField][Tooltip("Default up boost force amount")] private float baseLift;
        [SerializeField][Tooltip("Up boost amount per increment")] private float liftPerLevel;
        
        [Header("Airborne Up Boost Timed (When launched)")]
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
            StartCoroutine(CamShowcase());
        }

        private IEnumerator CamShowcase()
        {
            UpgradesCanvas.Instance.ClosePanel();
            
            bool finished = false;
            
            CamController.Instance.UseGliderUpgradeCam(() =>
            {
                finished = true;
                OnCameraShowcaseReached?.Invoke();
            });
            
            yield return new WaitUntil(() => finished);
            
            UpgradeTextCanvas.Instance.OpenPanel();
            UpgradeTextCanvas.Instance.ShowText(GetUnlockTierText());
            yield return new WaitForSeconds(showcaseCamDuration);
            CamController.Instance.UseUpgradeCam();
            yield return new WaitForSeconds(showcaseCamDoneDelay);
            UpgradeTextCanvas.Instance.ClosePanel();
            UpgradesCanvas.Instance.OpenPanel();
        }
        
        private void OnDisable()
        {
            Projectile.Instance.OnLaunched -= OnLaunched;
        }

        protected override void Start()
        {
            base.Start();
            
            Projectile.Instance.OnLaunched += OnLaunched;
        }

        private void OnLaunched()
        {
            StartCoroutine(TimerCoroutine());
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

        public float GetAirborneForwardBoost()
        {
            return airborneForwardBoost + airborneBoostPerLevel * GetTotalLevels();
        }
        
        public float GetForwardBoostReductionThreshold() => forwardBoostReductionPercentThresholdPerLevel * GetTotalLevels();
        
        public float GetForwardBoostReductionPercent() => forwardBoostReductionPercentPerLevel * GetTotalLevels();

        public float GetUplift() => baseLift + liftPerLevel * GetTotalLevels();

        public float GetAirborneTimedBoost()
        {
            if (_timer > 0f) return baseUpBoost + upBoostPerLevel * GetTotalLevels();
            return 0f;
        }
    }
}
