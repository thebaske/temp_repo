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
        [SerializeField] private float rotationSpeed = 9f;
        [SerializeField] private float collectToPlayerDuration;
        [SerializeField] private Ease collectToPlayerEase;
        
        private bool _collected;
        
        private bool _isRendererEnabled;
        
        private GameObject _visual;

        public bool HasVisual => _visual != null;
        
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

        public void CollectToPlayer(Transform player)
        {
            IsBeingCollected = true;
            
            Vector3 startPos = transform.position;

            DOVirtual.Float(0f, 1f, collectToPlayerDuration, t =>
                {
                    transform.position = Vector3.Lerp(startPos, player.position, t);
                })
                .SetEase(collectToPlayerEase)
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
            
            SoundManager.Instance.PlayCoinCollectSfx();
            GlobalParticlePlayer.Instance.PlayCoinCollectParticle(transform.position);
            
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
        
        public void SetVisual(GameObject visual)
        {
            _visual = visual;
        }

        public GameObject GetVisual()
        {
            return _visual;
        }

        public void ClearVisual()
        {
            _visual = null;
        }
    }
}