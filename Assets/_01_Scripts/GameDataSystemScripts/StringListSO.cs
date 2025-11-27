using System.Collections.Generic;
using UnityEngine;

namespace DataSystem
{
    [System.Serializable]
    [CreateAssetMenu(fileName = "StringListSO", menuName = "Values/StringListSO")]
    public class StringListSO : ScriptableObject
    {
        public List<string> values;
    }
}