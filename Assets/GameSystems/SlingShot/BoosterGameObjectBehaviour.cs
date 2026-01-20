using System;
using System.Collections;
using _01_Scripts.Gameplay;
using BasicTools;
using UnityEngine;
using Random = UnityEngine.Random;

namespace GameSystems.SlingShot
{
    public class BoosterGameObjectBehaviour : MonoBehaviour
    {
        [SerializeField] private UpgradeModel[] allUpgrades;
        [SerializeField] private int activeBoosterIndex = 0;
        [SerializeField] private Projectile projectile;
        [SerializeField] private BoosterUpgrade boosterUpgrade;
        private void OnEnable()
        {
            StartCoroutine(AwaitInitialization());
        }

        private bool ModelsInitialized()
        {
            for (int i = 0; i < allUpgrades.Length; i++)
            {
                if (!allUpgrades[i].IsInitialized)
                {
                    return false;
                }
            }

            return true;
        }
        IEnumerator AwaitInitialization()
        {
            
            while (!ModelsInitialized())
            {
                yield return null;
            }
            allUpgrades = GetComponentsInChildren<UpgradeModel>();
            if (allUpgrades != null && allUpgrades.Length > 0)
            {
                Initialize();
            }
        }
        void DisableBoosters()
        {
            allUpgrades[activeBoosterIndex].ActivateModel(false);
        }

        void EnableBooster()
        {
            allUpgrades[activeBoosterIndex].ActivateModel(true);
        }

        private void BoosterUsed()
        {
            allUpgrades[activeBoosterIndex].OnCrashed();
            if (allUpgrades[activeBoosterIndex].TryGetRigidBodiesToActivate(out Rigidbody[] bodies))
            {
                for (int i = 0; i < bodies.Length; i++)
                {
                    bodies[i].velocity = (projectile.transform.right + projectile.ProjectileVelocity + Vector3.up);
                }

               // StartCoroutine(ReduceTheBoosterBodiesSize(bodies));
            }
        }

        IEnumerator ReduceTheBoosterBodiesSize(Rigidbody[] rigidbodies)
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
        private void UseBooster()
        {
            if (boosterUpgrade.UsingBooster)
            {
                if (!allUpgrades[activeBoosterIndex].IsModelActive)
                {
                    EnableBooster();
                }
            }
            else
            {
                BoosterUsed();
            }
        }

        private void OnDisable()
        {
            boosterUpgrade.UsingBoosterEvent -= UseBooster;
        }

        private void Initialize()
        {
            for (int i = 0; i < allUpgrades.Length; i++)
            {
                if (allUpgrades[i].IsModelActive)
                {
                    activeBoosterIndex = i;
                }
            }

            boosterUpgrade.UsingBoosterEvent += UseBooster;
            DisableBoosters();
        }
    }
}
