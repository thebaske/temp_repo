using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.Gameplay
{
    public class LevelPrefab : MonoBehaviour
    {
        [SerializeField] private FinishLine finishLine;
        
        public FinishLine GetFinishLine() => finishLine;

        [Button]
        public void CheckLevelCoinSaveId()
        {
            List<Coin> coins = GetComponentsInChildren<Coin>(true).ToList();

            // Tracks all used save IDs
            Dictionary<string, Coin> usedSaveIds = new();

            bool hadIssues = false;

            foreach (Coin coin in coins)
            {
                string saveId = coin.GetSaveId();

                // Missing ID
                if (string.IsNullOrEmpty(saveId))
                {
                    Debug.LogWarning(
                        $"Coin '{coin.transform.name}' has no saveId, setting new one!",
                        coin.gameObject);

                    coin.SetupSaveId();

                    saveId = coin.GetSaveId();
                    hadIssues = true;
                }

                // Duplicate ID check
                if (usedSaveIds.TryGetValue(saveId, out Coin existingCoin))
                {
                    Debug.LogError(
                        $"Duplicate saveId detected!\n" +
                        $"SaveId: {saveId}\n" +
                        $"Coin A: {existingCoin.transform.name}\n" +
                        $"Coin B: {coin.transform.name}",
                        coin.gameObject);

                    // Optional:
                    // Automatically regenerate duplicate ID
                    coin.SetupSaveId();

                    Debug.LogWarning(
                        $"Generated new saveId for duplicate coin '{coin.transform.name}'",
                        coin.gameObject);

                    hadIssues = true;
                }
                else
                {
                    usedSaveIds.Add(saveId, coin);
                }
            }

            if (!hadIssues)
            {
                Debug.Log("All coins have valid and unique saveIds.");
            }
            else
            {
                Debug.LogWarning("Finished checking coins. Some issues were fixed.");
            }
        }

        [Button]
        public void CheckLevelGemSaveId()
        {
            List<GemWorld> gems = GetComponentsInChildren<GemWorld>(true).ToList();

            // Tracks all used save IDs
            Dictionary<string, GemWorld> usedSaveIds = new();

            bool hadIssues = false;

            foreach (GemWorld gem in gems)
            {
                string saveId = gem.GetSaveId();

                // Missing ID
                if (string.IsNullOrEmpty(saveId))
                {
                    Debug.LogWarning(
                        $"Gem '{gem.transform.name}' has no saveId, setting new one!",
                        gem.gameObject);

                    gem.SetupSaveId();

                    saveId = gem.GetSaveId();
                    hadIssues = true;
                }

                // Duplicate ID check
                if (usedSaveIds.TryGetValue(saveId, out GemWorld existingGem))
                {
                    Debug.LogError(
                        $"Duplicate saveId detected!\n" +
                        $"SaveId: {saveId}\n" +
                        $"Gem A: {existingGem.transform.name}\n" +
                        $"Gem B: {gem.transform.name}",
                        gem.gameObject);

                    // Automatically regenerate duplicate ID
                    gem.SetupSaveId();

                    Debug.LogWarning(
                        $"Generated new saveId for duplicate coin '{gem.transform.name}'",
                        gem.gameObject);

                    hadIssues = true;
                }
                else
                {
                    usedSaveIds.Add(saveId, gem);
                }
            }

            if (!hadIssues)
            {
                Debug.Log("All gems have valid and unique saveIds.");
            }
            else
            {
                Debug.LogWarning("Finished checking gems. Some issues were fixed.");
            }
        }
    }
}
