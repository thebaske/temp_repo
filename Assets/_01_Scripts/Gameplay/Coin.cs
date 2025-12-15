using System;
using _01_Scripts.GameDataSystemScripts;
using _01_Scripts.Managers;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Coin : MonoBehaviour
    {
        [SerializeField] private int moneyAmountToAdd;

        private bool _collected;
        
        private void OnTriggerEnter(Collider other)
        {
            if (_collected) return;
            
            _collected = true;
            Bank.Instance.AddMoney(moneyAmountToAdd);
            Destroy(gameObject);
        }
    }
}
