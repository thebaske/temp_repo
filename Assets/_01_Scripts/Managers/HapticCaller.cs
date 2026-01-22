using System;
using System.Collections;
using _01_Scripts.GameDataSystemScripts;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class HapticCaller : MonoBehaviour
    {
        [SerializeField] private BoolValue hapticOn;
        [SerializeField] private MMF_Player lightHapticPlayer;
        [SerializeField] private MMF_Player mediumHapticPlayer;
        [SerializeField] private MMF_Player hardHapticPlayer;
        [SerializeField] private MMF_Player rigidHapticPlayer;
        [SerializeField] private MMF_Player softHapticPlayer;
        
        public static HapticCaller Instance { get; private set; }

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

        private void Start()
        {
            hapticOn.LoadData();
        }

        public void PlayLightHaptic()
        {
            if (hapticOn.Value)
                lightHapticPlayer.PlayFeedbacks();
        }
        
        public void PlayMediumHaptic()
        {
            if (hapticOn.Value)
                mediumHapticPlayer.PlayFeedbacks();
        }
        
        public void PlayHardHaptic()
        {
            if (hapticOn.Value)
                hardHapticPlayer.PlayFeedbacks();
        }
        
        public void PlayRigidHaptic()
        {
            if (hapticOn.Value)
                rigidHapticPlayer.PlayFeedbacks();
        }
        
        public void PlaySoftHaptic()
        {
            if (hapticOn.Value)
                softHapticPlayer.PlayFeedbacks();
        }

        public void PlayMultipleHaptic(int noOfCalls, float delayBetweenCalls)
        {
            StartCoroutine(MultipleHapticCoroutine(noOfCalls, delayBetweenCalls));
        }

        private IEnumerator MultipleHapticCoroutine(int noOfCalls, float delayBetweenCalls)
        {
            for (int i = 0; i < noOfCalls; i++)
            {
                PlayLightHaptic();
                yield return new WaitForSeconds(delayBetweenCalls);
            }
        }
    }
}
