using System;
using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Managers;
using TMPro;
using UnityEngine;

namespace _01_Scripts.UI
{
    public class SettingsScreen : MonoBehaviour
    {
        [Header("References")] 
        [SerializeField] private GameObject panelHolder;
        [SerializeField] private GameObject sfxObjOn;
        [SerializeField] private GameObject hapticObjOn;
        [SerializeField] private GameObject musicObjOn;
        [SerializeField] private BoolValue sfxOn;
        [SerializeField] private BoolValue hapticOn;
        [SerializeField] private BoolValue musicOn;
        [SerializeField] private TMP_Text versionTxt;

        private void OnEnable()
        {
            sfxOn.MyValueChanged += SfxValueChanged;
            hapticOn.MyValueChanged += HapticValueChanged;
            musicOn.MyValueChanged += MusicValueChanged;
        }

        private void OnDisable()
        {
            sfxOn.MyValueChanged -= SfxValueChanged;
            hapticOn.MyValueChanged -= HapticValueChanged;
            musicOn.MyValueChanged -= MusicValueChanged;
        }

        private void SfxValueChanged(bool arg0)
        {
            SetSfxState(sfxOn.Value);
            HapticCaller.Instance.PlayLightHaptic();
        }

        private void HapticValueChanged(bool arg0)
        {
            SetHapticState(hapticOn.Value);
            HapticCaller.Instance.PlayLightHaptic();
        }

        private void MusicValueChanged(bool arg0)
        {
            SetMusicState(musicOn.Value);
            HapticCaller.Instance.PlayLightHaptic();
        }

        // Start is called before the first frame update
        private void Start()
        {
            SetVersionText();
            SetSfxState(sfxOn.Value);
            SetHapticState(hapticOn.Value);
            SetMusicState(musicOn.Value);
        }

        private void SetSfxState(bool on)
        {
            sfxObjOn.SetActive(on);
        }
        
        private void SetMusicState(bool on)
        {
            musicObjOn.SetActive(on);
        }

        private void SetHapticState(bool on)
        {
            hapticObjOn.SetActive(on);
        }
        
        public void OpenPanel()
        {
            panelHolder.SetActive(true);
            HapticCaller.Instance.PlayLightHaptic();
        }
        
        public void ClosePanel()
        {
            panelHolder.SetActive(false);
            HapticCaller.Instance.PlayLightHaptic();
        }

        private void SetVersionText()
        {
            versionTxt.text = $"v:{Application.version}";
        }
    }
}
