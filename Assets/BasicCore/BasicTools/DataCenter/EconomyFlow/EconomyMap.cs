using System;
using BasicCore.BasicTools.DataCenter;
using BasicCore.BasicTools.DataCenter.EconomyFlow;
using BasicTools.InjectorMaster;
using UnityEngine;
using UnityEngine.Serialization;


namespace EconomyFlow
{
    /// <summary>
    /// Economy layer for fetching upgradable values by reading source of truth from datacenter
    /// and fetching multiplied values by level from datacenter;
    /// </summary>
    [CreateAssetMenu(fileName = "EconomyMap", menuName = "Economy")]
    public class EconomyMap : ScriptableObject
    {
        public Action OnMoneyChanged;
        [SerializeField] private float multiplierValue;
        [SerializeField] private float multiplierPrice;

        [SerializeField] private UpgradeValue[] upgradeValues;
        [SerializeField] private DataCenter dataCenter;

        public int GetMoneyAmount()
        {
            if (dataCenter.GetIntResource(DataValueTypes.Money, out DataValue<int> result))
            {
                return result.Value;
            }

            return 0;
        }
        public void Initialize(DataCenter dc)
        {
            dataCenter = dc;
            LoadValues();
        }
        private void LoadValues()
        {
            for (int i = 0; i < upgradeValues.Length; i++)
            {
                if (dataCenter.GetIntResource(upgradeValues[i].GetUpgradeName, out DataValue<int> result))
                {
                    upgradeValues[i].Load(result);
                }
            }
        }

        public int GetPriceForDataValue(DataValueTypes value)
        {
            for (int i = 0; i < upgradeValues.Length; i++)
            {
                if (upgradeValues[i].GetUpgradeName == value)
                {
                    return (int)upgradeValues[i].GetCurrentPrice(multiplierPrice);
                }            
            }

            return 0;
        }
        public int GetValueForDataValue(DataValueTypes value)
        {
            
            for (int i = 0; i < upgradeValues.Length; i++)
            {
                if (upgradeValues[i].GetUpgradeName == value)
                {
                    
                    return (int)upgradeValues[i].GetCurrentValue(multiplierValue);
                }            
            }

            return 0;
        }

        public int GetLevelForDataValue(DataValueTypes dvt)
        {
            if (dataCenter.GetIntResource(dvt, out DataValue<int> result))
            {
                return result.Value;
            }

            if (dataCenter.GetFloatResource(dvt, out DataValue<float> resultfloat))
            {
                return (int)resultfloat.Value;
            }
            return 0;
        }
        public int GetPriceForLevel(DataValueTypes value, int level)
        {
            for (int i = 0; i < upgradeValues.Length; i++)
            {
                if (upgradeValues[i].GetUpgradeName == value)
                {
                    return (int)upgradeValues[i].GetPriceAtLevel(level, multiplierPrice);
                }            
            }

            return 0;
        }
        public int GetValueForLevel(DataValueTypes value, int level)
        {
            for (int i = 0; i < upgradeValues.Length; i++)
            {
                if (upgradeValues[i].GetUpgradeName == value)
                {
                    return (int)upgradeValues[i].GetValueAtLevel(level, multiplierValue);
                }            
            }

            return 0;
        }
        public bool CanSpendMoney(int amount, out DataValue<int> moneyResult)
        {
            if (dataCenter.GetIntResource(DataValueTypes.Money, out moneyResult) &&
                moneyResult.Value >= amount)
            {
                return true;
            }

            moneyResult = default;
            return false;
        }
        public bool TrySpendMoney(int amount)
        {
            if (CanSpendMoney(amount, out DataValue<int> moneyResult))
            {
                int remainMoney = moneyResult.Value -= amount;
                dataCenter.SetIntResource(DataValueTypes.Money, remainMoney);
                OnMoneyChanged?.Invoke();
                return true;
            }

            return false;
        }

        public void AddMoney(int amount)
        {
            if (dataCenter.GetIntResource(DataValueTypes.Money, out DataValue<int> result))
            {
                int currentMoney = result.Value;
                int toAdd = currentMoney + amount;
                dataCenter.SetIntResource(DataValueTypes.Money, toAdd);    
            }
            
        }
        public bool UpgradeValue(DataValueTypes dvt)
        {
            if (dataCenter.GetIntResource(dvt, out DataValue<int> result))
            {
                int value = result.Value + 1;
                dataCenter.SetIntResource(dvt, value);
                return true;
            }

            return false;
        }
        // make upgrade value name as dropdown list or accesable as enum for easier fetching
        // make a dict or enumm to parse upgrade values directly from economy map
        //isolate upgrade values so only economy map can access them and the rest of the game should only 
        //fetch from economy map
        //use value setters from city to display values in ui. 
        //make simple ui upgradable that only fetch values without scriptable references
        //make upgradable elements in ui fetch from economy map only, no references. 
        //make other implementations that need to read values like launcher ask from their managers which fetch them from 
        //economy map, maybe rename economy map to DataCenter... for values.
        
    }
}
