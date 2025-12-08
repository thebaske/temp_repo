using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _01_Scripts.Gameplay
{
    public class DistanceTracker : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform projectile;        // surfer / ragdoll root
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

        private Vector3 _startPosForDistance;   // where we start measuring distance from
        private Vector3 _levelStartRawPos;      // cached world pos of startPoint
        private Vector3 _levelEndRawPos;        // cached world pos of endPoint
        private float _levelTotalRaw;           // raw distance from level start to end

        private bool _tracking = true;

        private float _lastTraveled;
        public float CurrentDistance => _lastTraveled;       // Projectile reads this for flag

        public static DistanceTracker Instance { get; private set; }
        
        private void Awake()
        {
            Instance = this;
            
            // Auto-assign projectile if left empty and this is a child of the projectile
            if (projectile == null)
            {
                if (transform.parent != null)
                    projectile = transform.parent;
                else
                    projectile = transform;
            }
        }

        private void Start()
        {
            if (projectile == null)
            {
                Debug.LogWarning("[DistanceTracker] No projectile assigned.");
                _tracking = false;
                return;
            }

            // ----- Distance start -----
            _startPosForDistance = GetPos(startPoint != null ? startPoint.position : projectile.position);

            // ----- Level start/end for slider (cache world positions ONCE) -----
            if (startPoint != null && endPoint != null)
            {
                _levelStartRawPos = GetPos(startPoint.position);
                _levelEndRawPos = GetPos(endPoint.position);
                _levelTotalRaw = Vector3.Distance(_levelStartRawPos, _levelEndRawPos);
            }
            else
            {
                _levelStartRawPos = Vector3.zero;
                _levelEndRawPos = Vector3.zero;
                _levelTotalRaw = 0f;
            }
        }

        private void Update()
        {
            if (!_tracking || projectile == null)
                return;

            Vector3 current = GetPos(projectile.position);

            // ---- 1) Distance text (HUD + world) ----
            float rawDistanceFromStart = Vector3.Distance(_startPosForDistance, current);
            float traveled = rawDistanceFromStart * distanceMultiplier;
            _lastTraveled = traveled;

            // HUD text
            if (hudDistanceText != null)
            {
                hudDistanceText.text = string.Format(displayFormat, traveled);
            }

            // World text above character (billboard facing camera)
            if (worldDistanceText != null)
            {
                Transform t = worldDistanceText.transform;
                t.position = projectile.position + Vector3.up * worldYOffset;

                Camera cam = Camera.main;
                if (cam != null)
                {
                    // Look towards camera, keep upright
                    t.rotation = Quaternion.LookRotation(cam.transform.forward, Vector3.up);
                }

                worldDistanceText.text = string.Format(displayFormat, traveled);
            }

            // ---- 2) Progress slider from fixed Start -> End ----
            if (hudProgressSlider != null && _levelTotalRaw > 0.001f)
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

        /// <summary>
        /// Called by Projectile when launching a new run.
        /// Resets distance but keeps the same Start/End for the slider.
        /// </summary>
        public void ResetTracking()
        {
            if (projectile == null)
            {
                Debug.LogWarning("[DistanceTracker] ResetTracking called but projectile is null.");
                return;
            }

            // Distance can either start from projectile or from startPoint.
            _startPosForDistance = GetPos(startPoint != null ? startPoint.position : projectile.position);
            _lastTraveled = 0f;
            _tracking = true;

            if (hudDistanceText != null)
                hudDistanceText.text = string.Format(displayFormat, 0f);

            if (worldDistanceText != null)
                worldDistanceText.text = string.Format(displayFormat, 0f);

            if (hudProgressSlider != null)
                hudProgressSlider.value = 0f;
        }

        /// <summary>
        /// Called by Projectile when ragdoll has stopped and flag is placed.
        /// </summary>
        public void StopTracking()
        {
            _tracking = false;
        }
    }
}
