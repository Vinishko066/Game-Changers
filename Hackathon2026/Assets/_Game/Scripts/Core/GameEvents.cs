using System;
using GameChangers.Input;
using UnityEngine;

namespace GameChangers.Core
{
    public static class GameEvents
    {
        public static event Action<InputMode> InputModeChanged;

        public static void RaiseInputModeChanged(InputMode mode)
        {
            InputModeChanged?.Invoke(mode);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            // Clear every future event here because domain reload may be disabled.
            InputModeChanged = null;
        }
    }
}
