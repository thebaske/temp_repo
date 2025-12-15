using System;
using Cinemachine;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class CamController : MonoBehaviour
    {
        public CinemachineVirtualCamera upgradesCam;
        public CinemachineVirtualCamera launchCam;
        public CinemachineVirtualCamera flyCam;
        
        [Header("Camera Follow")]
        [SerializeField] private Transform cameraFollowTarget;
        [SerializeField] private Flag flagReference;
        [SerializeField] private float yFollowSpeed = 5f;
        [SerializeField] private float yOffset = 0f;
        
        [Header("Camera Distance")]
        [SerializeField] private float slowDistance = 10f;
        [SerializeField] private float fastDistance = 20f;
        [SerializeField] private float distanceSmooth = 5f;
        [SerializeField] private float minZ;
        [SerializeField] private float defaultZ;
        
        [Header("Speed Mapping")]
        [Tooltip("Speed at which camera reaches max distance")]
        [SerializeField] private float camMaxDistanceSpeed;
        [Tooltip("Speed at which camera shake starts")]
        [SerializeField] private float noiseStartSpeed;
        
        [Header("Noise")]
        [SerializeField] private float maxNoiseAmplitude = 1f;
        [SerializeField] private float noiseSmooth = 5f;

        public bool disableCamDistance;
        public bool disableNoise;
        
        public CinemachineVirtualCamera CurrentCam { get; private set; }

        private Projectile _projectile;
        private Transform _followSource;
        private CinemachineTransposer _transposer;
        private float _currentCamDistance;
        private float _currentZ;
        // For camera shake - noise
        private CinemachineBasicMultiChannelPerlin _noise;
        private float _currentNoiseAmplitude;
        private bool _stopNoiseUse;
        
        public static CamController Instance { get; private set; }

        private void Awake()
        {
            Instance = this;

            CurrentCam = upgradesCam;
            upgradesCam.gameObject.SetActive(true);
            launchCam.gameObject.SetActive(false);
            flyCam.gameObject.SetActive(false);
            
            _transposer = flyCam.GetCinemachineComponent<CinemachineTransposer>();
            _noise = flyCam.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
        }

        private void OnDisable()
        {
            _projectile.OnCrashed -= OnCrashed;
            _projectile.OnCrashStopped -= OnCrashStopped;
        }

        private void Start()
        {
            _projectile = Projectile.Instance;
            _followSource = _projectile.transform;
            
            _projectile.OnCrashed += OnCrashed;
            _projectile.OnCrashStopped += OnCrashStopped;
        }

        private void OnCrashed()
        {
            _stopNoiseUse = true;
        }

        private void OnCrashStopped()
        {
            _followSource = flagReference.transform;
        }

        private void LateUpdate()
        {
            //Debug.LogWarning(Vector3.Distance(flyCam.transform.position, cameraFollowTarget.position));

            float speed = _projectile.GetProjectileVelocity();
            if (_projectile.HasCrashed)
                speed = _projectile.GetRagdollVelocity();
            
            CamFollowerUpdate();
            UpdateFollowOffset(speed);
            UpdateNoise(speed);
        }
        
        private void CamFollowerUpdate()
        {
            Vector3 pos = cameraFollowTarget.position;

            pos.x = _followSource.position.x;
            pos.z = _followSource.position.z;

            float targetY = _followSource.position.y + yOffset;
            pos.y = Mathf.Lerp(pos.y, targetY, Time.deltaTime * yFollowSpeed);

            cameraFollowTarget.position = pos;
        }
        
        /*private void UpdateCameraDistance(float speed)
        {
            float t = Mathf.Clamp01(speed / camMaxDistanceSpeed);
            float targetDistance = Mathf.Lerp(slowDistance, fastDistance, t);

            _currentCamDistance = Mathf.Lerp(
                _currentCamDistance,
                targetDistance,
                Time.deltaTime * distanceSmooth
            );

            _framing.m_CameraDistance = _currentCamDistance;
        }*/
        
        
        private void UpdateFollowOffset(float speed)
        {
            if (disableCamDistance) return;
            
            // 0 speed = minZ
            // >= referenceSpeed = defaultZ
            float t = Mathf.Clamp01(speed / camMaxDistanceSpeed);
            float targetZ = Mathf.Lerp(minZ, defaultZ, t);

            _currentZ = Mathf.Lerp(
                _currentZ,
                targetZ,
                Time.deltaTime * distanceSmooth
            );

            Vector3 offset = _transposer.m_FollowOffset;
            offset.z = _currentZ;
            _transposer.m_FollowOffset = offset;
        }
        
        private void UpdateNoise(float speed)
        {
            if (disableNoise) return;
            
            if (_stopNoiseUse) return;
            
            float targetAmplitude = 0f;

            if (speed >= noiseStartSpeed)
            {
                float noiseT = Mathf.Clamp01((speed - noiseStartSpeed) / (camMaxDistanceSpeed - noiseStartSpeed));

                targetAmplitude = Mathf.Lerp(0f, maxNoiseAmplitude, noiseT);
            }

            _currentNoiseAmplitude = Mathf.Lerp(
                _currentNoiseAmplitude,
                targetAmplitude,
                Time.deltaTime * noiseSmooth
            );

            _noise.m_AmplitudeGain = _currentNoiseAmplitude;
        }

        public void UseFlyCam()
        {
            // 1) Make flyCam start from the current camera position/rotation
            var mainCam = Camera.main;
            if (mainCam != null)
            {
                flyCam.ForceCameraPosition(mainCam.transform.position, mainCam.transform.rotation);
            }

            // 2) Switch cams
            CurrentCam.gameObject.SetActive(false);
            flyCam.gameObject.SetActive(true);
            CurrentCam = flyCam;
        }

        public void UseLaunchCam()
        {
            CurrentCam.gameObject.SetActive(false);
            launchCam.gameObject.SetActive(true);
            CurrentCam = launchCam;
        }

        public void ChangeFollowSource(Transform source)
        {
            _followSource = source;
        }
    }
}
