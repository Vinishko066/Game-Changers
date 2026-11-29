using System.Collections.Generic;
using System.Linq;
using System;
using GameChangers.Core;
using GameChangers.Input;
using GameChangers.Interaction;
using GameChangers.Model;
using GameChangers.Player;
using GameChangers.Tasks.Challenges;
using GameChangers.Tasks.Popups;
using GameChangers.TimeTravel;
using UnityEngine;

namespace GameChangers.Tasks
{
    public sealed class TaskPopupHost : MonoBehaviour
    {
        [SerializeField] private RectTransform popupParent;
        [SerializeField] private LocalPlayers players;
        [SerializeField] private bool requireHelper = false;
        [SerializeField] private CoopHelperPopup helperPopup;
        [SerializeField] private ChallengeCountdown sharedCountdown;
        [Header("Co-op split layout")]
        [Tooltip("Full-screen dim shown while any co-op popup is open. Popups hide their own backdrop in co-op.")]
        [SerializeField] private GameObject coopBackdrop;
        [SerializeField, Range(0.4f, 1f)] private float coopPopupScale = 0.8f;
        [Tooltip("Horizontal shift of each player's popup, as a fraction of the popup layer width.")]
        [SerializeField, Range(0f, 0.5f)] private float coopPopupOffset = 0.25f;

        private readonly Dictionary<InputReader, TaskPopupBase> popups = new Dictionary<InputReader, TaskPopupBase>();
        private readonly StationReadyCheck<InputReader, TaskDefinition> readyCheck =
            new StationReadyCheck<InputReader, TaskDefinition>();
        private ActiveSession active;

        private sealed class ActiveSession
        {
            public readonly TaskDefinition Task;
            public readonly InputReader Owner;
            public readonly int? Current;
            public readonly StationSession Progress;
            public InputReader Helper { get; set; }
            public ChallengeCountdown Countdown { get; set; }
            public KeySequenceModel PreviousOwnerSequence { get; set; }
            public SequenceDirection? PreviousHelperFirst { get; set; }

            public ActiveSession(TaskDefinition task, InputReader owner, int? current)
            {
                Task = task;
                Owner = owner;
                Current = current;
                Progress = new StationSession(current);
            }
        }

        public bool IsOpen => popups.Count != 0;
        public bool RequireHelper => requireHelper;
        public bool HasPopup(InputReader input) => input && popups.ContainsKey(input);
        public string DescribePopups() => active != null
            ? $"{active.Task.DisplayName} · P{active.Owner.PlayerNumber} owner · {active.Progress.State}"
            : string.Join(", ", popups.Select(pair => $"P{pair.Key.PlayerNumber} {pair.Value.name}"));

        public bool IsWaitingForPartner(InputReader input) => readyCheck.IsReady(input);

        public string BlockedStationPrompt(TaskDefinition task)
        {
            if (active != null && active.Task != task)
                return $"Finish {active.Task.DisplayName} first";
            if (!readyCheck.IsWaiting)
                return string.Empty;
            int ready = readyCheck.ReadyPlayer.PlayerNumber;
            return readyCheck.Station == task
                ? $"{task.DisplayName} · P{ready} ready, partner press to start (1/2)"
                : $"P{ready} is waiting at {readyCheck.Station.DisplayName}";
        }

