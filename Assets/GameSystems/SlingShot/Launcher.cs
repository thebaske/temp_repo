using UnityEngine;

namespace GameSystems.SlingShot
{
    public class Launcher : MonoBehaviour
    {
        [SerializeField] private Transform launchPoint;
        
        [SerializeField] private Projectile projectile;
        [SerializeField] private float forwardOffset = 3f;
        [SerializeField]private bool launched = false;
        
        public void Launch(float pullCapacity)
        {
            launched = true;
            projectile.GO(pullCapacity, launchPoint.transform.forward);
        }

        public void Reset()
        {
            projectile.Reset();
            launched = false;
        }
        public void Pulling()
        {
            if (!launched)
            {
                projectile.transform.position = launchPoint.position.WithAddZ(forwardOffset);
                projectile.transform.forward = launchPoint.forward;
                
            }
        }
    }
}
