using System;
using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Gameplay;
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
        [SerializeField] private CustomSoundController waterSoundController;
        [SerializeField] private CustomSoundController sandSoundController;
        [SerializeField] private CustomSoundController airborneSoundController;
        [SerializeField] private MMF_Player slingshotStretchSfxPlayer;
        [SerializeField] private MMF_Player slingshotReleaseSfxPlayer;
        [SerializeField] private MMF_Player waterHitSfxPlayer;
        [SerializeField] private MMF_Player groundHitSfxPlayer;
        [SerializeField] private MMF_Player coinsDropSfxPlayer;
        [SerializeField] private MMF_Player upgradeSfxPlayer;
        [SerializeField] private MMF_Player gameEndRewardCollectSfxPlayer;
        [SerializeField] private MMF_Player chestOpenCoinsSfxPlayer;
        [SerializeField] private MMF_Player geyserSfxPlayer;
        [SerializeField] private MMF_Player boosterSfxPlayer;
        [SerializeField] private MMF_Player coinCollectSfxPlayer;
        [SerializeField] private MMF_Player speedPadSfxPlayer;
        [SerializeField] private MMF_Player flagAppearSfxPlayer;
        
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
        
        public void PlayWaterHitSfx()
        {
            waterHitSfxPlayer.PlayFeedbacks();
        }
        
        public void PlayGroundHitSfx()
        {
            groundHitSfxPlayer.PlayFeedbacks();
        }
        
        public void PlayCoinsDropSfx()
        {
            coinsDropSfxPlayer.PlayFeedbacks();
        }
        
        public void PlayUpgradeSfx()
        {
            upgradeSfxPlayer.PlayFeedbacks();
        }
        
        public void PlayGameEndRewardCollectSfx()
        {
            gameEndRewardCollectSfxPlayer.PlayFeedbacks();
        }
        
        public void PlayChestOpenCoinsSfx()
        {
            chestOpenCoinsSfxPlayer.PlayFeedbacks();
        }
        
        public void PlayGeyserSfx()
        {
            geyserSfxPlayer.PlayFeedbacks();
        }
        
        public void PlayBoosterSfx()
        {
            boosterSfxPlayer.PlayFeedbacks();
        }
        
        public void PlayCoinCollectSfx()
        {
            coinCollectSfxPlayer.PlayFeedbacks();
        }

        public void PlaySpeedPadSfx()
        {
            speedPadSfxPlayer.PlayFeedbacks();
        }

        public void PlayFlagAppearSfx()
        {
            flagAppearSfxPlayer.PlayFeedbacks();
        }
        
        public CustomSoundController GetWaterSoundController() => waterSoundController;
        public CustomSoundController GetSandSoundController() => sandSoundController;
        public CustomSoundController GetAirborneSoundController() => airborneSoundController;
        
        #endregion
    }
}
