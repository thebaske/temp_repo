using System;
using System.Collections;
using BasicCore.BasicTools.ValueSetters;
using BasicTools.InjectorMaster;
using BasicTools.Switchers.TextSwitchers;
using EconomyFlow;
using TMPro;
using UnityEngine;

namespace BasicCore.BasicTools.DataCenter.ValueSetters
{
    public class InGameMoneyEarned : MonoBehaviour
    {
        [SerializeField] private EconomyMap ecMap;
        [SerializeField] private int startMoney;
        [SerializeField] private int endMoney;
        [SerializeField] private int earnedMoney;
        [SerializeField] private TMP_ValueSetter valueTextField;
        private void OnEnable()
        {
            
            InjectorMaster.GetDependency<DataManager>(InjectDM);
        }

        private void InjectDM(DataManager obj)
        {
            ecMap = obj.GetEconomyMap();
            startMoney = ecMap.GetMoneyAmount();
            StartCoroutine(TextMoneyWOrker());
        }

        IEnumerator TextMoneyWOrker()
        {
            while (TextValueSwitcher.Instance is null)
            {
                yield return null;
            }
            TextValueSwitcher.Instance.UpdateValue(DataValueTypes.Money, startMoney.ToString("f0"));
        }
        public void OnLaunched()
        {
            startMoney = ecMap.GetMoneyAmount();
        }
        public void OnGameFinished()
        {
            endMoney = ecMap.GetMoneyAmount();
            earnedMoney = endMoney - startMoney;
            valueTextField.SetValue(earnedMoney.ToString());
        }
    }
}
