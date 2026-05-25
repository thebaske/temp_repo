using System;
using BasicCore.Helpers.TrackValue;
using BasicTools;
using BasicTools.InjectorMaster;
using Sirenix.OdinInspector;

using UnityEngine;

namespace _01_Scripts.Gameplay
{
    [DefaultExecutionOrder(-100)]
    public class GroundRaycaster : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float groundCriteria;
        [SerializeField] private LayerMask currentLayer;
        [SerializeField] private LayerMask waterLayer, groundLayer, airLayer;
        [SerializeField] private LayerMask groundedLayerCheck;
        [Header("Slope settings")]
        [Tooltip("Slope detection distance")]
        public float slopeDetectionDistance = 3f;
        
        // Private
        [ShowInInspector, ReadOnly] private bool _grounded;
        [ShowInInspector, ReadOnly] private float _groundDistance;
        private float _currentSlopeAngle;
        private Projectile _projectile;
        private const float RaycastSphereRadius = 0.6f;

        // Public
        public bool IsGrounded => _grounded;
        public float GroundDistance => _groundDistance;
        public LayerMask CurrentLayer => currentLayer;
        public float GetSlopeAngle => _currentSlopeAngle;
        public SurfaceTypes Surface { get; private set; }
        
        // Events
        public Action<SurfaceTypes> OnSurfaceChanged;

        private void Awake()
        {
            InjectorMaster.CreateDependency(this);
        }

        private void Start()
        {
            InjectorMaster.GetDependency<Projectile>(InjectProjectile);
        }

        private void InjectProjectile(Projectile projectile)
        {
            _projectile = projectile;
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
        
        private void GroundChecker()
        {
            if (Physics.SphereCast(transform.position, RaycastSphereRadius, Vector3.down, out RaycastHit hitINfo, Mathf.Infinity, groundedLayerCheck, QueryTriggerInteraction.Ignore))
            {
                _groundDistance = transform.position.y - hitINfo.point.y;
                if (_groundDistance >= groundCriteria)
                {
                    _grounded = false;
                    currentLayer = airLayer;
                }
                else
                {
                    
                    _grounded = true;
                    currentLayer = BTools.GetLayerMask(hitINfo.transform.gameObject.layer);
                    TrackValue.TrackDynamic("HItGround", hitINfo.transform.gameObject.name + "| lyr: " + currentLayer);
                }
            }
            else
            {
                _grounded = false;
                currentLayer = airLayer;
            }
        }
        
        /// <summary>
        /// Calculates the slope angle based on terrain ahead
        /// </summary>
        private void CalculateSlope()
        {
            if (!IsGrounded) 
            {
                _currentSlopeAngle = 0f;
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
                _currentSlopeAngle = Vector3.SignedAngle(flatDir, slopeVec, transform.right);
            }
            else
            {
                _currentSlopeAngle = 0f;
            }
        }
        
        private float gizmoMaxDistance = 10f;
        
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;

            Vector3 origin = transform.position;
            Vector3 direction = Vector3.down;

            // Draw start sphere
            Gizmos.DrawWireSphere(origin, RaycastSphereRadius);

            // Draw cast line (limited distance for editor clarity)
            Gizmos.DrawLine(origin, origin + direction * gizmoMaxDistance);

            // Draw end sphere (visualizing sweep volume)
            Gizmos.DrawWireSphere(origin + direction * gizmoMaxDistance, RaycastSphereRadius);

            // Visualize groundCriteria threshold
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(origin, origin - Vector3.up * groundCriteria);

            // If playing, draw hit info
            if (Application.isPlaying)
            {
                if (Physics.SphereCast(origin, RaycastSphereRadius, direction, out RaycastHit hit, gizmoMaxDistance))
                {
                    Gizmos.color = Color.green;
                    Gizmos.DrawSphere(hit.point, 0.1f);
                    Gizmos.DrawLine(origin, hit.point);
                }
            }
        }
    }
}
