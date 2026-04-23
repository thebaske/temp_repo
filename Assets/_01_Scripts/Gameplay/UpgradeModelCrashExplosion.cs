using System;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _01_Scripts.Gameplay
{
    public class UpgradeModelCrashExplosion : MonoBehaviour
    {
        [Header("Settings")] 
        [SerializeField] private Transform explosionCenter;
        [SerializeField] private float explosionForce;
        [SerializeField] private float explosionRadius;
        [SerializeField] private Vector3 explosionDirection;
        [SerializeField] private float torqueRandomMin;
        [SerializeField] private float torqueRandomMax;
        [SerializeField] private bool spawnBrakeParticle;
        [SerializeField, ShowIf("spawnBrakeParticle")] private GameObject brakeParticlePrefab;

        public void Explode(UpgradeModel upgradeModel)
        {
            foreach (Rigidbody rb in upgradeModel.GetRigidbodiesToActivate())
            {
                rb.AddExplosionForce(explosionForce, explosionCenter.position + explosionDirection.normalized, explosionRadius);
                rb.AddTorque(Random.insideUnitSphere * Random.Range(torqueRandomMin, torqueRandomMax));
            }
            
            if (spawnBrakeParticle)
            {
                Instantiate(brakeParticlePrefab, transform.position, Quaternion.identity);
            }
        }
    }
}