        private void Awake()
        {
            if (!popupParent)
            {
                Debug.LogError($"{name}: popupParent is not assigned", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            GameEvents.InteractionFocusChanged += OnFocusChanged;
            GameEvents.TravelStarted += OnTravelStarted;
        }

        private void OnDisable()
        {
            GameEvents.InteractionFocusChanged -= OnFocusChanged;
            GameEvents.TravelStarted -= OnTravelStarted;
            readyCheck.Clear();
        }

        public bool Open(TaskDefinition task, InputReader input)
        {
            if (!isActiveAndEnabled || !GameContext.IsReady || !task || !task.PopupPrefab || !input || HasPopup(input))
                return false;

            if (active != null)
                return TryJoin(task, input);
            if (players && players.IsCoop)
                return OpenTogether(task, input);
            return OpenIndependent(task, input);
        }

        // Co-op: a station opens only when both players are at it and both pressed Interact.
        // The first to press owns the choice; the partner helps on a challenge or watches.
        private bool OpenTogether(TaskDefinition task, InputReader input)
        {
            if (IsOpen)
                return false;
            switch (readyCheck.Press(input, task, out var owner))
            {
                case ReadyCheckResult.Start:
                    break;
                case ReadyCheckResult.Busy:
                    return false;
                default:
                    return true;
            }

            if (requireHelper && IsChallenge(task.PopupPrefab))
            {
                if (OpenShared(task, owner) && active != null && active.Task == task)
                    TryJoin(task, input);
                return true;
            }

            return OpenIndependent(task, owner, input);
        }

        private void OnFocusChanged(PlayerInteractor actor, Interactable focus)
        {
            if (!actor || !readyCheck.IsReady(actor.Input))
                return;
            if (!(focus is TaskStation station) || station.Task != readyCheck.Station)
                readyCheck.Leave(actor.Input);
        }

        private void OnTravelStarted(TimeLayer target) => readyCheck.Clear();

        private bool OpenIndependent(TaskDefinition task, InputReader input, InputReader watcher = null)
        {
            var instance = Instantiate(task.PopupPrefab, popupParent);
            if (!instance.isActiveAndEnabled)
            {
                Destroy(instance.gameObject);
                return false;
            }

            int? current = GameContext.Run.TryGetChoice(task, out var option) ? option : null;
            CoopHelperPopup watcherPopup = null;
            PlacePopup(instance, input);
            popups.Add(input, instance);
            RefreshBackdrop();
            instance.Completed += OnCompleted;
            instance.Cancelled += Close;
            instance.Begin(task, current, input, players && players.IsCoop);
            if (HasPopup(input))
            {
                GameEvents.RaisePopupOpened(task, input);
                if (watcher)
                    watcherPopup = OpenWatcher(task, watcher, input, current, CancelBoth);
            }

            return true;

            void OnCompleted(int option)
            {
                Commit(task, option);
                Close();
            }

            void CancelBoth()
            {
                if (!HasPopup(input))
                    return;
                instance.Retire();
                Close();
            }

            void Close()
            {
                if (!popups.Remove(input))
                    return;
                RefreshBackdrop();
                instance.Completed -= OnCompleted;
                instance.Cancelled -= Close;
                Destroy(instance.gameObject);
                GameEvents.RaisePopupClosed(task, input);
                if (watcherPopup && popups.TryGetValue(watcher, out var shown) && shown == watcherPopup)
                {
                    Retire(watcher);
                    GameEvents.RaisePopupClosed(task, watcher);
                }
            }
        }

        // The partner's side of a co-op station without a helper challenge: a frozen "P1 is choosing" panel.
        // Esc there closes the station for both.
        private CoopHelperPopup OpenWatcher(TaskDefinition task, InputReader watcher, InputReader owner, int? current,
            Action cancelBoth)
        {
            if (!helperPopup)
                return null;
            var popup = Instantiate(helperPopup, popupParent);
            if (!popup.isActiveAndEnabled)
            {
                Destroy(popup.gameObject);
                return null;
            }

            PlacePopup(popup, watcher);
            popup.Configure(task.DisplayName, $"P{owner.PlayerNumber} is choosing\nEsc cancel");
            popups.Add(watcher, popup);
            RefreshBackdrop();
            popup.Cancelled += cancelBoth;
            popup.Begin(task, current, watcher, true);
            if (HasPopup(watcher))
                GameEvents.RaisePopupOpened(task, watcher);
            return popup;
        }

        private bool OpenShared(TaskDefinition task, InputReader owner)
        {
            // Open() already rejects an owner who has a popup. A partner on an independent popup
            // (the whiteboard) may finish it and then join as the helper.
            if (!helperPopup || !sharedCountdown)
                return false;
            int? current = GameContext.Run.TryGetChoice(task, out var option) ? option : null;
            var session = new ActiveSession(task, owner, current);
            active = session;
            if (task.PopupPrefab is ChallengePopup)
                Install(task.PopupPrefab, session, owner, selection => Pick(session, selection), true);
            else
                Pick(session, null);
            return true;
        }

        private bool TryJoin(TaskDefinition task, InputReader input)
        {
            var session = active;
            if (session.Task != task || session.Owner == input || !session.Progress.Join())
                return false;
            session.Helper = input;
            if (session.Progress.State == StationSessionState.Running)
                StartAttempt(session, true);
            else
                Wait(session, input, "Waiting for your partner to choose");
            return true;
        }

        private void Pick(ActiveSession session, int? selection)
        {
            var list = session.Task.PopupPrefab as ChallengePopup;
            bool needsChallenge = list == null || list.SettingsAt(selection.Value).Kind != ChallengeKind.None;
            if (!session.Progress.Pick(selection, needsChallenge))
                return;
            if (TryCommit(session))
                return;
            if (session.Progress.State == StationSessionState.Running)
                StartAttempt(session, true);
            else
            {
                int helperNumber = session.Owner == players.First ? 2 : 1;
                Wait(session, session.Owner, $"Waiting for P{helperNumber} to help");
            }
        }

        private void StartAttempt(ActiveSession session, bool startClock)
        {
            var taskPopup = session.Task.PopupPrefab;
            var list = taskPopup as ChallengePopup;
            var settings = list ? list.SettingsAt(session.Progress.SelectedOption.Value) : null;
            var dial = taskPopup as DialPopup;
            HelperChallenge profile = list ? settings.Helper : dial.Helper;
            if (profile == null || (profile.Kind != ChallengeKind.Mash &&
                profile.Kind != ChallengeKind.KeySequence && profile.Kind != ChallengeKind.HoldBalance) ||
                (profile.Kind == ChallengeKind.KeySequence && (!list || settings.Kind != ChallengeKind.KeySequence)))
            {
                Debug.LogError($"{name}: {session.Task.DisplayName} is missing valid helper settings", this);
                Cancel(session);
                return;
            }

            var owner = Install(taskPopup, session, session.Owner, option => OwnerFinished(session, option),
                selected: session.Progress.SelectedOption, configure: popup =>
                    (popup as ChallengePopup)?.AvoidInitialSequence(session.PreviousOwnerSequence));
            var sequence = (owner as ChallengePopup)?.ActiveSequence;
            if (!owner || active != session)
                return;
            string help = profile.Kind switch
            {
                ChallengeKind.Mash => "Mash E    Esc cancel",
                ChallengeKind.KeySequence => "Type your arrows    Esc cancel",
                _ => "Hold E to lift, release to fall    Esc cancel"
            };
            session.PreviousOwnerSequence = sequence;
            var helper = Install(helperPopup, session, session.Helper, _ => HelperFinished(session), configure: popup =>
                popup.Configure($"Helping P{session.Owner.PlayerNumber} at {session.Task.DisplayName}", help, profile,
                    sequence, session.PreviousHelperFirst));
            session.PreviousHelperFirst = helper?.FirstKey;

            if (startClock && active == session)
            {
                float ownerLimit = list ? settings.CoopTimeLimitSeconds : dial.CoopTimeLimitSeconds;
                float helperLimit = profile.TimeLimitSeconds;
                float limit = ownerLimit > 0f && helperLimit > 0f ? Mathf.Min(ownerLimit, helperLimit) :
                    Mathf.Max(ownerLimit, helperLimit);
                session.Countdown = Instantiate(sharedCountdown, popupParent);
                session.Countdown.Begin(limit, () => Timeout(session), () => StartAttempt(session, false));
            }
        }

        private void OwnerFinished(ActiveSession session, int option)
        {
            if (active == session && session.Progress.FinishOwner(option) && !TryCommit(session))
                Wait(session, session.Owner, "Waiting for your partner");
        }

        private void HelperFinished(ActiveSession session)
        {
            if (active == session && session.Progress.FinishHelper() && !TryCommit(session))
                Wait(session, session.Helper, "Waiting for your partner");
        }

        private void Timeout(ActiveSession session)
        {
            if (active != session || !session.Progress.Retry())
                return;
            Wait(session, session.Owner, "Resetting the attempt");
            Wait(session, session.Helper, "Resetting the attempt");
        }

        private void Wait(ActiveSession session, InputReader input, string message) =>
            Install(helperPopup, session, input, null, configure: popup =>
                popup.Configure(session.Task.DisplayName, message + "\nEsc cancel"));

        private T Install<T>(T prefab, ActiveSession session, InputReader input, Action<int> completed,
            bool pickOnly = false, int? selected = null, Action<T> configure = null) where T : TaskPopupBase
        {
            bool hadPopup = HasPopup(input);
            if (hadPopup) Retire(input);
            var instance = Instantiate(prefab, popupParent);
            if (!instance.isActiveAndEnabled)
            {
                Destroy(instance.gameObject);
                if (hadPopup) GameEvents.RaisePopupClosed(session.Task, input);
                Cancel(session);
                return null;
            }
            PlacePopup(instance, input);
            configure?.Invoke(instance);
            popups.Add(input, instance);
            RefreshBackdrop();
            if (completed != null) instance.Completed += completed;
            instance.Cancelled += () => Cancel(session);
            instance.BeginShared(session.Task, session.Current, input, pickOnly, selected);
            if (!hadPopup && HasPopup(input))
                GameEvents.RaisePopupOpened(session.Task, input);
            return instance;
        }

        private void PlacePopup(TaskPopupBase popup, InputReader input)
        {
            if (!players || !players.IsCoop || !(popup.transform is RectTransform rect))
                return;
            float side = input == players.First ? -1f : 1f;
            popup.HideBackdrop();
            rect.localScale *= coopPopupScale;
            rect.anchoredPosition += Vector2.right * (side * popupParent.rect.width * coopPopupOffset);
        }

        private void RefreshBackdrop()
        {
            if (!coopBackdrop)
                return;
            bool show = popups.Count != 0 && players && players.IsCoop;
            if (coopBackdrop.activeSelf != show)
                coopBackdrop.SetActive(show);
            if (show)
                coopBackdrop.transform.SetAsFirstSibling();
        }

        private bool TryCommit(ActiveSession session)
        {
            if (!session.Progress.TryTakeCommit(out int selected))
                return false;
            Commit(session.Task, selected);
            End(session);
            return true;
        }

        private static void Commit(TaskDefinition task, int option)
        {
            GameContext.Run.SetChoice(task, option);
            GameEvents.RaiseChoiceChanged(task, option);
        }

        private void Cancel(ActiveSession session)
        {
            if (active == session && session.Progress.Cancel()) End(session);
        }

        private void End(ActiveSession session)
        {
            active = null;
            if (session.Countdown) Destroy(session.Countdown.gameObject);
            if (HasPopup(session.Owner))
            {
                Retire(session.Owner);
                GameEvents.RaisePopupClosed(session.Task, session.Owner);
            }
            if (HasPopup(session.Helper))
            {
                Retire(session.Helper);
                GameEvents.RaisePopupClosed(session.Task, session.Helper);
            }
        }

        private void Retire(InputReader input)
        {
            var popup = popups[input];
            popups.Remove(input);
            RefreshBackdrop();
            popup.Retire();
            popup.gameObject.SetActive(false);
            Destroy(popup.gameObject);
        }

        private static bool IsChallenge(TaskPopupBase popup) => popup is ChallengePopup || popup is DialPopup;

        private void OnDestroy()
        {
            foreach (var instance in popups.Values)
                if (instance) Destroy(instance.gameObject);
            popups.Clear();
        }
    }
}
