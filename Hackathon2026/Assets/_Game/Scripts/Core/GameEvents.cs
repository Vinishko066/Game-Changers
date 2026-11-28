using UnityEngine;

namespace GameChangers.Core
{
    public static class GameEvents
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            // Clear every future event here because domain reload may be disabled.
        }
    }
}
