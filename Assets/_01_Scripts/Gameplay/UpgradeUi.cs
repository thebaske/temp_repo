using System;
using System.Collections.Generic;
using _01_Scripts.Managers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _01_Scripts.Gameplay
{
    public class UpgradeUi : MonoBehaviour
    {
        [Header("References")] 
        [SerializeField] private UpgradeTypes upgradeTypeToReactTo;
        [SerializeField] private Image upgradeIcon;
        [SerializeField] private List<Image> upgradeBars;
        [SerializeField] private TMP_Text valueDisplayText;
        [SerializeField] private TMP_Text upgradeCostText;
        [SerializeField] private TMP_Text upgradeLevelText;
        [SerializeField] private GameObject maxedCover;

        [Header("Settings")] [SerializeField] private Color upgradeBarDefaultColor;
        [SerializeField] private Color upgradeBarUpgradedColor;
        [SerializeField] private string valuetextPrefix;

        private RectTransform _myRectTransform;
        private UpgradeProgress _upgradeReference;

        private void Start()
        {
            _myRectTransform = GetComponent<RectTransform>();
            
            _upgradeReference = UpgradesFetcher.Instance.FetchUpgrade(upgradeTypeToReactTo);
            _upgradeReference.OnLevelChanged += UpgradeReferenceOnOnLevelChanged;
            _upgradeReference.OnTierChanged += UpgradeReferenceOnOnTierChanged;
            
            UpdateUi();
        }

        private void OnDestroy()
        {
            _upgradeReference.OnLevelChanged -= UpgradeReferenceOnOnLevelChanged;
            _upgradeReference.OnTierChanged -= UpgradeReferenceOnOnTierChanged;
        }

        private void UpgradeReferenceOnOnLevelChanged(UpgradeProgress arg1, int arg2)
        {
            UpdateUi();
        }

        private void UpgradeReferenceOnOnTierChanged(UpgradeProgress arg1, int arg2)
        {
            UpdateUi();
        }

        private void UpdateUi()
        {
            if (upgradeIcon != null)
            {
                upgradeIcon.sprite = _upgradeReference.GetIcon();
            }
            
            for (int i = 0; i < upgradeBars.Count; i++)
            {
                if (i >= _upgradeReference.CurrentLevel)
                    upgradeBars[i].color = upgradeBarDefaultColor;
                else
                    upgradeBars[i].color = upgradeBarUpgradedColor;
            }

            if (upgradeLevelText != null)
                upgradeLevelText.text = _upgradeReference.GetTotalLevels().ToString();
            if (upgradeCostText != null)
                upgradeCostText.text = _upgradeReference.CurrentPrice.ToString();
            if (valueDisplayText != null)
                valueDisplayText.text = $"{valuetextPrefix}{_upgradeReference.GetValue()}";
            
            if (!_upgradeReference.HasNextTier && _upgradeReference.IsMaxLevelOfTier)
                maxedCover.SetActive(true);
            else
                maxedCover.SetActive(false);
        }

        public void CallUpgrade()
        {
            _upgradeReference.TryBuyUpgrade();
        }
        
        public UpgradeProgress GetUpgradeReference() => _upgradeReference;
        
        public RectTransform GetRectTransform() => _myRectTransform;
    }
}