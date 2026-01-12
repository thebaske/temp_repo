using Helpers.Tapables;
using UnityEngine;
using UnityEngine.Events;

namespace BasicCore
{
    public class TappableReactor : MonoBehaviour, ITappable
    {
        public UnityEvent OnTappedEvent;
        [SerializeField] private GameObject iTappable;
        private ITappable tappable;
        public bool isTappable;
        [SerializeField] private bool ready = false;

        private void OnEnable()
        {
            if (iTappable.TryGetComponent(out tappable))
            {
                ready = true;
            }
        }

        public void OnTapped()
        {
            Debug.LogWarning("ZOVE");
            if (ready && tappable.IsTappable())
            {
                OnTappedEvent.Invoke();
            }
        }
        public bool IsTappable(bool overrideIfPossible)
        {
            return ready && tappable.IsTappable();
        }

        public Transform GetMyTransform()
        {
            return transform;
        }
    }
}
