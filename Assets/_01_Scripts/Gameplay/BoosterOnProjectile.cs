using System;
using System.Collections;
using _01_Scripts.Managers;
using BasicTools;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class BoosterOnProjectile : MonoBehaviour
    {
        private BoosterUpgrade _boosterUpgrade;
        private UpgradeModel _upgradeModel;

        private void Start()
        {
            _upgradeModel = GetComponent<UpgradeModel>();
            _boosterUpgrade = (BoosterUpgrade)UpgradesFetcher.Instance.FetchUpgrade(UpgradeTypes.Booster);
            _boosterUpgrade.UsingBoosterEvent += UsingBoosterEvent;
        }

        private void OnDisable()
        {
            _boosterUpgrade.UsingBoosterEvent -= UsingBoosterEvent;
        }

        private void UsingBoosterEvent(bool state)
        {
            if (_upgradeModel.IsModelActive)
                UseBooster(state);
        }
        
        private void UseBooster(bool state)
        {
            if (state)
            {
            }
            else
            {
                BoosterUsed();
            }
        }

        private void BoosterUsed()
        {
            _upgradeModel.OnCrashed();
            
            Projectile projectile = Projectile.Instance;
            
            if (_upgradeModel.TryGetRigidBodiesToActivate(out Rigidbody[] bodies))
            {
                for (int i = 0; i < bodies.Length; i++)
                {
                    bodies[i].velocity = (projectile.transform.right + projectile.ProjectileVelocity + Vector3.up);
                }
                
               // StartCoroutine(ReduceTheBoosterBodiesSize(bodies));
            }
        }
        
        private IEnumerator ReduceTheBoosterBodiesSize(Rigidbody[] rigidbodies)
        {
            float counter = 0.7f;
            yield return new WaitForSeconds(0.9f);
            while (counter >= 0f)
            {
                float remapped = BTools.RemapValues(0.7f, 0f, 0f, 1f, counter);
                for (int r = 0; r < rigidbodies.Length; r++)
                {
                    rigidbodies[r].transform.localScale =
                        Vector3.Lerp(rigidbodies[r].transform.localScale, Vector3.zero, counter);
                }

                counter -= Time.deltaTime;
                yield return null;
            }
        }
    }
}
