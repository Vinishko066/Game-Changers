using System.Collections.Generic;
using UnityEngine;

namespace GameChangers.Endings
{
    public static class EndingProgress
    {
        private const string KeyPrefix = "ending_found_";
        private const string BestPrefix = "ending_best_";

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

        // The fastest submission that reached this ending, or null before the first timed run.
        public static float? BestSeconds(EndingDefinition ending)
        {
            string key = BestPrefix + ending.Id;
            return PlayerPrefs.HasKey(key) ? PlayerPrefs.GetFloat(key) : null;
        }

        // Stores the time when it beats the record. Returns true for a new record, including the first one.
        public static bool RecordTime(EndingDefinition ending, float seconds)
        {
            var best = BestSeconds(ending);
            if (seconds <= 0f || (best.HasValue && best.Value <= seconds))
                return false;

            PlayerPrefs.SetFloat(BestPrefix + ending.Id, seconds);
            PlayerPrefs.Save();
            return true;
        }

        public static void ResetAll(IEnumerable<EndingDefinition> all)
        {
            foreach (var ending in all)
            {
                PlayerPrefs.DeleteKey(KeyPrefix + ending.Id);
                PlayerPrefs.DeleteKey(BestPrefix + ending.Id);
            }

            PlayerPrefs.Save();
        }
    }
}
