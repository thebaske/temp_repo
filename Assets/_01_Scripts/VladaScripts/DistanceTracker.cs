using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DistanceTracker : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform projectile;   // surfer / character
    [SerializeField] private Transform startPoint;   // launch position
    [SerializeField] private Transform finishPoint;  // level end

    [Header("UI")]
    [SerializeField] private TMP_Text hudDistanceText;    // UI distance (m)
    [SerializeField] private Slider hudProgressSlider;    // progress bar (0–1)

    [Header("World Space Text")]
    [SerializeField] private TMP_Text worldDistanceText;  // floating text above surfer
    [SerializeField] private Vector3 worldTextOffset = new Vector3(0f, 2f, 0f);

    [Header("Formatting")]
    [SerializeField] private string distanceFormat = "{0:0} M";  // <-- Capital M

    [Header("Distance Scaling")]
    [SerializeField, Tooltip("Multiply the real distance to make it look longer or shorter.")]
    private float distanceMultiplier = 1f;

    [Header("Settings")]
    [SerializeField] private bool clampToFinishDistance = true;

    private float _totalDistance;     // total start → finish distance
    private bool _tracking = true;    // stops when surfer hits water
    private Vector3 _startXZ;
    private Vector3 _finishXZ;

    private void Start()
    {
        if (projectile == null || startPoint == null || finishPoint == null)
        {
            Debug.LogError("[DistanceTracker] Missing references!");
            enabled = false;
            return;
        }

        // Project start and finish to XZ plane (ignore height)
        _startXZ = new Vector3(startPoint.position.x, 0f, startPoint.position.z);
        _finishXZ = new Vector3(finishPoint.position.x, 0f, finishPoint.position.z);

        _totalDistance = Vector3.Distance(_startXZ, _finishXZ);

        if (_totalDistance < 0.01f)
            _totalDistance = 0.01f;

        UpdateUI(0f);
        UpdateWorldText(0f);
    }

    private void Update()
    {
        if (!_tracking) return;

        // Project projectile to XZ
        Vector3 projectileXZ = new Vector3(
            projectile.position.x,
            0f,
            projectile.position.z
        );

        // Calculate raw distance
        float rawDistance = Vector3.Distance(_startXZ, projectileXZ);

        // Apply scaling (1m → X meters)
        float traveled = rawDistance * distanceMultiplier;

        if (clampToFinishDistance)
            traveled = Mathf.Min(traveled, _totalDistance * distanceMultiplier);

        float progress01 = Mathf.Clamp01(rawDistance / _totalDistance);

        UpdateUI(traveled, progress01);
        UpdateWorldText(traveled);
    }

    // ---------------- UI UPDATE ----------------

    private void UpdateUI(float traveled, float progress01 = -1f)
    {
        if (hudDistanceText != null)
            hudDistanceText.text = string.Format(distanceFormat, traveled);

        if (hudProgressSlider != null)
        {
            if (progress01 < 0f)
                progress01 = Mathf.Clamp01(traveled / (_totalDistance * distanceMultiplier));

            hudProgressSlider.value = progress01;
        }
    }

    private void UpdateWorldText(float traveled)
    {
        if (worldDistanceText == null) return;

        worldDistanceText.text = string.Format(distanceFormat, traveled);
        worldDistanceText.transform.position = projectile.position + worldTextOffset;
    }

    // ---------------- CONTROL ----------------

    /// <summary>Stops updating the distance. Called when surfer hits water.</summary>
    public void StopTracking()
    {
        _tracking = false;
    }

    /// <summary>Resets tracking for a new launch.</summary>
    public void ResetTracking()
    {
        _tracking = true;

        // reset start point to current projectile position
        _startXZ = new Vector3(projectile.position.x, 0f, projectile.position.z);

        UpdateUI(0f, 0f);
        UpdateWorldText(0f);
    }
}