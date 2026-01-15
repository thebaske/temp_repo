using _01_Scripts.Gameplay;
using UnityEngine;

namespace GameSystems.SlingShot
{
    public class Launcher : MonoBehaviour
    {
        [SerializeField] private Transform launchPoint;
        
        [SerializeField] private Projectile projectile;
        [SerializeField] private float forwardOffset = 3f;
        [SerializeField]private bool launched = false;
        
        public void Launch(float pullCapacity, Vector3 direction, float launchPower)
        {
            launched = true;
            Debug.DrawRay(transform.position, direction * 50, Color.black, 10f);
            //projectile.GO(pullCapacity, launchPoint.transform.forward);
            projectile.LaunchProjectile(pullCapacity * launchPower * direction.normalized);
        }

        public void Reset()
        {
            //projectile.Reset();
            launched = false;
        }
        public void Pulling(Vector3 direction)
        {
            if (!launched)
            {
                launchPoint.forward = direction;
                projectile.transform.position = launchPoint.position.WithAddZ(forwardOffset);
                projectile.transform.forward = launchPoint.forward;
                
            }
        }
    }
}
