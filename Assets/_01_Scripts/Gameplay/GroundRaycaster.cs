using BasicTools;
using MK.Toon;
using Unity.PlasticSCM.Editor.WebApi;
using UnityEngine;
using UnityEngine.Serialization;


namespace _01_Scripts.Gameplay
{
    public class GroundRaycaster : MonoBehaviour
    {
        [SerializeField] private bool grounded;
        [SerializeField] private float groundDistance;
        [SerializeField] private float groundCriteria;
        
        [SerializeField] private LayerMask currentLayer;
        [SerializeField] private LayerMask environmentLayer, waterLayer, groundLayer, airLayer;
        [SerializeField] private float groundOffset = 2f;
        public bool IsGrounded => grounded;
        public float GroundDistance => groundDistance;
        public SurfaceTypes surface { get; private set; }
        public LayerMask CurrentLayer => currentLayer;
        [SerializeField] private Projectile projectile;
       

        private void FixedUpdate()
        {
            if (projectile.IsLaunched)
            {
                GroundChecker();
                ChangeSurface();
            }
        }
        private void ChangeSurface()
        {
            if (currentLayer == groundLayer)
            {
                surface = SurfaceTypes.Sand;
            }
            else if (currentLayer == waterLayer)
            {
                surface = SurfaceTypes.Water;
            }
            else
            {
                surface = SurfaceTypes.Air;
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
    }
}
