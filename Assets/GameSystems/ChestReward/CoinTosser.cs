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
        //upwardForce
        [SerializeField] private float launchForce;
        //cone on top of the launch force max random angle to be launched by launch force
        [SerializeField] private float launchRadius;
        [SerializeField] private float spawnInterval = 0.05f;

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

            Vector2 randomCircle = Random.insideUnitCircle * launchRadius;
            Vector3 direction = new Vector3(randomCircle.x, launchForce, randomCircle.y).normalized;
            coin.AddForce(direction * launchForce, ForceMode.Impulse);
        }

        private void OnDrawGizmos()
        {
            Gizmos.DrawLine(transform.position, transform.position + Vector3.up * launchForce);
            Gizmos.DrawWireSphere(transform.position + (Vector3.up * launchForce), launchRadius);
        }
    }
}
