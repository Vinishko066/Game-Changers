using System.Collections.Generic;
using UnityEngine;

namespace GameChangers.Endings
{
    public static class EndingProgress
    {
        private const string KeyPrefix = "ending_found_";

        public static void MarkFound(EndingDefinition ending)
        {
            PlayerPrefs.SetInt(KeyPrefix + ending.Id, 1);
            PlayerPrefs.Save();
        }

        public static bool IsFound(EndingDefinition ending) => PlayerPrefs.GetInt(KeyPrefix + ending.Id) == 1;

        public static int FoundCount(IEnumerable<EndingDefinition> all)
        {
            int found = 0;
            foreach (var ending in all)
                if (IsFound(ending))
                    found++;

            return found;
        }

        public static void ResetAll(IEnumerable<EndingDefinition> all)
        {
            foreach (var ending in all)
                PlayerPrefs.DeleteKey(KeyPrefix + ending.Id);

            PlayerPrefs.Save();
        }
    }
}
