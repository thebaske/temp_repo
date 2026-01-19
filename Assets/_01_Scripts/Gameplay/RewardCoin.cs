using System;
using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class RewardCoin : MonoBehaviour
    {
        [SerializeField] private Collider myCollider;

        private void Awake()
        {
            myCollider.enabled = false;
        }

        public void MoveUpAndEnableCollider(float upDistance, float upDuration, Ease upEase)
        {
            transform.DOMoveY(transform.position.y + upDistance, upDuration)
                .SetEase(upEase)
                .SetLink(gameObject)
                .OnComplete(() =>  myCollider.enabled = true);
        }
        
        public void EnableCollider(bool state) => myCollider.enabled = state;
    }
}
