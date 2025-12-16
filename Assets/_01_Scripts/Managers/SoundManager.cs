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
        [SerializeField] private MMF_Player slingshotStretchSfxPlayer;
        [SerializeField] private MMF_Player slingshotReleaseSfxPlayer;
        
        private MMF_Player _currentSfxPlayer;
        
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
        
        public void PlayWaterContactSfx()
        {
            _currentSfxPlayer = waterContactSfxPlayer;
            waterContactSfxPlayer.PlayFeedbacks();
        }

        public void PlaySandContactSfx()
        {
            _currentSfxPlayer = sandContactSfxPlayer;
            sandContactSfxPlayer.PlayFeedbacks();
        }
        
        public void PlaySlingshotStretchSfx()
        {
            _currentSfxPlayer = slingshotStretchSfxPlayer;
            slingshotStretchSfxPlayer.PlayFeedbacks();
        }
        
        public void PlaySlingshotReleaseSfx()
        {
            slingshotReleaseSfxPlayer.PlayFeedbacks();
        }

        public void StopCurrentSfx()
        {
            _currentSfxPlayer?.StopFeedbacks();
        }
        
        #endregion
    }
}
