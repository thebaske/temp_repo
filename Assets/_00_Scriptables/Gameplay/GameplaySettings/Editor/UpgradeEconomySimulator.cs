#if UNITY_EDITOR
using System;
using _01_Scripts.Gameplay.Gameplay_Settings;
using _01_Scripts.Managers;
using UnityEngine;
using GameSettingsAsset = _00_Scriptables.Gameplay.GameplaySettings.GameplaySettings;

namespace _00_Scriptables.Gameplay.GameplaySettings.Editor
{
    public static class UpgradeEconomySimulator
    {
        public struct SimConfig
        {
            public float distanceMetresAt100Percent;
            public bool autoBuyIncomeUpgrades;
            public int safetyTriesCap;

            public static SimConfig Default => new SimConfig
            {
                distanceMetresAt100Percent = 200f,
                autoBuyIncomeUpgrades = false,
                safetyTriesCap = 100_000,
            };
        }

        public struct SimResult
        {
            public int[] triesByUpgradeCount;
            public int totalDistanceUpgrades;
            public int gemLockedUpgrades;
            public int firstUnreachableUpgradeIndex;
            public int firstTryCoins;
            public bool valid;
        }

        public static ulong PriceAtIndex(UpgradeSettings s, int globalIndex)
        {
            if (s == null || globalIndex < 0) return 0UL;
            ulong price = (ulong)s.basePrice;
            for (int i = 0; i <= globalIndex; i++)
            {
                price = (ulong)Math.Round(price * s.basePriceMultiplier, MidpointRounding.AwayFromZero);
            }
            return price;
        }

        public static int MaxLevelsForTrack(UpgradeSettings s)
        {
            if (s == null || s.tierDataForLevels == null || s.tierDataForLevels.Count == 0) return 0;
            var first = s.tierDataForLevels[0];
            if (first?.tierDatas == null) return 0;
            return s.maxLevelsPerTier * first.tierDatas.Count;
        }

        public static float IncomeMultiplierAtLevel(MultiplierUpgradeSettings s, int totalIncomeLevels)
        {
            if (s == null) return 1f;
            if (totalIncomeLevels <= 0) return s.multiplierDefault;
            if (s.tierIncrements == null || s.tierIncrements.Count == 0) return s.multiplierDefault;

            float multiplier = s.multiplierDefault;
            int levelsProcessed = 0;
            int tierIndex = 0;
            int levelsPerTier = Mathf.Max(1, s.maxLevelsPerTier);

            while (levelsProcessed < totalIncomeLevels)
            {
                float currentIncrement = tierIndex < s.tierIncrements.Count
                    ? s.tierIncrements[tierIndex]
                    : s.tierIncrements[s.tierIncrements.Count - 1];
                int levelsToProcess = Mathf.Min(levelsPerTier, totalIncomeLevels - levelsProcessed);
                multiplier += currentIncrement * levelsToProcess;
                levelsProcessed += levelsToProcess;
                tierIndex++;
            }
            return multiplier;
        }

