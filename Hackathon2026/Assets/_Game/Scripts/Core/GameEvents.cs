using System;
using GameChangers.Input;
using GameChangers.Interaction;
using GameChangers.Player;
using UnityEngine;

namespace GameChangers.Core
{
    public static class GameEvents
    {
        public static event Action<InputMode> InputModeChanged;
        public static event Action<PlayerInteractor, Interactable> InteractionFocusChanged;

        public static void RaiseInputModeChanged(InputMode mode)
        {
            InputModeChanged?.Invoke(mode);
        }

        public static void RaiseInteractionFocusChanged(PlayerInteractor player, Interactable focus)
        {
            InteractionFocusChanged?.Invoke(player, focus);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            // Clear every future event here because domain reload may be disabled.
            InputModeChanged = null;
            InteractionFocusChanged = null;
        }
    }
}
