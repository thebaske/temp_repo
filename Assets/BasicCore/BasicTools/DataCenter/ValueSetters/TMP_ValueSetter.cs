using System;
using BasicCore.BasicTools.DataCenter;
using BasicCore.BasicTools.TextSwitchers;
using BasicTools.InjectorMaster;
using BasicTools.Switchers.TextSwitchers;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace BasicCore.BasicTools.ValueSetters
{
    public class TMP_ValueSetter : MonoBehaviour
    {
        [SerializeField] private TMP_Text textToSetValue;
        [FormerlySerializedAs("myValue")] [SerializeField] private DataValueTypes myDataValue;
        [SerializeField] private RectTransform rect;
        [SerializeField] private float scale = 0.3f;
        [SerializeField] private bool isSilent;
        [SerializeField] private string prefix, sufix;
        private Vector3 _originalScale;
        private bool initialized = false;
        private TextValueSwitcher switcher;
        
        private void Awake()
        {
            Initialize();
        }

        private void OnEnable()
        {
            if (myDataValue != DataValueTypes.NONE)
            {
                InjectorMaster.GetDependency<TextValueSwitcher>(InjectTextValueSwitcher);
            }
            
        }

        private void OnDisable()
        {
            if (switcher != null)
            {
                switcher.DeregisterValueSetter(this);
                switcher = null;
            }
        }

        private void InjectTextValueSwitcher(TextValueSwitcher tvs)
        {
            if (switcher != null)
            {
                switcher.RequestValueUpdate(this);
            }
            else
            {
                switcher = tvs;
                switcher.RegisterValueSetter(this);
                switcher.RequestValueUpdate(this);
            }
        }
        private void Initialize()
        {
            if (!initialized)
            {
                initialized = true;

                if (rect == null)
                {
                    rect = GetComponent<RectTransform>();
                }

                if (textToSetValue == null)
                {
                    textToSetValue = GetComponent<TMP_Text>();
                }

                _originalScale = rect.localScale;
            }
        }

        public DataValueTypes GetValueType()
        {
            return myDataValue;
        }

        public void TurnOn()
        {
            textToSetValue.enabled = true;
        }

        public void TurnOff()
        {
            textToSetValue.enabled = false;
        }

        private string prefixTranslated, sufixTranslated;
        public void SetValue(string value, bool silent = false)
        {
            Initialize();

            textToSetValue.text = (prefix + value + sufix);
            if (isSilent)
            {
                silent = true;
            }
            if (!silent)
            {
                AnimateValueChange();
            }
        }

        private void AnimateValueChange()
        {
            float localScale = _originalScale.x;

            rect.DOComplete();
            rect.DOPunchScale(new Vector3(localScale, localScale, localScale) * scale, 0.3f).OnComplete(() =>
            {
                rect.localScale = _originalScale;
            });
        }
    }

}