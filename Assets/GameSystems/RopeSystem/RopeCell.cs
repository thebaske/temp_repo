using UnityEngine;

namespace GameSystems.RopeSystem
{
    /// <summary>
    /// Represents a single cell/segment of the rope.
    /// Contains logic to be "retracted" or "extended" by lerping its joint distance and anchor.
    /// </summary>
    public class RopeCell : MonoBehaviour
    {
        // The default maxDistance of the spring, stored on Awake
        private float _defaultMaxDistance;

        // The default anchor position of the spring, stored on Awake
        private Vector3 _defaultAnchor;


        [Header("Lerp Targets")] [Tooltip("The current distance the spring joint is lerping towards.")] [SerializeField]
        private float targetDistance;

        [Tooltip("The current anchor position the spring joint is lerping towards.")] [SerializeField]
        private Vector3 targetAnchor;

        [Header("Current Values")] [Tooltip("The current, lerped distance of the spring joint.")] [SerializeField]
        private float usableDistance;

        [Tooltip("The current, lerped anchor position of the spring joint.")] [SerializeField]
        private Vector3 usableAnchor;


        [Tooltip("How fast the joint lerps to its target distance.")] [SerializeField]
        private float retractionSpeed = 2f;

        void Awake()
        {
            // Add a fallback in case maxDistance is 0 in the prefab
            if (_defaultMaxDistance < 0.01f)
            {
                _defaultMaxDistance = 1.0f;
                Debug.LogWarning($"RopeCell {name} has maxDistance of 0. Defaulting to 1.0.");
            }

            // Initialize distances and anchors
            targetDistance = _defaultMaxDistance;
            usableDistance = _defaultMaxDistance;
            targetAnchor = _defaultAnchor;
            usableAnchor = _defaultAnchor;
        }

        public bool raycast = true;

        public void UseRaycast(bool value)
        {
            raycast = value;
        }
        private void LateUpdate()
        {
            if (raycast)
            {
                Worker();
            }
        }

        public float GetSegment => usableDistance;

        /// <summary>
        /// Lerps the joint's usable distance and anchor to their target values each frame.
        /// </summary>
        private static readonly RaycastHit[] _rayHits = new RaycastHit[8];

        [SerializeField] private float groundOffset = 2f;

        // You need to define this radius as a field in your class
// private float _sphereRadius = 0.5f; 
// private float groundOffset = 0.1f; // Assuming this is also a field

        void Worker()
        {
            // 1. Define the sphere's starting point and direction
            Vector3 origin = transform.position + Vector3.up * 0.1f;
            Vector3 direction = Vector3.down;

            // 2. Define the sphere's radius (you'll need to set this value)
            float _sphereRadius = 0.5f; // Example radius, adjust as needed

            // 3. Perform the SphereCastNonAlloc
            // The parameters are: origin, radius, direction, array to store hits, max distance, layer mask, interaction
            int hitCount = Physics.SphereCastNonAlloc(
                origin,
                _sphereRadius,
                direction,
                _rayHits,
                35f,
                ~0,
                QueryTriggerInteraction.Ignore
            );

            if (hitCount == 0)
                return;

            // ... (Rest of the logic remains the same to find the highest point)
            float bestY = float.NegativeInfinity;
            bool found = false;

            for (int i = 0; i < hitCount; i++)
            {
                var hit = _rayHits[i];
                if (hit.collider == null)
                    continue;

                // ⬇️ Ignore self (object and its children)
                // Note: SphereCastNonAlloc uses the *distance* to the hit point, 
                // which might be slightly different than a regular Raycast.
                if (hit.collider.transform == transform || hit.collider.transform.IsChildOf(transform) ||
                    hit.collider.transform.IsChildOf(transform.parent))
                    continue;

                // The hit.point is the point on the collider hit by the sphere sweep,
                // which is still generally correct for finding the floor level.
                float y = hit.point.y;

                if (y > bestY)
                {
                    bestY = y;
                    found = true;
                }
            }

            if (!found)
                return;

            Vector3 p = transform.position;
            // Note: The hit.point.y is where the *surface* of the sphere hit the collider.
            // The offset might need adjustment depending on how _sphereRadius affects your desired final position.
            p.y = bestY + groundOffset;
            transform.position = p;
        }
    }
}