using UnityEngine;

namespace GameChangers.Player
{
    // The characters picked on the intro. Static so an ending restart (scene reload) keeps them.
    public static class PartySelection
    {
        public static string FirstId { get; private set; }
        public static string SecondId { get; private set; }
        public static bool HasChoice => !string.IsNullOrEmpty(FirstId);

        public static void Set(string first, string second)
        {
            FirstId = first;
            SecondId = second;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Clear()
        {
            FirstId = null;
            SecondId = null;
        }
    }
}
