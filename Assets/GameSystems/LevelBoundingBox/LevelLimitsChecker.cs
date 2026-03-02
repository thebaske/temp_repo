using System;
using System.Collections;
using _01_Scripts.Gameplay;
using BasicTools;
using UnityEngine;

namespace GameSystems.LevelBoundingBox
{
    public class LevelLimitsChecker : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private LayerMask layerToHit;
        [SerializeField] private Projectile projectile;
        [SerializeField] private RagdollActivator pelvis;
        
        [Header("Settings")]
        [SerializeField] private bool drawGizmos;
        
        // Private
        private bool _crashed;
        private bool _isLevelLegal;
        private Vector3 _lastKnownLegalLocation;
        
        private void FixedUpdate()
        {
            RaycastHit[] allHit = new RaycastHit[30];
            int hitCount = Physics.RaycastNonAlloc(transform.position, Vector3.down, allHit, Mathf.Infinity, layerToHit,
                QueryTriggerInteraction.Ignore);
            
            _isLevelLegal = hitCount > 0;
            
            if (_isLevelLegal)
            {
                for (int i = 0; i < hitCount; i++)
                {
                    if (BTools.IsInLayerMask(allHit[i].transform.gameObject.layer, layerToHit))
                    {
                        _lastKnownLegalLocation = allHit[i].point;
                    }
                }
            }
            else
            {
                
                if (!projectile.HasCrashed)
                {
                    projectile.Crash();
                    if (!_crashed)
                    {
                        StartCoroutine(TrackPelvis());
                    }
                    _crashed = true;
                }
            }

            if (projectile.HasCrashed)
            {
                if (!_crashed)
                {
                    StartCoroutine(TrackPelvis());
                }
                _crashed = true;
            }
        }

        private IEnumerator TrackPelvis()
        {
            float timer = 2f;
            while (timer > 0f )
            {
                timer -= Time.deltaTime;
                if (_lastKnownLegalLocation.y - pelvis.GetPelvis().transform.position.y > 130f)
                {
                    pelvis.DeactivateRagdoll();
                    pelvis.transform.position = _lastKnownLegalLocation;
                    yield break;
                }
                yield return null;

            }
            RaycastHit[] allHit = new RaycastHit[30];
            int hitCount = Physics.RaycastNonAlloc(pelvis.transform.position.WithAddY(5f), Vector3.down, allHit, Mathf.Infinity, layerToHit,
                QueryTriggerInteraction.Ignore);
            _isLevelLegal = hitCount > 0;
            if (!_isLevelLegal)
            {
                pelvis.DeactivateRagdoll();
                pelvis.transform.position = _lastKnownLegalLocation.WithAddY(6f);    
            }
        }
        
        private void OnDrawGizmos()
        {
            if (drawGizmos)
            {
                Gizmos.color = Color.black;
                Gizmos.DrawCube(_lastKnownLegalLocation, new Vector3(2, 200, 2));
            }
        }
    }
}
