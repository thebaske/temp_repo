using System;
using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Interfaces;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using DataSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _01_Scripts.Gameplay
{
    public class DistanceTracker : MonoBehaviour, ISaveData
    {
        [Header("References")] 
        [SerializeField] private GameObject distanceTrackerUiHolder;
        [SerializeField] private TMP_Text percentDistanceText;
        [SerializeField] private TMP_Text uiDistanceText;
        [SerializeField] private RectTransform bestDistanceStrip;
        [SerializeField] private Slider hudProgressSlider;
        [SerializeField] private Flag currentFlag;
        [SerializeField] private Flag bestFlag;
        [SerializeField] private GameEvent distanceSurfedEvent;
        [SerializeField] private GameEvent distanceGlidedEvent;

        [Header("Settings")]
        [SerializeField] private float distanceMultiplier = 0.2f;
        [SerializeField] private string displayFormat = "{0:0}m";
        [SerializeField] private float bestStripAnchorFromY;
        [SerializeField] private float bestStripAnchorToY;

        private Transform _levelEndTrans;
        private Transform _projectileTrans;
        private GroundRaycaster _groundRaycaster;
        private Vector3 _startPos;
        private Vector3 _endPos;
        private float _levelTotal;
        private float _sliderProgress;

        private Vector3 _previousFlatPos;
        private float _accumulatedPath;

        public float CurrentDistance { get; private set; }
        public float CurrentSurfedDistance { get; private set; }
        public float CurrentGlidedDistance { get; private set; }
        public float BestDistance { get; private set; }
        public float BestSliderProgress { get; private set; }
        public int CurrentPercent { get; private set; }
        public int BestPercent { get; private set; }
        public float SliderProgress => _sliderProgress;
        public float AccumulatedPath => _accumulatedPath;
        public float AccumulatedPathProgress =>
            _levelTotal > 0.001f ? _accumulatedPath / _levelTotal : 0f;

        public static DistanceTracker Instance { get; private set; }
        
        private void Awake()
        {
            Instance = this;
            bestDistanceStrip.gameObject.SetActive(false);
            
            LoadData();
            
            if (BestDistance > 0f)
                SetBestDistanceStrip();
        }
        
        public void ResetData()
        {
            BestDistance = 0f;
            BestSliderProgress = 0f;
            BestPercent = 0;
            ES3.DeleteKey($"{transform.name}_BestDistance");
            ES3.DeleteKey($"{transform.name}_bestSliderProgress");
            ES3.DeleteKey($"{transform.name}_BestPercent");
        }
        
        private void Start()
        {
            SaveCaller.Instance.AddSaver(this);
            _projectileTrans = Projectile.Instance.GetRagdollRoot().transform;
            InjectorMaster.GetDependency<GroundRaycaster>(raycaster => _groundRaycaster = raycaster);

            _levelEndTrans = LevelLoaderManager.Instance.CurrentLevelPrefab.GetFinishLine().transform;
            
            _startPos = GetPos(_projectileTrans.position);
            _endPos = GetPos(_levelEndTrans.position);
            _levelTotal = Vector3.Distance(_startPos, _endPos);
            _previousFlatPos = _startPos;
            _accumulatedPath = 0f;
            
            Projectile.Instance.OnCrashStopped += OnCrashStopped;
            
            //bestFlag.PositionFlagToLastSavedPos();
        }

        private void OnDisable()
        {
            Projectile.Instance.OnCrashStopped -= OnCrashStopped;
        }

        private void OnCrashStopped()
        {
            if (CurrentDistance > BestDistance)
            {
                BestDistance = CurrentDistance;
                BestSliderProgress = _sliderProgress;
                BestPercent = CurrentPercent;
                
                SetBestDistanceStrip();
                bestFlag.RaiseFlag();
            }
            else
            {
                currentFlag.RaiseFlag();
            }
            
            SoundManager.Instance.PlayFlagAppearSfx();
            
            distanceSurfedEvent.RaiseInt((int)CurrentSurfedDistance);
            distanceGlidedEvent.RaiseInt((int)CurrentGlidedDistance);
        }

        private void Update()
        {
            Vector3 current = GetPos(_projectileTrans.position);

            _accumulatedPath += Vector3.Distance(_previousFlatPos, current);
            _previousFlatPos = current;

            // ---- 1) Distance text (HUD + world) ----
            float distanceFromStart = Vector3.Distance(_startPos, current);
            float traveled = distanceFromStart * distanceMultiplier;
            
            float traveledDifference = traveled - CurrentDistance;

            if (_groundRaycaster.IsGrounded)
                CurrentSurfedDistance += traveledDifference;
            else
                CurrentGlidedDistance += traveledDifference;
            
            CurrentDistance = traveled;

            uiDistanceText.text = string.Format(displayFormat, CurrentDistance);

            // Progress slider from start to end
            if (_levelTotal > 0.001f)
            {
                // distance from cached level start to current projectile pos
                float rawFromLevelStart = Vector3.Distance(_startPos, current);
                _sliderProgress = Mathf.Clamp01(rawFromLevelStart / _levelTotal);
                hudProgressSlider.value = _sliderProgress;

                CurrentPercent = (int)Utility.Remap(_sliderProgress, 0f, 1f, 0f, 100f);

                percentDistanceText.text = $"{CurrentPercent}%";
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

        private void SetBestDistanceStrip()
        {
            bestDistanceStrip.gameObject.SetActive(true);
            Vector3 pos = bestDistanceStrip.anchoredPosition;
            pos.y = Utility.Remap(BestSliderProgress, 0f, 1f, bestStripAnchorFromY, bestStripAnchorToY);
            bestDistanceStrip.anchoredPosition = pos;
        }

        public void SaveData()
        {
            ES3.Save($"{transform.name}_BestDistance", BestDistance);
            ES3.Save($"{transform.name}_bestSliderProgress", BestSliderProgress);
            ES3.Save($"{transform.name}_BestPercent", BestPercent);
        }

        public void LoadData()
        {
            BestDistance = ES3.Load($"{transform.name}_BestDistance", 0f);
            BestSliderProgress = ES3.Load($"{transform.name}_bestSliderProgress", 0f);
            BestPercent = ES3.Load($"{transform.name}_BestPercent", 0);
        }
    }
}
