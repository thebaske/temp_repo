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
        
        public enum HapticType { Light, Medium, Hard, Rigid, Soft, }
        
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

        private void PlayHapticByType(HapticType hapticType)
        {
            switch (hapticType)
            {
                case HapticType.Light:
                    PlayLightHaptic();
                    break;
                case HapticType.Medium:
                    PlayMediumHaptic();
                    break;
                case HapticType.Hard:
                    PlayHardHaptic();
                    break;
                case HapticType.Rigid:
                    PlayRigidHaptic();
                    break;
                case HapticType.Soft:
                    PlaySoftHaptic();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(hapticType), hapticType, null);
            }
        }
        
        #region Rapid Haptics

        public RapidHapticHandle PlayRapidHaptic(HapticType hapticType, float interval)
        {
            RapidHapticHandle handle = new RapidHapticHandle();

            Coroutine coroutine = StartCoroutine(RapidHapticRoutine(handle, hapticType, interval));

            handle.Initialize(coroutine);

            return handle;
        }

        private IEnumerator RapidHapticRoutine(RapidHapticHandle handle, HapticType hapticType, float interval)
        {
            WaitForSeconds wait = new WaitForSeconds(interval);

            while (!handle.IsStopped)
            {
                PlayHapticByType(hapticType);
                yield return wait;
            }
        }

        public void StopRapidHaptic(RapidHapticHandle handle)
        {
            if (handle == null || handle.IsStopped)
                return;

            handle.MarkStopped();

            if (handle.Coroutine != null)
                StopCoroutine(handle.Coroutine);
        }

        #endregion
        
        public class RapidHapticHandle
        {
            internal Coroutine Coroutine;
            internal bool IsStopped;

            internal void Initialize(Coroutine coroutine)
            {
                Coroutine = coroutine;
            }

            internal void MarkStopped()
            {
                IsStopped = true;
            }
        }
    }
}
