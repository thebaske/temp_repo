using System;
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
        [SerializeField] private RagDollClamper ragdollClamper;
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
                if (projectile.HasCrashed)
                {
                    crashed = true;
                    projectile.Crash();
                    ragdollClamper.TrackPelvis();
                }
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
