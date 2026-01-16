using System;
using System.Collections;
using _01_Scripts.GameDataSystemScripts;
using MoreMountains.NiceVibrations;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class HapticCaller : MonoBehaviour
    {
        [SerializeField] private BoolValue hapticOn;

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
                MMVibrationManager.Haptic(HapticTypes.LightImpact);
        }
        
        public void PlayMediumHaptic()
        {
            if (hapticOn.Value)
                MMVibrationManager.Haptic(HapticTypes.MediumImpact);
        }
        
        public void PlayHeavyHaptic()
        {
            if (hapticOn.Value)
                MMVibrationManager.Haptic(HapticTypes.HeavyImpact);
        }
        
        public void PlayRigidHaptic()
        {
            if (hapticOn.Value)
                MMVibrationManager.Haptic(HapticTypes.RigidImpact);
        }
        
        public void PlaySoftHaptic()
        {
            if (hapticOn.Value)
                MMVibrationManager.Haptic(HapticTypes.SoftImpact);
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
