using System;
using UnityEngine;

namespace GameSystems.SlingShot
{
    public class SlingShotAnchor : MonoBehaviour
    {
        public Transform AttachmentPoint => attachmentPoint;
        [SerializeField] private Transform attachmentPoint;

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawCube(attachmentPoint.position, new Vector3(1.5f, 12f, 1.5f));
        }
    }
}
