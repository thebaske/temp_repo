using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class Geyser : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float minLocalY;
        [SerializeField] private float maxLocalY;
        [Space]
        [SerializeField] private float moveDuration;
        [SerializeField] private Ease moveEase;
        [Space]
        [SerializeField] private float downWaitMin;
        [SerializeField] private float downWaitMax;
        [Space]
        [SerializeField] private float upWaitMin;
        [SerializeField] private float upWaitMax;

        private Coroutine _loopCoroutine;
        private Tween _moveTween;

        private void OnEnable()
        {
            SetLocalY(minLocalY);
            _loopCoroutine = StartCoroutine(GeyserLoop());
        }

        private void OnDisable()
        {
            if (_loopCoroutine != null)
                StopCoroutine(_loopCoroutine);

            _moveTween?.Kill();
        }

        private IEnumerator GeyserLoop()
        {
            while (true)
            {
                // ---- DOWN STATE ----
                float downWait = Random.Range(downWaitMin, downWaitMax);
                yield return new WaitForSeconds(downWait);

                // Move UP
                _moveTween = transform.DOLocalMoveY(maxLocalY, moveDuration)
                    .SetEase(moveEase);
                yield return _moveTween.WaitForCompletion();

                // ---- UP STATE ----
                float upWait = Random.Range(upWaitMin, upWaitMax);
                yield return new WaitForSeconds(upWait);

                // Move DOWN
                _moveTween = transform.DOLocalMoveY(minLocalY, moveDuration)
                    .SetEase(moveEase);
                yield return _moveTween.WaitForCompletion();
            }
        }

        private void SetLocalY(float y)
        {
            var pos = transform.localPosition;
            pos.y = y;
            transform.localPosition = pos;
        }
    }
}