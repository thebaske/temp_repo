using _01_Scripts.Helpers.ValueSetters;
using BasicCore.BasicTools.ValueSetters;
using BasicTools.Switchers.TextSwitchers;
using UnityEngine;

namespace BasicCore.BasicTools.TextSwitchers
{
    public class WriteValueTextValueSwitcher : MonoBehaviour
    {
        [SerializeField] private TMP_ValueSetter valueSetter;

        [SerializeField] private string prefix, sufix;
        //[SerializeField] private IntValue valuetoWrite;

        private void OnEnable()
        {
            // if (TextValueSwitcher.Instance != null)
            // {
            //     // if (!string.IsNullOrWhiteSpace(prefix))
            //     // {
            //     //     prefix = LocalizationUtility.GetLocalizedStringFromValue(prefix, "DynamicTable");
            //     // }
            //     //
            //     // if (string.IsNullOrWhiteSpace(sufix))
            //     // {
            //     //     sufix =  LocalizationUtility.GetLocalizedStringFromValue(sufix, "DynamicTable");
            //     // }
            //     //valueSetter.SetValue(prefix + " " + valuetoWrite.Value.ToString()  + " " + sufix);
            // }
        }
    }
}
