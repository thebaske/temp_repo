using System;
using BasicCore.BasicTools.DataCenter;
using BasicTools;
using BasicTools.InjectorMaster;
using EconomyFlow;
using UnityEngine;

namespace GameSystems.VisualUpgrader
{
    public class VisualUpgrader : MonoBehaviour
    {
        [SerializeField] private DataValueTypes dataUpgradeType;
        [SerializeField] private int interval = 5;
        [SerializeField] private EconomyMap economyMap;
        private DataCenter dataCenter;
        [SerializeField] private GameObject[] upgradeModels;
        private void OnEnable()
        {
            InjectorMaster.GetDependency<DataManager>(InjectEconomyMap);
        }

        private void InjectEconomyMap(DataManager obj)
        {
            economyMap = obj.GetEconomyMap();
            dataCenter = obj.GetDataCenter();
            dataCenter.OnAnyValueChanged += HandleUpgrade;
            HandleUpgrade(dataUpgradeType, "");

        }

        private void OnDisable()
        {
            if (dataCenter != null)
            {
                dataCenter.OnAnyValueChanged -= HandleUpgrade;
            }
        }

        private void HandleUpgrade(DataValueTypes valueType, string result)
        {
            if (valueType == dataUpgradeType)
            {
                ProcessUpgrade(economyMap.GetLevelForDataValue(dataUpgradeType));
            }
        }

        private void ProcessUpgrade(int currentLevel)
        {
            if (transform.childCount > 0)
            {
                transform.DeleteChildren();
            }
            int upgradeIndex = currentLevel / 5;
            if (upgradeIndex >= upgradeModels.Length - 1)
            {
                Instantiate(upgradeModels[upgradeModels.Length - 1], transform.position,  Quaternion.identity, transform);
                return;
            }
            for (int i = 0; i < upgradeModels.Length; i++)
            {
                if (i == upgradeIndex)
                {
                    Instantiate(upgradeModels[i], transform.position,  Quaternion.identity, transform);
                }
            }
        }
    }
}
