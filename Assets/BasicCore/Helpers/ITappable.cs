

using UnityEngine;

namespace Helpers.Tapables
{
    public interface ITappable
    {
        public void OnTapped();
        //public TappableTypes GetTappableType();
        public bool IsTappable(bool overrideIfPossible = false);
        public Transform GetMyTransform();
    }
}
