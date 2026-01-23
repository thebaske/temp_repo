using System;
using System.Collections.Generic;
using _01_Scripts.Gameplay;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class UpgradesFetcher : MonoBehaviour
    {
        public Action<UpgradeProgress> OnUpgradeHappenedEvent;
        [SerializeField] private List<UpgradesFetcherData> upgradesFetcherDatas;
        
        public static UpgradesFetcher Instance { get; private set; }
        
        private void Awake()
        {
            Instance = this;
            for (int i = 0; i < upgradesFetcherDatas.Count; i++)
            {
                upgradesFetcherDatas[i].upgrade.OnLevelChanged += OnUpgradeHappened;
            }
        }

        public void OnUpgradeHappened(UpgradeProgress progress, int model)
        {
            OnUpgradeHappenedEvent?.Invoke(progress);
        }
        public UpgradeProgress FetchUpgrade(UpgradeTypes upgradeType)
        {
            foreach (UpgradesFetcherData upgradesFetcherData in upgradesFetcherDatas)
            {
                if (upgradesFetcherData.upgradeType == upgradeType)
                    return upgradesFetcherData.upgrade;
            }

            Debug.LogError("Upgrade not found!");
            return null;
        }
        
        [Serializable]
        private class UpgradesFetcherData
        {
            public UpgradeProgress upgrade;
            public UpgradeTypes upgradeType;
        }
    }
}
