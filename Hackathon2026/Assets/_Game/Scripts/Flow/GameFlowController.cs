using System;
using GameChangers.Core;
using GameChangers.Endings;
using GameChangers.Input;
using GameChangers.Model;
using GameChangers.Player;
using GameChangers.TimeTravel;
using GameChangers.Tasks;
using GameChangers.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameChangers.Flow
{
    public sealed class GameFlowController : MonoBehaviour
    {
        private static bool skipIntroOnce;

        [SerializeField] private GameFlowState initialState = GameFlowState.Intro;
        [SerializeField] private ConfirmDialog confirmDialog;
        [SerializeField] private EndingScreen endingScreen;
        [SerializeField] private IntroScreen introScreen;
        [SerializeField] private InputReader introInput;
        [SerializeField] private LocalPlayers players;
        [SerializeField] private TaskPopupHost popupHost;
        [Tooltip("Optional. Dresses the players in their picked students and seats the rest.")]
        [SerializeField] private CharacterCast cast;

        private InputReader submittingInput;
        private InputReader dialogOwner;
        private readonly RunClock clock = new RunClock();

        public GameFlowState State { get; private set; }
        public float RunSeconds => clock.Seconds;
        public bool CanTravel => State == GameFlowState.Explore && (!popupHost || !popupHost.IsOpen);
        public string TravelBlockedReason => popupHost && popupHost.IsOpen ? "Finish or close the station first" : "Finish the dialog first";

        private void Awake()
        {
            string missing = !confirmDialog ? nameof(confirmDialog) : !endingScreen ? nameof(endingScreen) :
                !introScreen ? nameof(introScreen) : !introInput ? nameof(introInput) : null;
            if (missing != null)
            {
                Debug.LogError($"{name}: {missing} is not assigned", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            GameEvents.PopupOpened += OnPopupOpened;
            GameEvents.PopupClosed += OnPopupClosed;
            GameEvents.TravelStarted += OnTravelStarted;
            GameEvents.TravelFinished += OnTravelFinished;
            GameEvents.SubmitRequested += OnSubmitRequested;
        }

        private void OnDisable()
        {
            GameEvents.PopupOpened -= OnPopupOpened;
            GameEvents.PopupClosed -= OnPopupClosed;
            GameEvents.TravelStarted -= OnTravelStarted;
            GameEvents.TravelFinished -= OnTravelFinished;
            GameEvents.SubmitRequested -= OnSubmitRequested;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetIntroSkip() => skipIntroOnce = false;

        private void Start()
        {
            players?.PrepareKeyboard();
            if (initialState == GameFlowState.Intro && !skipIntroOnce)
            {
                dialogOwner = introInput;
                Enter(GameFlowState.Intro);
                introScreen.Show(introInput, players, () =>
                {
                    if (cast) cast.ApplySelection();
                    Enter(GameFlowState.Explore);
                });
            }
            else
            {
                if (players && !(skipIntroOnce && players.RestoreCoop()))
                    players.RestoreSolo();
                // A restart keeps the picked students; P2 was just restored, so dress them again.
                if (cast) cast.ApplySelection();
                Enter(GameFlowState.Explore);
            }

            skipIntroOnce = false;
        }

        private void Update() => clock.Tick(State, Time.unscaledDeltaTime);

        private void OnPopupOpened(TaskDefinition task, InputReader input)
        {
            if (players && players.IsCoop)
                RefreshModes();
            else
                Enter(GameFlowState.Popup);
        }

        private void OnPopupClosed(TaskDefinition task, InputReader input)
        {
            if (State == GameFlowState.Popup)
                Enter(GameFlowState.Explore);
            else
                RefreshModes();
        }
        private void OnTravelStarted(TimeLayer target) => Enter(GameFlowState.Traveling);
        private void OnTravelFinished(TimeLayer layer) => Enter(GameFlowState.Explore);

        private void OnSubmitRequested(InputReader input)
        {
            if (!CanTravel || !input || !GameContext.IsReady || !GameContext.Run.AllTasksChosen)
                return;

            submittingInput = input;
            dialogOwner = input;
            Enter(GameFlowState.ConfirmSubmit);
            confirmDialog.Show("Submit your project?\nYour choices decide how the hackathon ends.", input, OnConfirm);
        }

        private void OnConfirm(bool confirmed)
        {
            if (State != GameFlowState.ConfirmSubmit)
                return;

            var input = submittingInput;
            submittingInput = null;
            if (!confirmed)
            {
                Enter(GameFlowState.Explore);
                return;
            }

            var config = GameContext.Config;
            var ending = EndingEvaluator.Evaluate(GameContext.Run, config.Endings, config.FallbackEnding);
            EndingProgress.MarkFound(ending);
            float seconds = clock.Seconds;
            var previousBest = EndingProgress.BestSeconds(ending);
            bool newRecord = EndingProgress.RecordTime(ending, seconds);
            Enter(GameFlowState.Ending);
            GameEvents.RaiseEndingReached(ending);
            var all = config.AllEndings;
            endingScreen.Show(ending, EndingProgress.FoundCount(all), all.Count, input, Restart,
                RunTime.EndingLine(seconds, previousBest, newRecord));
        }

        // Hold Esc / Start: abandon the run and show the intro menu again (mode, then student select).
        public bool CanReturnToMenu => State != GameFlowState.Intro;

        public void ReturnToMainMenu()
        {
            if (!CanReturnToMenu)
                return;
            skipIntroOnce = false;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void Restart()
        {
            skipIntroOnce = true;
            players?.PreserveForRestart();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void Enter(GameFlowState state)
        {
            State = state;
            GameEvents.RaiseFlowStateChanged(state);
            RefreshModes();
        }

        private void RefreshModes()
        {
            ApplyMode(introInput);
            if (players && players.Second)
                ApplyMode(players.Second);
        }

        private void ApplyMode(InputReader input) =>
            input.SetMode(PlayerInputPolicy.ModeFor(State, popupHost ? popupHost.HasPopup(input) : State == GameFlowState.Popup,
                input == dialogOwner));
    }
}
