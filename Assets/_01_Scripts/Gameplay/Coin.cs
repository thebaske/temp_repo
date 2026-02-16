using System;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Coin : MonoBehaviour
    {
        [Header("References")] 
        [SerializeField] private MeshRenderer meshRenderer;
        [Header("Settings")]
        [SerializeField] private int moneyAmountToAdd;
        public float rotationSpeed = 9f;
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

        private void OnTriggerEnter(Collider other)
        {
            if (_collected) return;

            _collected = true;
            Bank.Instance.AddMoney(moneyAmountToAdd);
            CoinPickupDisplay.Instance.ShowCoin(moneyAmountToAdd);
            HapticCaller.Instance.PlayLightHaptic();
            
            CoinSave.Instance.MarkCollected(transform.name);
            
            GameManager.Instance.CurrencyCollectedOnRun(Bank.Currency.Money, moneyAmountToAdd);
            
            gameObject.SetActive(false);
        }
        
        public MeshRenderer GetMeshRenderer() => meshRenderer;
    }
}