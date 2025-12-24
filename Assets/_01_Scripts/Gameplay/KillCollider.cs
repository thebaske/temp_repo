using System;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class KillCollider : MonoBehaviour
    {
        Collider _collider;
        
        private void Awake()
        {
            _collider = GetComponent<Collider>();
        }

        private void OnCollisionEnter(Collision other)
        {
            Debug.Log($"Crashed kill collider by {other.gameObject.name}");
            Projectile.Instance.Crash();
            _collider.enabled = false;
        }
    }
}
