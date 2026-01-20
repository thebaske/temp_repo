using System;
using UnityEngine;

namespace GameSystems.LevelBoundingBox
{
    public class LevelLimitsChecker : MonoBehaviour
    {
        [SerializeField] private LayerMask layerToHit;
        [SerializeField] private bool levelLegal;
        private void FixedUpdate()
        {
            RaycastHit[] allHit = new RaycastHit[30];
            int hitCount = Physics.RaycastNonAlloc(transform.position, Vector3.down, allHit, Mathf.Infinity, layerToHit,
                QueryTriggerInteraction.Ignore);
            levelLegal = hitCount > 0;
        }
    }
}
