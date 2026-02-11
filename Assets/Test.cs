using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _01_Scripts.Gameplay;
using UnityEngine;

public class Test : MonoBehaviour
{
    private IEnumerator Start()
    {
        yield return new WaitForSeconds(1);
        
        List<Coin> coins = FindObjectsByType<Coin>(FindObjectsSortMode.None).ToList();
        
        for (int i = 0; i < coins.Count - 1; i++)
        {
            for (int j = i + 1; j < coins.Count; j++)
            {
                if (coins[i].CoinId == coins[j].CoinId)
                {
                    Debug.LogWarning($"WRONG Coin {coins[i].transform.name} and {coins[j].transform.name}");
                }
            }
        }
    }
}
