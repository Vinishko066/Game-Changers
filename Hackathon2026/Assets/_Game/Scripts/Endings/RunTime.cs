using UnityEngine;

namespace GameChangers.Endings
{
    // Text for run times on the ending screen and in the gallery, themed as hackathon submissions.
    public static class RunTime
    {
        public const string RecordColor = "#FFD54A";

        public static string Format(float seconds)
        {
            int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return $"{total / 60}:{total % 60:00}";
        }

        public static string EndingLine(float seconds, float? previousBest, bool newRecord)
        {
            string submitted = $"Submitted in {Format(seconds)}";
            if (newRecord)
                return previousBest.HasValue
                    ? $"{submitted}  ·  <color={RecordColor}>New hackathon record!</color>"
                    : $"{submitted}  ·  <color={RecordColor}>First record set!</color>";
            return previousBest.HasValue ? $"{submitted}  ·  Record {Format(previousBest.Value)}" : submitted;
        }

        public static string GalleryLine(float? best) =>
            best.HasValue ? $"Fastest submit  <color={RecordColor}>{Format(best.Value)}</color>" : "Found";
    }
}
