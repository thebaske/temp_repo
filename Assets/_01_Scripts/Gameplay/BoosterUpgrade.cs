using System;
using System.Collections;
using _01_Scripts.Ui;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class BoosterUpgrade : UpgradeProgress
    {
        public Action UsingBoosterEvent;
        [Header("Airborne Up Boost Timed")]
        [SerializeField] private float baseUpBoost;
        [SerializeField] private float upBoostPerLevel;
        [SerializeField] private float baseUpBoostTime;
        [SerializeField] private float upBoostTimePerLevel;
        public bool UsingBooster = false;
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
            
            CamController.Instance.UseBoosterUpgradeCam(() =>
            {
                finished = true;
                OnCameraShowcaseReached?.Invoke();
            });
            
            yield return new WaitUntil(() => finished);
            
            UpgradeTextCanvas.Instance.OpenPanel();
            UpgradeTextCanvas.Instance.ShowText(tiers[CurrentTier].unlockTierText);
            yield return new WaitForSeconds(showcaseCamDuration);
            CamController.Instance.UseUpgradeCam();
            yield return new WaitForSeconds(showcaseCamDoneDelay);
            UpgradeTextCanvas.Instance.ClosePanel();
            UpgradesCanvas.Instance.OpenPanel();
        }

        public void Use()
        {
            Vector3 force = new Vector3(0f, baseUpBoost + upBoostPerLevel * GetTotalLevels(), 0f);
            float duration = baseUpBoostTime + upBoostTimePerLevel * GetTotalLevels();
            
            Projectile.Instance.ApplyOutsideTimedForce(force, duration, ForceMode.Acceleration);
            UsingBooster = false;
            UsingBoosterEvent?.Invoke();
            StartCoroutine(UsingBoosterWorker(duration));

        }

        IEnumerator UsingBoosterWorker(float duration)
        {
            while (duration >= 0f)
            {
                duration -= Time.deltaTime;
                UsingBooster = true;
                UsingBoosterEvent?.Invoke();
                yield return null;
            }

            UsingBooster = false;
            UsingBoosterEvent?.Invoke();
        }
    }
}
