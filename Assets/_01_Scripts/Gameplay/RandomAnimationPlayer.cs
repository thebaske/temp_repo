using System;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _01_Scripts.Gameplay
{
    public class RandomAnimationPlayer : MonoBehaviour
    {
        [SerializeField] private Animator animator;

        [Title("Play Mode")]
        [SerializeField] private bool playRandomIndex = true;

        [ShowIf(nameof(playRandomIndex))] [SerializeField] private int minRandomIndex;
        [ShowIf(nameof(playRandomIndex))] [SerializeField] private int maxRandomIndex;

        [HideIf(nameof(playRandomIndex))] [SerializeField] private int indexToPlay;

        private static readonly int AnimIndex = Animator.StringToHash("AnimIndex");

        private void Start()
        {
            PlayAnimation();
        }

        private void PlayAnimation()
        {
            int index = playRandomIndex
                ? Random.Range(minRandomIndex, maxRandomIndex + 1)
                : indexToPlay;

            animator.SetInteger(AnimIndex, index);
        }
    }
}
