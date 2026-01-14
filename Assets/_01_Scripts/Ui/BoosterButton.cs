using System;
using _01_Scripts.Gameplay;
using UnityEngine;

namespace _01_Scripts.Ui
{
    public class BoosterButton : MonoBehaviour
    {
        [SerializeField] private GameObject buttonHolder;
        [SerializeField] private BoosterUpgrade boosterUpgrade;
        
        private void Awake()
        {
            buttonHolder.SetActive(false);
        }

        private void Start()
        {
            Projectile.Instance.OnLaunched += OnLaunched;
        }

        private void OnDisable()
        {
            Projectile.Instance.OnLaunched -= OnLaunched;
        }

        private void OnLaunched()
        {
            buttonHolder.SetActive(true);
        }

        public void Use()
        {
            boosterUpgrade.Use();
            buttonHolder.SetActive(false);
        }
    }
}
