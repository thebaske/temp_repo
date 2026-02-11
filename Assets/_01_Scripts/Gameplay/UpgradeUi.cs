using System;
using System.Collections.Generic;
using _01_Scripts.Managers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.ProceduralImage;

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
        [SerializeField] private ProceduralImage upgradeFill;

        [Header("Settings")] [SerializeField] private Color upgradeBarDefaultColor;
        [SerializeField] private Color upgradeBarUpgradedColor;
        [SerializeField] private string valuetextPrefix;

        private RectTransform _myRectTransform;
        private UpgradeProgress _upgradeReference;
        private Bank _bankInstance;
        
        private void Start()
        {
            _myRectTransform = GetComponent<RectTransform>();
            
            _upgradeReference = UpgradesFetcher.Instance.FetchUpgrade(upgradeTypeToReactTo);
            _upgradeReference.OnLevelChanged += UpgradeReferenceOnOnLevelChanged;
            _upgradeReference.OnTierChanged += UpgradeReferenceOnOnTierChanged;
            
            _bankInstance = Bank.Instance;
            
            SubToCurrency(true);
            Projectile.Instance.OnLaunched += OnLaunched;
            
            UpdateUi();
            UpdateCanAffordCover();
        }

        private void OnLaunched()
        {
            SubToCurrency(false);
            Projectile.Instance.OnLaunched -= OnLaunched;
            
            _upgradeReference.OnLevelChanged -= UpgradeReferenceOnOnLevelChanged;
            _upgradeReference.OnTierChanged -= UpgradeReferenceOnOnTierChanged;
        }

        private void SubToCurrency(bool state)
        {
            if (_upgradeReference.GetCurrencyToUse() == Bank.Currency.Money)
            {
                if (state)
                    _bankInstance.OnMoneyAmountChanged += OnMoneyAmountChanged;
                else
                    _bankInstance.OnMoneyAmountChanged -= OnMoneyAmountChanged;
            }
            else if (_upgradeReference.GetCurrencyToUse() == Bank.Currency.Gems)
            {
                if (state)
                    _bankInstance.OnGemsAmountChanged += OnGemsAmountChanged;
                else
                    _bankInstance.OnGemsAmountChanged -= OnGemsAmountChanged;
            }
        }
        
        private void OnMoneyAmountChanged(ulong money)
        {
            UpdateCanAffordCover();
        }

        private void OnGemsAmountChanged(int gems)
        {
            UpdateCanAffordCover();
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

            // Update upgrade level if used
            if (upgradeLevelText != null)
                upgradeLevelText.text = _upgradeReference.GetTotalLevels().ToString();
            
            // Update upgrade cost if used
            if (upgradeCostText != null)
                upgradeCostText.text = _upgradeReference.CurrentPriceText;
            
            // Update value of upgrade if used
            if (valueDisplayText != null)
                valueDisplayText.text = $"{valuetextPrefix}{_upgradeReference.GetValue():0.##}";

            // Update fill if used
            if (upgradeFill != null)
                upgradeFill.fillAmount = _upgradeReference.CurrentLevel / (float)_upgradeReference.GetMaxLevel();
            
            if (!_upgradeReference.HasNextTier && _upgradeReference.IsMaxLevelOfTier)
                maxedCover.SetActive(true);
            else
                maxedCover.SetActive(false);
            
            UpdateCanAffordCover();;
        }

        private void UpdateCanAffordCover()
        {
            // If maxed we dont need cover
            if (!_upgradeReference.HasNextTier && _upgradeReference.IsMaxLevelOfTier)
            {
                grayoutCover.SetActive(false);
                return;
            }

            grayoutCover.SetActive(!_bankInstance.CanSpendCurrency(_upgradeReference.GetCurrencyToUse(), _upgradeReference.CurrentPrice));
        }

        public void CallUpgrade()
        {
            _upgradeReference.TryBuyUpgrade();
        }
        
        public UpgradeProgress GetUpgradeReference() => _upgradeReference;
        
        public RectTransform GetRectTransform() => _myRectTransform;
    }
}