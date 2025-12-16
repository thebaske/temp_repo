using System;
using _01_Scripts.GameDataSystemScripts;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class SoundManager : MonoBehaviour
    {
        [Header("General")]
        [SerializeField] private MMSoundManager mmSoundManager;
        public BackgroundMusicController backgroundMusicController;
        [SerializeField] private BoolValue soundOn;
        [SerializeField] private BoolValue musicOn;

        [Header("Sfx")]
        [SerializeField] private MMF_Player genericBtnSfxPlayer;
        [SerializeField] private MMF_Player waterContactSfxPlayer;
        [SerializeField] private MMF_Player sandContactSfxPlayer;
        [SerializeField] private MMF_Player airborneSfxPlayer;
        [SerializeField] private MMF_Player slingshotStretchSfxPlayer;
        [SerializeField] private MMF_Player slingshotReleaseSfxPlayer;
        
        public static SoundManager Instance { get; private set; }
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        
        private void OnEnable()
        {
            soundOn.MyValueChanged += SoundValueChanged;
            musicOn.MyValueChanged += MusicValueChanged;
        }

        private void OnDisable()
        {
            soundOn.MyValueChanged -= SoundValueChanged;
            musicOn.MyValueChanged -= MusicValueChanged;
        }

        private void SoundValueChanged(bool value)
        {
            if (value)
                mmSoundManager.UnmuteSfx();
            else
                mmSoundManager.MuteSfx();
        }

        private void MusicValueChanged(bool value)
        {
            if (value)
                mmSoundManager.UnmuteMusic();
            else
                mmSoundManager.MuteMusic();
        }

        private void Start()
        {
            soundOn.LoadData();
            musicOn.LoadData();
            
            SoundValueChanged(soundOn.Value);
            MusicValueChanged(musicOn.Value);
        }
        
        #region Sfx

        public void PlayGenericBtnSfx()
        {
            genericBtnSfxPlayer.PlayFeedbacks();
        }
        
        public void ActivateWaterContactSfx(bool state)
        {
            if (state)
                waterContactSfxPlayer.PlayFeedbacks();
            else
                waterContactSfxPlayer.StopFeedbacks();
        }

        public void ActivateSandContactSfx(bool state)
        {
            if (state)
                sandContactSfxPlayer.PlayFeedbacks();
            else
                sandContactSfxPlayer.StopFeedbacks();
        }

        public void ActivateAirborneSfx(bool state)
        {
            if (state)
                airborneSfxPlayer.PlayFeedbacks();
            else
                airborneSfxPlayer.StopFeedbacks();
        }
        
        public void ActivateSlingshotStretchSfx(bool state)
        {
            if (state)
                slingshotStretchSfxPlayer.PlayFeedbacks();
            else
                slingshotStretchSfxPlayer.StopFeedbacks();
        }
        
        public void PlaySlingshotReleaseSfx()
        {
            slingshotReleaseSfxPlayer.PlayFeedbacks();
        }

        public void StopAllSfx()
        {
            waterContactSfxPlayer.StopFeedbacks();
            sandContactSfxPlayer.StopFeedbacks();
            airborneSfxPlayer.StopFeedbacks();
            slingshotStretchSfxPlayer.StopFeedbacks();
        }
        
        #endregion
    }
}
