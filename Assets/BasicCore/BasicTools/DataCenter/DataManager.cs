using System;
using BasicTools.InjectorMaster;
using EconomyFlow;
using UnityEngine;

namespace BasicCore.BasicTools.DataCenter
{
    public class DataManager : MonoBehaviour
    {
        [SerializeField] private DataCenter dc;
        [SerializeField] private EconomyMap economyMap;
        public static DataManager instance;
        private void Start()
        {
            dc.Initialize();
            if (economyMap != null)
            {
                economyMap.Initialize(dc);
            }
            InjectorMaster.CreateDependency(this);
            
        }

        public DataCenter GetDataCenter() => dc;
        public EconomyMap GetEconomyMap() => economyMap;
    }
}
