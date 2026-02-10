using System;
using _01_Scripts.Managers;
using BasicTools;
using BasicTools.InjectorMaster;
using Sirenix.OdinInspector;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace _01_Scripts.Gameplay
{
    public class Coin : MonoBehaviour
    {
        [SerializeField] private int moneyAmountToAdd;
        public float rotationSpeed = 9f;
        private Projectile player;
        private bool _collected;
        
        [SerializeField, ReadOnly]
        private string coinId;
        
        public string CoinId => coinId;

        private void Awake()
        {
            // Safety check (runtime only)
            if (string.IsNullOrEmpty(coinId))
                GenerateId();
        }
        
#if UNITY_EDITOR
        private void OnValidate()
        {
            // Ensures copied coins get a new ID in editor
            if (string.IsNullOrEmpty(CoinId))
                GenerateId();
        }
#endif
        
        private void GenerateId()
        {
            coinId = System.Guid.NewGuid().ToString();
        }
        
        private void Start()
        {
            if (CoinSave.Instance.IsCollected($"Coin_{coinId}"))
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

        private void OnTriggerEnter(Collider other)
        {
            if (_collected) return;

            _collected = true;
            Bank.Instance.AddMoney(moneyAmountToAdd);
            CoinPickupDisplay.Instance.Show(moneyAmountToAdd);
            HapticCaller.Instance.PlayLightHaptic();
            CoinSave.Instance.MarkCollected($"Coin_{coinId}");
            gameObject.SetActive(false);
        }
    }
}