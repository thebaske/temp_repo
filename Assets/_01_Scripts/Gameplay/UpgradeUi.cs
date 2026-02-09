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
        [SerializeField] private GameObject grayoutCover;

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
            
            Bank.Instance.OnMoneyAmountChanged += OnMoneyAmountChanged;
            Projectile.Instance.OnLaunched += OnLaunched;
            
            UpdateUi();
            UpdateCanAffordCover(Bank.Instance.GetMoneyAmount());
        }

        private void OnLaunched()
        {
            Bank.Instance.OnMoneyAmountChanged -= OnMoneyAmountChanged;
            Projectile.Instance.OnLaunched -= OnLaunched;
            
            _upgradeReference.OnLevelChanged -= UpgradeReferenceOnOnLevelChanged;
            _upgradeReference.OnTierChanged -= UpgradeReferenceOnOnTierChanged;
        }

        private void OnMoneyAmountChanged(ulong money)
        {
            UpdateCanAffordCover(money);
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
                upgradeCostText.text = _upgradeReference.CurrentPriceText;
            if (valueDisplayText != null)
                valueDisplayText.text = $"{valuetextPrefix}{_upgradeReference.GetValue():0.##}";
            
            if (!_upgradeReference.HasNextTier && _upgradeReference.IsMaxLevelOfTier)
                maxedCover.SetActive(true);
            else
                maxedCover.SetActive(false);
        }

        private void UpdateCanAffordCover(ulong money)
        {
            grayoutCover.SetActive(_upgradeReference.CurrentPrice >= money);
        }

        public void CallUpgrade()
        {
            _upgradeReference.TryBuyUpgrade();
        }
        
        public UpgradeProgress GetUpgradeReference() => _upgradeReference;
        
        public RectTransform GetRectTransform() => _myRectTransform;
    }
}