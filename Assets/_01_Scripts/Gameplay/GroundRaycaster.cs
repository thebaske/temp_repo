using System;
using BasicCore.Helpers.TrackValue;
using BasicTools;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    [DefaultExecutionOrder(-100)]
    public class GroundRaycaster : MonoBehaviour
    {
        [SerializeField] private bool grounded;
        [SerializeField] private float groundDistance;
        [SerializeField] private float groundCriteria;
        
        [SerializeField] private LayerMask currentLayer;
        [SerializeField] private LayerMask waterLayer, groundLayer, airLayer;
        [SerializeField] private float groundOffset = 2f;
        public bool IsGrounded => grounded;
        public float GroundDistance => groundDistance;
        public SurfaceTypes Surface { get; private set; }
        public LayerMask CurrentLayer => currentLayer;
        
        public Action<SurfaceTypes> OnSurfaceChanged;
        
        private Projectile _projectile;
        [Header("Slope settings")]
        [Tooltip("Slope detection distance")]
        public float slopeDetectionDistance = 3f;
        private float currentSlopeAngle;
        public float GetSlopeAngle => currentSlopeAngle;
        private void Start()
        {
            _projectile = Projectile.Instance;
        }

        private void FixedUpdate()
        {
            if (_projectile.IsLaunched)
            {
                GroundChecker();
                ChangeSurface();
                CalculateSlope();
            }
        }
        private void ChangeSurface()
        {
            if ((currentLayer.value & groundLayer.value) != 0)
            {
                if (Surface != SurfaceTypes.Sand)
                {
                    Surface = SurfaceTypes.Sand;
                    OnSurfaceChanged?.Invoke(Surface);
                }
            }
            else if (currentLayer == waterLayer)
            {
                if (Surface != SurfaceTypes.Water)
                {
                    Surface = SurfaceTypes.Water;
                    OnSurfaceChanged?.Invoke(Surface);
                }
            }
            else
            {
                if (Surface != SurfaceTypes.Air)
                {
                    Surface = SurfaceTypes.Air;
                    OnSurfaceChanged?.Invoke(Surface);
                }
            }
        }
        
        private bool GroundChecker()
        {
            if (Physics.SphereCast(transform.position + new Vector3(0f, groundOffset, 0f), 0.6f, Vector3.down,out RaycastHit hitINfo, Mathf.Infinity))
            {
                groundDistance = transform.position.y - hitINfo.point.y;
                if (groundDistance >= groundCriteria)
                {
                    grounded = false;
                    currentLayer = airLayer;
                }
                else
                {
                    grounded = true;
                    currentLayer = BTools.GetLayerMask(hitINfo.transform.gameObject.layer);
                }
            }
            else
            {
                grounded = false;
                currentLayer = airLayer;
            }
            return grounded;
        }
        /// <summary>
        /// Calculates the slope angle based on terrain ahead
        /// </summary>
        private void CalculateSlope()
        {
            if (!IsGrounded) 
            {
                currentSlopeAngle = 0f;
                return;
            }
            Vector3 flatDir = new Vector3(_projectile.ProjectileVelocity.x, 0, _projectile.ProjectileVelocity.z).normalized;
            Vector3 aheadPoint = transform.position + flatDir * slopeDetectionDistance;
            
            RaycastHit currentHit, aheadHit;
            bool currentGrounded = Physics.Raycast(transform.position + Vector3.up, Vector3.down, out currentHit, 5f, groundLayer | waterLayer);
            bool aheadGrounded = Physics.Raycast(aheadPoint + Vector3.up, Vector3.down, out aheadHit, 5f, groundLayer | waterLayer);
            
            if (currentGrounded && aheadGrounded)
            {
                Vector3 slopeVec = (aheadHit.point - currentHit.point).normalized;
                currentSlopeAngle = Vector3.SignedAngle(flatDir, slopeVec, transform.right);
            }
            else
            {
                currentSlopeAngle = 0f;
            }
        }
    }
}
