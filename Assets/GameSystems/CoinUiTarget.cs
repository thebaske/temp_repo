using UnityEngine;

namespace GameSystems
{
    public class CoinUiTarget : MonoBehaviour
    {
        [SerializeField] private RectTransform uiTargetCoins;
        [SerializeField] private RectTransform uiTargeGems;
        
        public RectTransform GetCoinUiTarget()
        {
            return uiTargetCoins;
        }

        public RectTransform GetGemsUiTarget()
        {
            return uiTargeGems;
        }
    }
}
