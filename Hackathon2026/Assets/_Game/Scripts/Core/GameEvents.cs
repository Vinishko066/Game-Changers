using System;
using GameChangers.Endings;
using GameChangers.Flow;
using GameChangers.Input;
using GameChangers.Interaction;
using GameChangers.Model;
using GameChangers.Player;
using GameChangers.TimeTravel;
using UnityEngine;

namespace GameChangers.Core
{
    public static class GameEvents
    {
        public static event Action<PlayerInteractor, Interactable> InteractionFocusChanged;
        public static event Action<Interactable, string> FlavorLineShown;
        public static event Action<TaskDefinition, InputReader> PopupOpened;
        public static event Action<TaskDefinition, InputReader> PopupClosed;
        public static event Action<TaskDefinition, int> ChoiceChanged;
        public static event Action<GameFlowState> FlowStateChanged;
        public static event Action<TimeLayer> TravelStarted;
        public static event Action<TimeLayer> TimeLayerChanged;
        public static event Action<TimeLayer> TravelFinished;
        public static event Action<InputReader> SubmitRequested;
        public static event Action<EndingDefinition> EndingReached;
        public static event Action<UiCue, float> UiCueRaised;

        public static void RaiseInteractionFocusChanged(PlayerInteractor player, Interactable focus)
        {
            InteractionFocusChanged?.Invoke(player, focus);
        }

        public static void RaisePopupOpened(TaskDefinition task, InputReader input) => PopupOpened?.Invoke(task, input);
        public static void RaiseFlavorLineShown(Interactable source, string line) => FlavorLineShown?.Invoke(source, line);
        public static void RaisePopupClosed(TaskDefinition task, InputReader input) => PopupClosed?.Invoke(task, input);
        public static void RaiseChoiceChanged(TaskDefinition task, int option) => ChoiceChanged?.Invoke(task, option);
        public static void RaiseFlowStateChanged(GameFlowState state) => FlowStateChanged?.Invoke(state);
        public static void RaiseTravelStarted(TimeLayer target) => TravelStarted?.Invoke(target);
        public static void RaiseTimeLayerChanged(TimeLayer layer) => TimeLayerChanged?.Invoke(layer);
        public static void RaiseTravelFinished(TimeLayer layer) => TravelFinished?.Invoke(layer);
        public static void RaiseSubmitRequested(InputReader input) => SubmitRequested?.Invoke(input);
        public static void RaiseEndingReached(EndingDefinition ending) => EndingReached?.Invoke(ending);
        public static void RaiseUiCue(UiCue cue, float progress = 0f) =>
            UiCueRaised?.Invoke(cue, Mathf.Clamp01(progress));

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            // Clear every future event here because domain reload may be disabled.
            InteractionFocusChanged = null;
            FlavorLineShown = null;
            PopupOpened = null;
            PopupClosed = null;
            ChoiceChanged = null;
            FlowStateChanged = null;
            TravelStarted = null;
            TimeLayerChanged = null;
            TravelFinished = null;
            SubmitRequested = null;
            EndingReached = null;
            UiCueRaised = null;
        }
    }
}
