using System.Collections;
using _01_Scripts.Gameplay;
using _01_Scripts.Managers;
using BasicCore.BasicTools.DataCenter;
using BasicCore.Helpers.TrackValue;
using UnityEngine;

namespace GameSystems.SlingShot
{
    public class Launcher : MonoBehaviour
    {
        [SerializeField] private Transform launchPoint;
        
        [SerializeField] private Projectile projectile;
        [SerializeField] private float forwardOffset = 3f;
        [SerializeField]private bool launched = false;
        [SerializeField] private DataCenter dc;

        IEnumerator Start()
        {
            while (GameManager.Instance == null)
            {
                yield return null;
            }

            yield return new WaitForSeconds(1f);
            dc.SetIntResource(DataValueTypes.Attempts, GameManager.Instance.Attempts);
            TrackValue.TrackDynamic("Attempts", GameManager.Instance.Attempts.ToString());
        }
        public void Launch(float pullCapacity, Vector3 direction, float launchPower)
        {
            launched = true;
            direction = direction.WithAddY(2f);
            Debug.DrawRay(transform.position, direction * 50, Color.black, 10f);
            //projectile.GO(pullCapacity, launchPoint.transform.forward);
            projectile.LaunchProjectile(pullCapacity * launchPower * direction.normalized );
            if (GameManager.Instance != null)
            {
                GameManager.Instance.Attempts++;
                dc.SetIntResource(DataValueTypes.Attempts, GameManager.Instance.Attempts);
            }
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
            }
        }
    }
}
