using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _01_Scripts.Gameplay
{
    public class DistanceTracker : MonoBehaviour
    {
        [Header("References")] 
        [SerializeField] private GameObject distanceTrackerUiHolder;
        [SerializeField] private TMP_Text hudDistanceText;    // UI text on canvas
        [SerializeField] private TMP_Text worldDistanceText;  // text above character

        [Header("Progress Slider (Paper Plane style)")]
        [SerializeField] private Slider hudProgressSlider;    // UI slider
        [SerializeField] private Transform startPoint;        // "Start" transform in scene
        [SerializeField] private Transform endPoint;          // "End" transform in scene

        [Header("Settings")]
        [SerializeField] private bool trackXZOnly = true;          // ignore height
        [SerializeField] private float distanceMultiplier = 0.2f;  // tweak to taste
        [SerializeField] private string displayFormat = "{0:0} M"; // e.g. "123 M"
        [SerializeField] private float worldYOffset = 2f;          // height above character

        private Transform _projectileTrans;
        private Camera _mainCam;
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
            _projectileTrans = Projectile.Instance.transform;
            _mainCam = Camera.main;
            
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

            // HUD text
            hudDistanceText.text = string.Format(displayFormat, traveled);

            // World text above character (billboard facing camera)
            Transform t = worldDistanceText.transform;
            t.position = _projectileTrans.position + Vector3.up * worldYOffset;

            // Look towards camera, keep upright
            t.rotation = Quaternion.LookRotation(_mainCam.transform.forward, Vector3.up);

            worldDistanceText.text = string.Format(displayFormat, traveled);

            // ---- 2) Progress slider from fixed Start -> End ----
            if (_levelTotalRaw > 0.001f)
            {
                // distance from cached level start to current projectile pos
                float rawFromLevelStart = Vector3.Distance(_levelStartRawPos, current);
                float progress01 = Mathf.Clamp01(rawFromLevelStart / _levelTotalRaw);
                hudProgressSlider.value = progress01;
            }
        }

        private Vector3 GetPos(Vector3 pos)
        {
            if (!trackXZOnly) return pos;
            return new Vector3(pos.x, 0f, pos.z);
        }

        public void EnableDistanceTrackerUi(bool state)
        {
            distanceTrackerUiHolder.SetActive(state);
        }
    }
}
