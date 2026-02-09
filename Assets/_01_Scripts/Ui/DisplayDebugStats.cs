using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _01_Scripts.Ui
{
    public class DisplayDebugStats : MonoBehaviour
    {
        public static DisplayDebugStats Instance { get; private set; }

        [Header("UI")] 
        [SerializeField] private TMP_Text text;
        [SerializeField] private RectTransform background;
    
        [Header("Layout")] 
        [SerializeField] private Vector2 padding;
        [SerializeField] private float maxWidth;
        [SerializeField] private float fontSize;

        [Header("Controls")] 
        //[SerializeField] private bool autoClearEachFrame;

        private readonly Dictionary<string, LineData> _lines = new();
        private readonly List<string> _orderedKeys = new();
        private readonly Dictionary<string, bool> _categoryFoldout = new();
        private readonly StringBuilder _builder = new(1024);

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            text.fontSize = fontSize;
        }

        public void ToggleWindow()
        {
            background.gameObject.SetActive(!background.gameObject.activeSelf);
        }

        public void ShowText(
            string value,
            string category = "Default",
            string color = null,
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0)
        {
            string key = $"{file}:{line}";
            bool isNew = !_lines.ContainsKey(key);

            string richValue = color != null
                ? $"<color={color}>{value}</color>"
                : value;

            _lines[key] = new LineData
            {
                category = category,
                text = richValue,
                lastFrame = Time.frameCount
            };

            if (isNew)
                _orderedKeys.Add(key);

            if (!_categoryFoldout.ContainsKey(category))
                _categoryFoldout[category] = true;
        }

        private void LateUpdate()
        {
            _builder.Clear();

            foreach (var cat in _categoryFoldout)
            {
                bool hasAnyLine = false;

                foreach (var key in _orderedKeys)
                {
                    if (_lines.TryGetValue(key, out var line) &&
                        line.category == cat.Key)
                    {
                        hasAnyLine = true;
                        break;
                    }
                }

                if (!hasAnyLine)
                    continue;

                _builder.AppendLine(
                    $"<b>{(cat.Value ? "▼" : "▶")} {cat.Key}</b>");

                if (!cat.Value)
                    continue;

                foreach (var key in _orderedKeys)
                {
                    if (!_lines.TryGetValue(key, out var line))
                        continue;

                    if (line.category != cat.Key)
                        continue;

                    _builder.AppendLine("  " + line.text);
                }

                _builder.AppendLine();
            }

            text.text = _builder.ToString();
            ResizeBackground();

            /*if (autoClearEachFrame)
            {
                _lines.Clear();
                _orderedKeys.Clear();
            }*/
        }

        private void ResizeBackground()
        {
            text.ForceMeshUpdate();

            Vector2 preferred = text.GetPreferredValues(
                text.text,
                maxWidth,
                Mathf.Infinity);
            
            preferred.x = Mathf.Max(preferred.x, 50f);
            preferred.y = Mathf.Max(preferred.y, 50f);

            text.rectTransform.sizeDelta = preferred;
            background.sizeDelta = preferred + padding * 2f;
        }

        public void ToggleCategory(string category)
        {
            if (_categoryFoldout.ContainsKey(category))
                _categoryFoldout[category] = !_categoryFoldout[category];
        }

        private struct LineData
        {
            public string category;
            public string text;
            public int lastFrame;
        }
    }
}