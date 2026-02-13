using System;
using System.Collections;
using _01_Scripts.Gameplay;
using BasicTools;
using UnityEngine;

namespace GameSystems.LevelBoundingBox
{
    public class LevelLimitsChecker : MonoBehaviour
    {
        [SerializeField] private LayerMask layerToHit;
        [SerializeField] private bool levelLegal;
        [SerializeField] private Vector3 lastKnownLegalLocation;
        [SerializeField] private bool drawGizmos;
        [SerializeField] private Projectile projectile;
        [SerializeField] bool crashed = false;
        [SerializeField] private RagdollActivator pelvis;
        private void FixedUpdate()
        {
            RaycastHit[] allHit = new RaycastHit[30];
            int hitCount = Physics.RaycastNonAlloc(transform.position, Vector3.down, allHit, Mathf.Infinity, layerToHit,
                QueryTriggerInteraction.Ignore);
            levelLegal = hitCount > 0;
            if (levelLegal)
            {
                for (int i = 0; i < hitCount; i++)
                {
                    if (BTools.IsInLayerMask(allHit[i].transform.gameObject.layer, layerToHit))
                    {
                        lastKnownLegalLocation = allHit[i].point;
                    }
                }
            }
            else
            {
                
                if (!projectile.HasCrashed)
                {
                    projectile.Crash();
                    if (!crashed)
                    {
                        StartCoroutine(TrackPelvis());
                    }
                    crashed = true;
                }
            }

            if (projectile.HasCrashed)
            {
                if (!crashed)
                {
                    StartCoroutine(TrackPelvis());
                }
                crashed = true;
            }
        }

        IEnumerator TrackPelvis()
        {
            float timer = 2f;
            while (timer > 0f )
            {
                timer -= Time.deltaTime;
                if (lastKnownLegalLocation.y - pelvis.GetPelvis().transform.position.y > 130f)
                {
                    pelvis.DeactivateRagdoll();
                    pelvis.transform.position = lastKnownLegalLocation;
                    yield break;
                }
                yield return null;

            }
            RaycastHit[] allHit = new RaycastHit[30];
            int hitCount = Physics.RaycastNonAlloc(pelvis.transform.position.WithAddY(5f), Vector3.down, allHit, Mathf.Infinity, layerToHit,
                QueryTriggerInteraction.Ignore);
            levelLegal = hitCount > 0;
            if (!levelLegal)
            {
                pelvis.DeactivateRagdoll();
                pelvis.transform.position = lastKnownLegalLocation.WithAddY(6f);    
            }
            
        }
        private void OnDrawGizmos()
        {
            if (drawGizmos)
            {
                Gizmos.color = Color.black;
                Gizmos.DrawCube(lastKnownLegalLocation, new Vector3(2, 200, 2));
            }
        }
    }
}
