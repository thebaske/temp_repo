using System;
using BasicTools.InjectorMaster;
using EconomyFlow;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BasicCore.BasicTools.DataCenter.EconomyFlow
{
    public class UpgradeUiElement : MonoBehaviour
    {
        [SerializeField] private DataValueTypes upgradeType;
        [SerializeField] private Button buyButton;
        [SerializeField] private TMP_Text priceText, levelText;
        [SerializeField] private EconomyMap economyMap;
        [SerializeField] private Image[] upgradeSlots;
        
        private void OnEnable()
        {
            InjectorMaster.GetDependency<DataManager>(InjectDataManager);
        }

        private void InjectDataManager(DataManager obj)
        {
            economyMap = obj.GetEconomyMap();
            economyMap.OnMoneyChanged += RefreshValues;
            RefreshValues();
        }

        private void OnDisable()
        {
            if (economyMap != null)
            {
                economyMap.OnMoneyChanged -= RefreshValues;
            }
        }

        private void HandleFivePackLeveling()
        {
            int currentLevel = economyMap.GetLevelForDataValue(upgradeType);
            
            int result = (int)Mathf.Repeat(currentLevel - 1, 5);
            for (int i = 0; i < upgradeSlots.Length; i++)
            {
                if (i<= result)
                {
                    upgradeSlots[i].enabled = true;
                }
                else
                {
                    upgradeSlots[i].enabled = false;
                }
            }
        }
        private void RefreshValues()
        {
            int price = economyMap.GetPriceForDataValue(upgradeType);
            int level = economyMap.GetLevelForDataValue(upgradeType);
            int value = economyMap.GetValueForDataValue(upgradeType);
            priceText.text = price.ToString();
            levelText.text = level.ToString();
            if (economyMap.CanSpendMoney(economyMap.GetPriceForDataValue(upgradeType), out DataValue<int> money))
            {
                buyButton.interactable = true;
            }
            else
            {
                buyButton.interactable = false;
            }

            HandleFivePackLeveling();
        }
        public void TryUpgrade()
        {
            int price = economyMap.GetPriceForDataValue(upgradeType);
            if (economyMap.CanSpendMoney(economyMap.GetPriceForDataValue(upgradeType), out DataValue<int> money))
            {
                if (economyMap.TrySpendMoney(price))
                {
                    economyMap.UpgradeValue(upgradeType);
                    
                }
            }
            RefreshValues();
        }
    }
}
