using System.Collections;
using _01_Scripts.Ui;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class BoardUpgrade : UpgradeProgress
    {
        [Header("Drag")]
        [SerializeField] private float baseSurfaceDrag;
        [SerializeField] private float dragReductionPerLevel;
        [SerializeField] private float minSurfaceDrag;
        [Tooltip("Air drag when fully airborne (usually small or zero).")]
        [SerializeField] private float airDrag;
        
        [Header("Timed Forward Boost")]
        [SerializeField] private float baseForwardBoost;
        [SerializeField] private float forwardBoostPerLevel;
        [SerializeField] private float baseForwardBoostTime;
        [SerializeField] private float forwardBoostTimePerLevel;
        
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
            
            CamController.Instance.UseBoardUpgradeCam(() =>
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

        protected override void Start()
        {
            base.Start();
            
            _timer = baseForwardBoostTime + forwardBoostTimePerLevel * GetTotalLevels();;
        }

        public float GetCalculatedSurfaceDrag()
        {
            // On water or grounded: use reduced surface drag based on board level
            float factor = 1f - dragReductionPerLevel * GetTotalLevels();
            // factor in [minFactor, 1]
            float minFactor = minSurfaceDrag / Mathf.Max(baseSurfaceDrag, 0.0001f);
            factor = Mathf.Clamp(factor, minFactor, 1f);

            return baseSurfaceDrag * factor;
        }
        
        public float GetBaseAirDrag() => airDrag;
        
        public float GetBaseSurfaceDrag() => baseSurfaceDrag;
        
        public float GetForwardTimedBoost()
        {
            if (_timer > 0f)
            {
                _timer -= Time.deltaTime;
                return baseForwardBoost + forwardBoostPerLevel * GetTotalLevels();
            }
            return 0f;
        }
    }
}
