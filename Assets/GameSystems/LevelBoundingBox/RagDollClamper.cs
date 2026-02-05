using System.Collections;
using _01_Scripts.Gameplay;
using UnityEngine;

namespace GameSystems.LevelBoundingBox
{
    public class RagDollClamper : MonoBehaviour
    {
        [SerializeField] private float maxMagnitude;
        [SerializeField] private RagdollActivator activator;
        
        public void TrackPelvis()
        {
            StartCoroutine(PelvisTracker(activator.GetPelvis()));
        }

        public Transform GetPelvis() => activator.GetPelvis();
        IEnumerator PelvisTracker(Transform root)
        {
            while ((root.transform.position - transform.position).magnitude < maxMagnitude)
            {
                yield return null;
            }

            activator.DeactivateRagdoll();
        }
    }
}
