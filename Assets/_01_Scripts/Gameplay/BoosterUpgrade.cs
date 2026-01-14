using System.Collections;
using _01_Scripts.Ui;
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
            CamController.Instance.UseBoosterUpgradeCam();
            yield return new WaitForSeconds(showcaseTextDelay);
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
        }
    }
}
