using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _01_Scripts.Gameplay
{
    public class UpgradeUi : MonoBehaviour
    {
        [Header("References")] [SerializeField]
        private UpgradeProgress upgradeReference;

        [SerializeField] private Image upgradeIcon;
        [SerializeField] private List<Image> upgradeBars;
        [SerializeField] private TMP_Text valueDisplayText;
        [SerializeField] private TMP_Text upgradeCostText;
        [SerializeField] private TMP_Text upgradeLevelText;

        [Header("Settings")] [SerializeField] private Color upgradeBarDefaultColor;
        [SerializeField] private Color upgradeBarUpgradedColor;
        [SerializeField] private string valuetextPrefix;

        private void OnEnable()
        {
            upgradeReference.OnLevelChanged += UpgradeReferenceOnOnLevelChanged;
            upgradeReference.OnTierChanged += UpgradeReferenceOnOnTierChanged;
        }

        private void OnDisable()
        {
            upgradeReference.OnLevelChanged -= UpgradeReferenceOnOnLevelChanged;
            upgradeReference.OnTierChanged -= UpgradeReferenceOnOnTierChanged;
        }

        private void UpgradeReferenceOnOnLevelChanged(UpgradeProgress arg1, int arg2)
        {
            UpdateUi();
        }

        private void UpgradeReferenceOnOnTierChanged(UpgradeProgress arg1, int arg2)
        {
            UpdateUi();
        }

        private void Start()
        {
            UpdateUi();
        }

        private void UpdateUi()
        {
            upgradeIcon.sprite = upgradeReference.GetIcon();

            for (int i = 0; i < upgradeBars.Count; i++)
            {
                if (i >= upgradeReference.CurrentLevel)
                    upgradeBars[i].color = upgradeBarDefaultColor;
                else
                    upgradeBars[i].color = upgradeBarUpgradedColor;
            }

            if (upgradeLevelText != null)
                upgradeLevelText.text = upgradeReference.GetTotalLevels().ToString();
            if (upgradeCostText != null)
                upgradeCostText.text = upgradeReference.CurrentPrice.ToString();
            if (valueDisplayText != null)
                valueDisplayText.text = $"{valuetextPrefix}{upgradeReference.GetValue()}";
        }

        public void CallUpgrade()
        {
            upgradeReference.TryBuyUpgrade();
        }
    }
}