        public static SimResult Simulate(GameSettingsAsset gs, SimConfig cfg)
        {
            var result = new SimResult { firstUnreachableUpgradeIndex = -1 };
            if (gs == null || gs.projectileSettings == null) return result;

            var tracks = new[]
            {
                (UpgradeSettings)gs.slingshotUpgradeSettings,
                gs.gliderUpgradeSettings,
                gs.boardUpgradeSettings,
            };
            int[] caps = new int[3];
            bool[] gemLocked = new bool[3];
            for (int t = 0; t < 3; t++)
            {
                caps[t] = MaxLevelsForTrack(tracks[t]);
                gemLocked[t] = tracks[t] != null && tracks[t].currencyToUse != Bank.Currency.Money;
            }

            int totalDistanceUpgrades = caps[0] + caps[1] + caps[2];
            int gemLockedUpgrades = 0;
            for (int t = 0; t < 3; t++) if (gemLocked[t]) gemLockedUpgrades += caps[t];
            int reachableTotal = totalDistanceUpgrades - gemLockedUpgrades;

            result.totalDistanceUpgrades = totalDistanceUpgrades;
            result.gemLockedUpgrades = gemLockedUpgrades;
            result.triesByUpgradeCount = new int[totalDistanceUpgrades + 1];
            result.valid = totalDistanceUpgrades > 0;
            if (!result.valid) return result;

            var upgradesDist = gs.projectileSettings.upgradesDistributionAccrosslevels;
            var distanceDrop = gs.projectileSettings.distanceDropCurve;
            Vector2 targetPctMinMax = gs.projectileSettings.targetPercentMinMax;
            float curveMaxPerTrack = Mathf.Max(caps[0], Mathf.Max(caps[1], caps[2]));
            if (curveMaxPerTrack <= 0f) curveMaxPerTrack = 65f;

            float rewardPerMeter = gs.rewardSettings != null ? gs.rewardSettings.rewardPerMeter : 0f;
            var multSettings = gs.multiplierUpgradeSettings;
            int incomeCap = MaxLevelsForTrack(multSettings);
            bool incomeIsMoneyPriced = multSettings != null && multSettings.currencyToUse == Bank.Currency.Money;

            int[] levels = { 0, 0, 0 };
            int incomeLevel = 0;
            ulong purse = 0UL;
            int tries = 0;
            int upgradesOwned = 0;
            int firstTryCoins = 0;
            bool firstTryRecorded = false;

            for (int k = 1; k <= totalDistanceUpgrades; k++)
            {
                bool unreachable = false;

                if (k > reachableTotal)
                {
                    unreachable = true;
                }

                while (!unreachable && upgradesOwned < k)
                {
                    if (tries >= cfg.safetyTriesCap)
                    {
                        unreachable = true;
                        break;
                    }
                    tries++;

                    float pct = ProjectileSettings.ComputeEstimatedStop(
                        upgradesDist, distanceDrop, targetPctMinMax,
                        levels[0], levels[1], levels[2], curveMaxPerTrack);

                    float metres = (pct / 100f) * cfg.distanceMetresAt100Percent;
                    float income = IncomeMultiplierAtLevel(multSettings, incomeLevel);
                    int coinsThisTry = (int)(metres * rewardPerMeter * income);
                    if (coinsThisTry < 0) coinsThisTry = 0;

                    if (!firstTryRecorded)
                    {
                        firstTryCoins = coinsThisTry;
                        firstTryRecorded = true;
                    }

                    purse += (ulong)coinsThisTry;

                    while (true)
                    {
                        int distPick = PickDistanceTrack(levels, caps, gemLocked, tracks);
                        ulong distPrice = distPick >= 0 ? PriceAtIndex(tracks[distPick], levels[distPick]) : ulong.MaxValue;

                        bool incomeCandidate = cfg.autoBuyIncomeUpgrades && incomeIsMoneyPriced
                            && multSettings != null && incomeLevel < incomeCap
                            && incomeLevel < MinAvailableLevel(levels, caps, gemLocked, fallback: int.MaxValue);
                        ulong incomePrice = incomeCandidate ? PriceAtIndex(multSettings, incomeLevel) : ulong.MaxValue;

                        bool buyIncome = incomeCandidate && incomePrice <= distPrice;

                        if (buyIncome)
                        {
                            if (purse < incomePrice) break;
                            purse -= incomePrice;
                            incomeLevel++;
                        }
                        else if (distPick >= 0)
                        {
                            if (purse < distPrice) break;
                            purse -= distPrice;
                            levels[distPick]++;
                            upgradesOwned++;
                        }
                        else
                        {
                            break;
                        }
                    }
                }

                if (unreachable)
                {
                    if (result.firstUnreachableUpgradeIndex < 0) result.firstUnreachableUpgradeIndex = k;
                    result.triesByUpgradeCount[k] = -1;
                }
                else
                {
                    result.triesByUpgradeCount[k] = tries;
                }
            }

            result.firstTryCoins = firstTryCoins;
            return result;
        }

        private static int PickDistanceTrack(int[] levels, int[] caps, bool[] gemLocked, UpgradeSettings[] tracks)
        {
            int best = -1;
            int bestLvl = int.MaxValue;
            ulong bestPrice = ulong.MaxValue;
            for (int t = 0; t < 3; t++)
            {
                if (gemLocked[t] || tracks[t] == null) continue;
                if (levels[t] >= caps[t]) continue;
                if (levels[t] < bestLvl)
                {
                    best = t;
                    bestLvl = levels[t];
                    bestPrice = PriceAtIndex(tracks[t], levels[t]);
                }
                else if (levels[t] == bestLvl)
                {
                    ulong p = PriceAtIndex(tracks[t], levels[t]);
                    if (p < bestPrice) { best = t; bestPrice = p; }
                }
            }
            return best;
        }

        private static int MinAvailableLevel(int[] levels, int[] caps, bool[] gemLocked, int fallback)
        {
            int min = int.MaxValue;
            for (int t = 0; t < 3; t++)
            {
                if (gemLocked[t]) continue;
                if (levels[t] >= caps[t]) continue;
                if (levels[t] < min) min = levels[t];
            }
            return min == int.MaxValue ? fallback : min;
        }
    }
}
#endif
