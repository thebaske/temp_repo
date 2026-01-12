
using BasicCore.BasicTools.ValueSetters;
using UnityEngine;
using UnityEngine.UI;

namespace _01_Scripts.Helpers.ValueSetters
{
    public class IconValueSetter : TMP_ValueSetter
    {
        [SerializeField] private Image iconHolder;
        [SerializeField] private TMP_ValueSetter textValueSetter;
        
        
        public void SetValueIcon(Sprite icon, string value)
        {
            SetValue(value);
            iconHolder.sprite = icon;
        }
    }
}
