using System;
using _01_Scripts.Managers;
using BasicTools;
using BasicTools.InjectorMaster;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Coin : MonoBehaviour
    {
        [SerializeField] private int moneyAmountToAdd;
        public float rotationSpeed = 9f;
        private Projectile player;
        private bool _collected;

        private void Start()
        {
            if (CoinSave.Instance.IsCollected(transform.name))
                gameObject.SetActive(false);

            InjectorMaster.GetDependency<CoinDriver>(InjectCoinDriver);
        }

        private void InjectCoinDriver(CoinDriver obj)
        {
            obj.InjectCoin(this);
            
        }

        public void RotateDriver(float deltaTime)
        {
            transform.Rotate(Vector3.up, rotationSpeed * deltaTime);
        }
        // private void LateUpdate()
        // {
        //     if (player != null && player.ProjectileVelocity.magnitude > 1)
        //     {
        //         float distance = Vector3.Distance(player.transform.position, transform.position);
        //         if (distance < 1500)
        //         {
        //             mRenderer.enabled = true;
        //         }
        //         else
        //         {
        //             mRenderer.enabled = false;
        //         }
        //         if (distance < minMaxDistance.y)
        //         {
        //             
        //             float remapped = BTools.RemapValues(minMaxDistance.x, minMaxDistance.y, 0f, 1f,
        //                 Mathf.Clamp(distance, minMaxDistance.x, minMaxDistance.y));
        //             transform.localScale = Vector3.Lerp(minScale,maxScale, remapped);
        //             if (distance <= autoPickupDistance)
        //             {
        //                 transform.position =
        //                     Vector3.Lerp(transform.position, player.transform.position, 12 * Time.deltaTime);
        //             }
        //         }
        //         
        //
        //         if (player.transform.position.z > transform.position.z)
        //         {
        //             gameObject.SetActive(false);
        //         }
        //         
        //     }
        // }

        private void OnTriggerEnter(Collider other)
        {
            if (_collected) return;

            _collected = true;
            Bank.Instance.AddMoney(moneyAmountToAdd);
            CoinPickupDisplay.Instance.Show(moneyAmountToAdd);
            HapticCaller.Instance.PlayLightHaptic();
            CoinSave.Instance.MarkCollected(transform.name);
            gameObject.SetActive(false);
        }
    }
}