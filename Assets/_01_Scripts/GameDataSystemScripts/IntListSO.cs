using System.Collections.Generic;
using UnityEngine;

namespace _01_Scripts.GameDataSystemScripts
{
    [System.Serializable]
    [CreateAssetMenu(fileName = "IntListSO", menuName = "Values/IntListSO")]
    public class IntListSO : ScriptableObject
    {
        public List<int> values;
    }
}