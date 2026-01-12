using System;

using UnityEngine;

namespace BasicCore.Helpers
{
    public class SimpleFollower : MonoBehaviour
    {
        [SerializeField] private Transform target;
        
        [SerializeField] private float smoothFollow = 3f;

        public void InjectTarget(Transform t)
        {
            target = t;
        }
        private void FixedUpdate()
        {
            if (target != null)
            {
                Follow();
            }
        }

        private void Follow()
        {
            transform.position = Vector3.Lerp(transform.position, target.position, Time.deltaTime * smoothFollow);
            transform.rotation = Quaternion.identity;
        }
    }
}
