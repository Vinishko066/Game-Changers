using System;
using GameChangers.Core;
using GameChangers.Input;
using GameChangers.Model;
using GameChangers.TimeTravel;
using UnityEngine;

namespace GameChangers.Flow
{
    public sealed class GameFlowController : MonoBehaviour
    {
        [SerializeField] private GameFlowState initialState = GameFlowState.Explore;

        public GameFlowState State { get; private set; }

        private void OnEnable()
        {
            GameEvents.PopupOpened += OnPopupOpened;
            GameEvents.PopupClosed += OnPopupClosed;
            GameEvents.TravelStarted += OnTravelStarted;
            GameEvents.TravelFinished += OnTravelFinished;
        }

        private void OnDisable()
        {
            GameEvents.PopupOpened -= OnPopupOpened;
            GameEvents.PopupClosed -= OnPopupClosed;
            GameEvents.TravelStarted -= OnTravelStarted;
            GameEvents.TravelFinished -= OnTravelFinished;
        }

        private void Start() => Enter(initialState);

        private void OnPopupOpened(TaskDefinition task) => Enter(GameFlowState.Popup);
        private void OnPopupClosed(TaskDefinition task) => Enter(GameFlowState.Explore);
        private void OnTravelStarted(TimeLayer target) => Enter(GameFlowState.Traveling);
        private void OnTravelFinished(TimeLayer layer) => Enter(GameFlowState.Explore);

        private void Enter(GameFlowState state)
        {
            State = state;
            GameEvents.RaiseFlowStateChanged(state);
            GameEvents.RaiseInputModeChanged(ModeFor(state));
        }

        private static InputMode ModeFor(GameFlowState state) => state switch
        {
            GameFlowState.Explore => InputMode.Gameplay,
            GameFlowState.Popup or GameFlowState.Intro or GameFlowState.ConfirmSubmit or GameFlowState.Ending => InputMode.UI,
            GameFlowState.Traveling => InputMode.None,
            _ => throw new ArgumentOutOfRangeException(nameof(state), state, null)
        };
    }
}
