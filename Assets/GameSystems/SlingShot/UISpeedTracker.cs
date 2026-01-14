using System;
using BasicCore.BasicTools.DataCenter;
using BasicTools;
using BasicTools.InjectorMaster;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.ProceduralImage;

namespace GameSystems.SlingShot
{
    public class UISpeedTracker : MonoBehaviour
    {
        [SerializeField] private DataCenter dCenter;
        [SerializeField] private Vector2 minMaxSpeed;
        [SerializeField] private Vector2 minMaxFillAmount;
        [SerializeField] private Image fillImage;
        private void OnEnable()
        {
            InjectorMaster.GetDependency<DataManager>(InjectDataCenter);
        }

        private void InjectDataCenter(DataManager obj)
        {
            dCenter = obj.GetDataCenter();
            dCenter.OnValueChangedFloat += OnValueChangedFloatHandler;
        }

        private void OnDisable()
        {
            if (dCenter != null)
            {
                dCenter.OnValueChangedFloat -= OnValueChangedFloatHandler;
            }
        }

        private void OnValueChangedFloatHandler(DataValueTypes dvt, float value)
        {
            if (dvt == DataValueTypes.CurrentSpeed)
            {
                float zeroToOne = BTools.RemapValues(minMaxSpeed.x, minMaxSpeed.y, 0f, 1f,
                    Mathf.Clamp(value, minMaxSpeed.x, minMaxSpeed.y));
                fillImage.fillAmount = BTools.RemapValues(0f, 1f, minMaxFillAmount.x, minMaxFillAmount.y, zeroToOne);
            }
        }
    }
}
