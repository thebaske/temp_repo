using System.Collections.Generic;
using UnityEngine;

namespace GameSystems.SlingShot
{
    [RequireComponent(typeof(Rigidbody))]
    public class VelocityHeightPredictor : MonoBehaviour
    {
        [Header("Detection")]
        public float lookAheadDistance = 5f;
        public int rayCount = 5;
        public float raySpacing = 1.2f;
        public LayerMask groundLayer;

        [Header("Smoothing & Constraints")]
        public float smoothSpeed = 12f;
        public float maxSlopeAngle = 45f;
        public float hoverHeight = 1f;

        [Header("Visuals")]
        [SerializeField] private int maxTrailPoints = 30;
        private Queue<Vector3> hitPointTrail = new Queue<Vector3>();
        private Vector3 slopeStartVisual;
        private Vector3 slopeEndVisual;

        private Rigidbody rb;
        private string lastState = "";

        void Start() => rb = GetComponent<Rigidbody>();

        void FixedUpdate() => PredictAndAdjust();

        void PredictAndAdjust()
        {
            Vector3 travelDir = rb.velocity.magnitude > 0.1f ? rb.velocity.normalized : transform.forward;
            Vector3 flatDir = new Vector3(travelDir.x, 0, travelDir.z).normalized;
        
            List<Vector3> currentFrameHits = new List<Vector3>();
            Vector3 origin = transform.position + Vector3.up * 2.0f;

            for (int i = 1; i <= rayCount; i++)
            {
                Vector3 rayOrigin = origin + (flatDir * (i * raySpacing));
                if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, lookAheadDistance * 5f, groundLayer))
                {
                    currentFrameHits.Add(hit.point);
                    
                    hitPointTrail.Enqueue(hit.point);
                    if (hitPointTrail.Count > maxTrailPoints) hitPointTrail.Dequeue();
                }
            }

            if (currentFrameHits.Count >= 2)
            {
                // The "Story of the Terrain": Vector from the first hit to the last hit
                slopeStartVisual = currentFrameHits[0];
                slopeEndVisual = currentFrameHits[currentFrameHits.Count - 1];
                Vector3 terrainSlopeVec = (slopeEndVisual - slopeStartVisual).normalized;

                // Angle of the terrain relative to the horizon (flatDir)
                float terrainAngle = Vector3.SignedAngle(flatDir, terrainSlopeVec, transform.right);

                // Check if the ground slope is within our "Safe To Follow" range
                if (Mathf.Abs(terrainAngle) <= maxSlopeAngle)
                {
                    UpdateState($"Following Slope: {Mathf.RoundToInt(terrainAngle)}°");
                
                    float averageHeight = 0;
                    foreach (var p in currentFrameHits) averageHeight += p.y;
                    averageHeight /= currentFrameHits.Count;

                    float targetY = averageHeight + hoverHeight;
                    float smoothedY = Mathf.Lerp(rb.position.y, targetY, Time.fixedDeltaTime * smoothSpeed);
                
                    rb.MovePosition(new Vector3(rb.position.x, smoothedY, rb.position.z));
                }
                else
                {
                    UpdateState($"Terrain Too Steep: {Mathf.RoundToInt(terrainAngle)}° (Physics Takeover)");
                }
            }
            else
            {
                UpdateState("No Ground/Airborne");
            }
        }

        private void UpdateState(string newState)
        {
            if (newState != lastState)
            {
                Debug.Log($"[HeightAdjuster] {newState}");
                lastState = newState;
            }
        }

        void OnDrawGizmos()
        {
            if (!Application.isPlaying || rb == null) return;

            // 1. Trail Dots
            Gizmos.color = Color.cyan;
            foreach (Vector3 trailPoint in hitPointTrail) Gizmos.DrawSphere(trailPoint, 0.6f);

            // 2. The Slope Angle Line (The "Story" of the terrain)
            Gizmos.color = Color.red;
            Gizmos.DrawLine(slopeStartVisual, slopeEndVisual);
            Gizmos.DrawWireSphere(slopeStartVisual, 0.3f);
            Gizmos.DrawWireSphere(slopeEndVisual, 0.3f);

            // 3. Velocity Reference Line (The Comparison)
            Gizmos.color = Color.yellow;
            Vector3 velOffset = transform.position + Vector3.up * 2f;
            Gizmos.DrawLine(velOffset, velOffset + (new Vector3(rb.velocity.x, 0, rb.velocity.z).normalized * 3f));
        }
    }
}