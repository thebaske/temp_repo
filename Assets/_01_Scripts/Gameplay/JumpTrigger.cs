using System;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class JumpTrigger : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            Projectile.Instance.StartRoll();
        }
    }
}
