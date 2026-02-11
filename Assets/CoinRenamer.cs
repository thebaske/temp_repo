using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _01_Scripts.Gameplay;
using Sirenix.OdinInspector;
using UnityEngine;

public class CoinRenamer : MonoBehaviour
{
    [SerializeField] private List<Coin> coinsInHierarchyOrder = new List<Coin>();

    [Button]
    public void CollectCoins()
    {
        coinsInHierarchyOrder.Clear();
        TraverseHierarchy(transform);
    }
    
    [Button]
    public void RenameCoins()
    {
        int renameIndex = 1;
        
        foreach (Coin coin in coinsInHierarchyOrder)
        {
            coin.transform.name = $"Coin_{renameIndex}";
            renameIndex++;
        }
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
}
