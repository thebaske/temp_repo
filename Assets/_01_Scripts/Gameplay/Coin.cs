using System;
using _01_Scripts.Managers;
using BasicTools.InjectorMaster;
using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Coin : MonoBehaviour
    {
        [Header("References")] 
        [SerializeField] private MeshRenderer meshRenderer;
        [SerializeField] private GameObject childrenHolder;
        [Header("Settings")]
        [SerializeField] private int moneyAmountToAdd;
        public float rotationSpeed = 9f;
        private bool _collected;
        
        private bool _isRendererEnabled;
        
        public bool IsBeingCollected { get; private set; }

        private void Awake()
        {
            _isRendererEnabled = true;
        }

        private void Start()
        {
            if (CoinSave.Instance.IsCollected(transform.name))
            {
                gameObject.SetActive(false);
            }
            else
            {
                InjectorMaster.GetDependency<CoinDriver>(InjectCoinDriver);
            }
        }

        private void InjectCoinDriver(CoinDriver coinDriver)
        {
            coinDriver.InjectCoin(this);
        }

        public void RotateDriver(float deltaTime)
        {
            transform.Rotate(Vector3.up, rotationSpeed * deltaTime);
        }

        public void CollectToPlayer(Transform player, float duration)
        {
            IsBeingCollected = true;
            
            Vector3 startPos = transform.position;

            DOVirtual.Float(0f, 1f, duration, t =>
                {
                    transform.position = Vector3.Lerp(startPos, player.position, t);
                })
                .SetEase(Ease.Linear)
                .OnComplete(OnCollected);
        }
        
        private void OnCollected()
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

        public void EnableRenderer(bool state)
        {
            if (state && !_isRendererEnabled)
            {
                meshRenderer.enabled = true;
                childrenHolder.SetActive(true);
            }
            else if (!state && _isRendererEnabled)
            {
                meshRenderer.enabled = false;
                childrenHolder.SetActive(false);
            }
            
            _isRendererEnabled = state;
        }
    }
}