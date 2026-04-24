using System;
using _01_Scripts.Gameplay;
using BasicCore.BasicTools.DataCenter;
using BasicCore.BasicTools.ValueSetters;
using BasicTools;
using BasicTools.InjectorMaster;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using UnityEngine.UI.ProceduralImage;

namespace GameSystems.SlingShot
{
    public class UISpeedTracker : MonoBehaviour
    {
        [SerializeField] private DataCenter dCenter;
        [SerializeField] private Vector2 minMaxSpeed_Display;
        [SerializeField] private Vector2 minMaxSpeed_Actual;
        [SerializeField] private Vector2 minMaxFillAmount;
        [SerializeField] private Image fillImage;
        [SerializeField] private TMP_ValueSetter actualSpeed;
        [SerializeField] private AnimationCurve speedDistributionCurve;
        [Header("Color")]
        [SerializeField] private Color lowSpeedColor;
        [SerializeField] private Color highSpeedColor;
        [SerializeField, Range(0,1)] private float startColorChangeBellow;
        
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
                float actualSPeedRemapped = BTools.RemapValues(minMaxSpeed_Actual.x, minMaxSpeed_Actual.y,
                    minMaxSpeed_Display.x, minMaxSpeed_Display.y,
                    Mathf.Clamp(value, minMaxSpeed_Actual.x, minMaxSpeed_Actual.y));
                float zeroToOne = BTools.RemapValues(minMaxSpeed_Display.x, minMaxSpeed_Display.y, 0f, 1f,
                    Mathf.Clamp(actualSPeedRemapped, minMaxSpeed_Display.x, minMaxSpeed_Display.y));
                float curveEvaluated = speedDistributionCurve.Evaluate(zeroToOne);
                fillImage.fillAmount = BTools.RemapValues(0f, 1f, minMaxFillAmount.x, minMaxFillAmount.y, curveEvaluated);
                actualSpeed.SetValue(actualSPeedRemapped.ToString("f0"));
                
                ColorChange(zeroToOne);
            }
        }

        private void ColorChange(float zeroToOne)
        {
            if (zeroToOne < startColorChangeBellow)
            {
                float t = zeroToOne / startColorChangeBellow;

                fillImage.color = Color.Lerp(lowSpeedColor, highSpeedColor, t);
            }
            else
            {
                fillImage.color = highSpeedColor;
            }
        }
    }
}
