using System.Collections;
using _01_Scripts.Ui;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class SlingshotUpgrade : UpgradeProgress
    {
        [SerializeField] private float launchPowerDefault;
        [SerializeField] private float launchPowerIncrement;
        [SerializeField] private float launchPowerMax;
        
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
            
            CamController.Instance.UseSlingshotUpgradeCam(() =>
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
        
        public float GetLaunchPower() => Mathf.Min(launchPowerDefault + launchPowerIncrement * GetTotalLevels(), launchPowerMax);
    }
}
