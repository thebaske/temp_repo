using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameSystems.ChestReward
{
    public class CoinTosser : MonoBehaviour
    {
        [SerializeField] private Rigidbody coinModel;
        private List<Rigidbody> spawnedCoins = new List<Rigidbody>();
        [SerializeField] private int amountOfCoins;
        //upwardForce min/max
        [SerializeField] private Vector2 minMaxLaunchForce;
        //cone on top of the launch force max random angle to be launched by launch force
        [SerializeField] private float launchRadius;
        [SerializeField] private float spawnInterval = 0.05f;
        [SerializeField] private Vector2 minMaxTorque;

        [Button("Toss")]
        public void StartTossing()
        {
            StartCoroutine(TossCoins());
        }

        private IEnumerator TossCoins()
        {
            for (int i = 0; i < amountOfCoins; i++)
            {
                SpawnCoin();
                yield return new WaitForSeconds(spawnInterval);
            }
        }

        private void SpawnCoin()
        {
            Rigidbody coin = Instantiate(coinModel, transform.position, Random.rotation);
            spawnedCoins.Add(coin);

            float force = Random.Range(minMaxLaunchForce.x, minMaxLaunchForce.y);
            Vector2 randomCircle = Random.insideUnitCircle * launchRadius;
            Vector3 direction = new Vector3(randomCircle.x, force, randomCircle.y).normalized;
            coin.AddForce(direction * force, ForceMode.Impulse);

            float torque = Random.Range(minMaxTorque.x, minMaxTorque.y);
            coin.AddTorque(Random.onUnitSphere * torque, ForceMode.Impulse);
        }

        private void OnDrawGizmos()
        {
            Vector3 origin = transform.position;
            Vector3 tip = origin + Vector3.up * minMaxLaunchForce.y;
            int segments = 24;

            // Draw circle at top
            for (int i = 0; i < segments; i++)
            {
                float a0 = (float)i / segments * Mathf.PI * 2f;
                float a1 = (float)(i + 1) / segments * Mathf.PI * 2f;
                Vector3 p0 = tip + new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0)) * launchRadius;
                Vector3 p1 = tip + new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1)) * launchRadius;
                Gizmos.DrawLine(p0, p1);
            }

            // Draw 4 lines from origin to circle edge
            for (int i = 0; i < 4; i++)
            {
                float angle = i * Mathf.PI * 0.5f;
                Vector3 edge = tip + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * launchRadius;
                Gizmos.DrawLine(origin, edge);
            }
        }
    }
}
