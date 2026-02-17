using System.Collections.Generic;
using UnityEngine;

namespace BasicCore.Helpers.TrackValue
{
    public static class TrackValue
    {
        public struct DynamicEntry
        {
            public string name;
            public string value;
            public Object sender;
        }

        private static readonly Dictionary<string, DynamicEntry> entries = new();

        public static IReadOnlyDictionary<string, DynamicEntry> Entries => entries;

        public static void TrackDynamic(string valueName, string valueValue, Object sender = null)
        {
            entries[valueName] = new DynamicEntry
            {
                name = valueName,
                value = valueValue,
                sender = sender
            };
        }

        public static void Remove(string valueName)
        {
            entries.Remove(valueName);
        }

        public static void Clear()
        {
            entries.Clear();
        }
    }
}
