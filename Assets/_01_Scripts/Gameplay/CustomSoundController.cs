using System;
using System.Collections;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class CustomSoundController : MonoBehaviour
    {
        private MMF_Player _soundPlayer;
        private MMF_MMSoundManagerSound _soundFeedback;
        private AudioSource _musicAudioSource;
        
        private void Awake()
        {
            _soundPlayer = GetComponent<MMF_Player>();
            _soundFeedback = _soundPlayer.GetFeedbackOfType<MMF_MMSoundManagerSound>();
            _soundFeedback.MaxVolume = 0f;
            _soundFeedback.MinVolume = 0f;
            _soundPlayer.PlayFeedbacks();
        }

        private IEnumerator Start()
        {
            // Give it some time so music starts first on start
            yield return new WaitForSeconds(0.5f);
            
            _musicAudioSource = MMSoundManager.Instance.FindByID(_soundFeedback.ID);
            _musicAudioSource.volume = 0f;
        }
        
        public void SetVolume(float volume) => _musicAudioSource.volume = volume;
    }
}