using System;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _01_Scripts.Gameplay
{
    public class RewardCoin : MonoBehaviour
    {
        [SerializeField] private Collider myCollider;

        private void Awake()
        {
            myCollider.enabled = false;
        }

        public void MoveUpAndEnableCollider(Vector3 moveOffset, float upDuration, Ease upEase)
        {
            Vector3 pos = transform.position + moveOffset;
            
            transform.DOMove(pos, upDuration)
                .SetEase(upEase)
                .SetLink(gameObject)
                .OnComplete(() =>  myCollider.enabled = true);
            transform.DORotate(Random.insideUnitSphere * Random.Range(20, 98), upDuration);
        }
        
        public void EnableCollider(bool state) => myCollider.enabled = state;
    }
}
