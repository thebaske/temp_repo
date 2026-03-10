using System.Collections.Generic;
using System.Text.RegularExpressions;
using _01_Scripts.Gameplay;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.Helpers
{
    public class CoinRenamer : MonoBehaviour
    {
        //[SerializeField] 
        private List<Coin> coinsInHierarchyOrder = new List<Coin>();
        //[SerializeField] 
        private List<Coin> invalidCoins = new List<Coin>();

        private const string BaseName = "Coin";
        private int _highestIndex = 0;
    
        public void CollectCoins()
        {
            coinsInHierarchyOrder.Clear();
            TraverseHierarchy(transform);
        }

        public void RenameCoinsFromScratch()
        {
            int renameIndex = 1;
        
            foreach (Coin coin in coinsInHierarchyOrder)
            {
                coin.transform.name = $"Coin_{renameIndex}";
                renameIndex++;
            }
        }

        public void FindInvalidCoins()
        {
            invalidCoins.Clear();
            CollectCoins();
        
            // Regex for valid names: obj_123
            Regex validPattern = new Regex($"^{BaseName}_(\\d+)$");

            HashSet<int> usedIndices = new HashSet<int>();

            // Collect valid ones and detect duplicates
            foreach (var c in coinsInHierarchyOrder)
            {
                if (c.transform == transform) continue; // skip root

                Match match = validPattern.Match(c.name);

                if (match.Success)
                {
                    int index = int.Parse(match.Groups[1].Value);

                    if (!usedIndices.Add(index))
                    {
                        // Duplicate index
                        invalidCoins.Add(c);
                    }
                    else
                    {
                        if (index > _highestIndex)
                            _highestIndex = index;
                    }
                }
                else
                {
                    invalidCoins.Add(c);
                }
            }
        
            if (invalidCoins.Count == 0) Debug.Log("No invalid coins found");
        }

        public void RenameInvalidCoins()
        {
            if (_highestIndex == 0)
            {
                Debug.LogWarning("First find invalid coins");
                return;
            }
        
            foreach (var c in invalidCoins)
            {
                _highestIndex++;
                c.name = $"{BaseName}_{_highestIndex}";
            }

            Debug.Log($"Renamed {invalidCoins.Count} objects. Final highest index: {_highestIndex}");
        
            _highestIndex = 0;
        }

        private void TraverseHierarchy(Transform parent)
        {
            // If this object itself has a Coin, add it first
            var coin = parent.GetComponent<Coin>();
            if (coin != null)
            {
                coinsInHierarchyOrder.Add(coin);
            }

            // Then iterate children in hierarchy order
            for (int i = 0; i < parent.childCount; i++)
            {
                TraverseHierarchy(parent.GetChild(i));
            }
        }


        public string renameSuffix;
        [Button]
        public void RenameCoins()
        {
            string parentName = transform.name;

            int index = 1;

            foreach (Transform child in transform)
            {
                child.name = $"{parentName}_{renameSuffix}_{index}";
                index++;
            }
        }
    }
}
