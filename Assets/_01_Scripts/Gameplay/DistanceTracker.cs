using System;
using _01_Scripts.GameDataSystemScripts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _01_Scripts.Gameplay
{
    public class DistanceTracker : MonoBehaviour
    {
        [Header("References")] 
        [SerializeField] private GameObject distanceTrackerUiHolder;
        [SerializeField] private TMP_Text percentDistanceText;
        [SerializeField] private TMP_Text uiDistanceText;

        [Header("Progress Slider (Paper Plane style)")]
        [SerializeField] private Slider hudProgressSlider;
        [SerializeField] private Transform startPoint;
        [SerializeField] private Transform endPoint;

        [Header("Settings")]
        [SerializeField] private float distanceMultiplier = 0.2f;
        [SerializeField] private string displayFormat = "{0:0}m";
        [SerializeField] private float worldYOffset = 2f;          // height above character

        private Transform _projectileTrans;
        private Vector3 _startPosForDistance;
        private Vector3 _levelStartRawPos;
        private Vector3 _levelEndRawPos;
        private float _levelTotalRaw;

        private float _lastTraveled;
        public float CurrentDistance => _lastTraveled;

        public static DistanceTracker Instance { get; private set; }
        
        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            _projectileTrans = Projectile.Instance.GetRagdollRoot().transform;
            
            _startPosForDistance = GetPos(startPoint.position);
            _levelStartRawPos = GetPos(startPoint.position);
            _levelEndRawPos = GetPos(endPoint.position);
            _levelTotalRaw = Vector3.Distance(_levelStartRawPos, _levelEndRawPos);
        }

        private void Update()
        {
            Vector3 current = GetPos(_projectileTrans.position);

            // ---- 1) Distance text (HUD + world) ----
            float rawDistanceFromStart = Vector3.Distance(_startPosForDistance, current);
            float traveled = rawDistanceFromStart * distanceMultiplier;
            _lastTraveled = traveled;

            uiDistanceText.text = string.Format(displayFormat, traveled);

            // Progress slider from start to end
            if (_levelTotalRaw > 0.001f)
            {
                // distance from cached level start to current projectile pos
                float rawFromLevelStart = Vector3.Distance(_levelStartRawPos, current);
                float progress01 = Mathf.Clamp01(rawFromLevelStart / _levelTotalRaw);
                hudProgressSlider.value = progress01;
                
                percentDistanceText.text = Utility.Remap(progress01, 0f, 1f, 0f, 100f).ToString("0") + "%";
            }
        }

        private Vector3 GetPos(Vector3 pos)
        {
            return new Vector3(pos.x, 0f, pos.z);
        }

        public void EnableDistanceTrackerUi(bool state)
        {
            distanceTrackerUiHolder.SetActive(state);
            uiDistanceText.gameObject.SetActive(state);
        }
    }
}
