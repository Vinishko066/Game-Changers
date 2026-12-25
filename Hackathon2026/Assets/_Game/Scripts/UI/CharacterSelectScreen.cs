using System;
using GameChangers.Core;
using GameChangers.Input;
using GameChangers.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameChangers.UI
{
    // Pick a student after choosing the mode. Single player: keyboard or gamepad move P1's cursor.
    // Co-op: each player moves their own cursor on their own device, and they cannot take the same student.
    public sealed class CharacterSelectScreen : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text hint;
        [SerializeField] private Button backButton;
        [SerializeField] private Image[] portraits;
        [SerializeField] private TMP_Text[] names;
        [SerializeField] private GameObject[] firstMarkers;
        [SerializeField] private GameObject[] secondMarkers;
        [SerializeField] private string titleText = "Who are you?";

        private const string NapHint =
            "<color=#EDE5F5><b>Pink beanbag:</b> nap to see the Future. <color=#FFD54A><b>Only 2 naps per run!</b></color></color>";

        private const string SoloHint =
            "Arrows / D-pad: choose student   ·   E / gamepad A: confirm\n" +
            "WASD / arrows / stick / D-pad: move   ·   E / gamepad A: interact\n" +
            "<color=#EDE5F5><b>Pink beanbag:</b> nap to see the Future. <color=#FFD54A><b>Only 2 naps per run!</b></color>\n" +
            "<b>Door:</b> submit your project after all required tasks.</color>";

        private CharacterRoster roster;
        private InputReader firstReader;
        private InputReader secondReader;
        private LocalPlayers players;
        private bool coop;
        private Action<CharacterDefinition, CharacterDefinition, bool> onDone;
        private Action onBack;
        private readonly Cursor first = new Cursor();
        private readonly Cursor second = new Cursor();
        private bool usedGamepad;

        private sealed class Cursor
        {
            public int Index;
            public bool Confirmed;
        }

        public bool IsOpen => onDone != null;

        private void Awake()
        {
            string missing = !root ? nameof(root) : !title ? nameof(title) : !hint ? nameof(hint) : !backButton ? nameof(backButton) :
                portraits == null || names == null || firstMarkers == null || secondMarkers == null ? "slots" : null;
            if (missing == null && (names.Length != portraits.Length || firstMarkers.Length != portraits.Length ||
                secondMarkers.Length != portraits.Length || Array.Exists(portraits, p => !p) ||
                Array.Exists(names, n => !n) || Array.Exists(firstMarkers, m => !m) || Array.Exists(secondMarkers, m => !m)))
                missing = "slots";
            if (missing != null)
            {
                Debug.LogError($"{name}: {missing} is not assigned", this);
                enabled = false;
                return;
            }

            root.SetActive(false);
            backButton.onClick.AddListener(Back);
        }

        public void Show(CharacterRoster characters, InputReader firstPlayer, LocalPlayers localPlayers, bool twoPlayers,
            Action<CharacterDefinition, CharacterDefinition, bool> done, Action back)
        {
            if (!isActiveAndEnabled || IsOpen)
                return;
            roster = characters ? characters : throw new ArgumentNullException(nameof(characters));
            firstReader = firstPlayer ? firstPlayer : throw new ArgumentNullException(nameof(firstPlayer));
            onDone = done ?? throw new ArgumentNullException(nameof(done));
            onBack = back ?? throw new ArgumentNullException(nameof(back));
            players = localPlayers;
            secondReader = twoPlayers && players ? players.Second : null;
            coop = secondReader;
            usedGamepad = false;

            int count = Mathf.Min(roster.Count, portraits.Length);
            int previousFirst = roster.IndexOf(roster.Find(PartySelection.FirstId));
            int previousSecond = roster.IndexOf(roster.Find(PartySelection.SecondId));
            first.Index = previousFirst >= 0 && previousFirst < count ? previousFirst : 0;
            first.Confirmed = false;
            second.Index = previousSecond >= 0 && previousSecond < count && previousSecond != first.Index
                ? previousSecond : Next(first.Index, 1, first.Index);
            second.Confirmed = false;
            for (int index = 0; index < portraits.Length; index++)
            {
                bool used = index < count;
                portraits[index].transform.parent.gameObject.SetActive(used);
                if (!used) continue;
                portraits[index].sprite = roster.Characters[index].Idle;
                portraits[index].preserveAspect = true;
                names[index].text = roster.Characters[index].DisplayName;
            }

            title.text = titleText;
            root.SetActive(true);
            firstReader.NavigatePerformed += FirstNavigate;
            firstReader.SubmitPressed += FirstSubmit;
            firstReader.CancelPressed += Back;
            if (coop)
            {
                secondReader.SetMode(InputMode.UI);
                secondReader.NavigatePerformed += SecondNavigate;
                secondReader.SubmitPressed += SecondSubmit;
                secondReader.CancelPressed += Back;
            }
            else if (players)
            {
                players.MenuNavigate += FirstNavigate;
                players.MenuSubmit += GamepadSubmit;
                players.MenuCancel += Back;
            }
            Refresh();
        }

        private void FirstNavigate(Vector2 direction) => Move(first, second, direction);
        private void FirstSubmit() => Confirm(first, second);
        private void SecondNavigate(Vector2 direction) => Move(second, first, direction);
        private void SecondSubmit() => Confirm(second, first);

        // Single player only: any gamepad may also drive P1's cursor.
        private void GamepadSubmit()
        {
            usedGamepad = true;
            FirstSubmit();
        }

        private void Move(Cursor cursor, Cursor other, Vector2 direction)
        {
            if (!IsOpen || cursor.Confirmed || direction == Vector2.zero)
                return;
            int step = Mathf.Abs(direction.x) >= Mathf.Abs(direction.y)
                ? (direction.x > 0f ? 1 : -1)
                : (direction.y < 0f ? 1 : -1);
            int blocked = coop && other.Confirmed ? other.Index : -1;
            int next = Next(cursor.Index, step, blocked);
            if (next == cursor.Index)
                return;
            cursor.Index = next;
            GameEvents.RaiseUiCue(UiCue.Navigate);
            Refresh();
        }

        private void Confirm(Cursor cursor, Cursor other)
        {
            if (!IsOpen || cursor.Confirmed || (coop && other.Confirmed && other.Index == cursor.Index))
                return;
            cursor.Confirmed = true;
            GameEvents.RaiseUiCue(UiCue.Confirm);
            // The partner's free cursor moves off a student who was just taken.
            if (coop && !other.Confirmed && other.Index == cursor.Index)
                other.Index = Next(other.Index, 1, cursor.Index);
            Refresh();
            if (first.Confirmed && (!coop || second.Confirmed))
                Finish();
        }

        private void Back()
        {
            if (!IsOpen)
                return;

            var callback = onBack;
            GameEvents.RaiseUiCue(UiCue.Back);
            Hide();
            callback();
        }

        private int Next(int from, int step, int blocked)
        {
            int count = Mathf.Min(roster.Count, portraits.Length);
            int index = from;
            for (int tries = 0; tries < count; tries++)
            {
                index = (index + step + count) % count;
                if (index != blocked)
                    return index;
            }
            return from;
        }

        private void Refresh()
        {
            int count = Mathf.Min(roster.Count, portraits.Length);
            for (int index = 0; index < count; index++)
            {
                firstMarkers[index].SetActive(first.Index == index);
                secondMarkers[index].SetActive(coop && second.Index == index);
                SetMarkerLabel(firstMarkers[index], first.Confirmed ? "P1 READY" : "P1");
                SetMarkerLabel(secondMarkers[index], second.Confirmed ? "P2 READY" : "P2");
            }

            hint.text = coop
                ? $"P1: {ChooseHint(firstReader)}    P2: {ChooseHint(secondReader)}\n{NapHint}"
                : SoloHint;
        }

        private static string ChooseHint(InputReader reader) =>
            ControlLabels.Format("←/→ choose, E confirm", reader.Layout);

        private static void SetMarkerLabel(GameObject marker, string text)
        {
            var label = marker.GetComponentInChildren<TMP_Text>(true);
            if (label) label.text = text;
        }

        private void Finish()
        {
            var done = onDone;
            var picked = roster.Characters[first.Index];
            var partner = coop ? roster.Characters[second.Index] : null;
            bool gamepad = usedGamepad;
            Hide();
            done?.Invoke(picked, partner, gamepad);
        }

        private void OnDisable() => Hide();

        private void OnDestroy()
        {
            if (backButton)
                backButton.onClick.RemoveListener(Back);
        }

        private void Hide()
        {
            if (firstReader)
            {
                firstReader.NavigatePerformed -= FirstNavigate;
                firstReader.SubmitPressed -= FirstSubmit;
                firstReader.CancelPressed -= Back;
            }
            if (secondReader)
            {
                secondReader.NavigatePerformed -= SecondNavigate;
                secondReader.SubmitPressed -= SecondSubmit;
                secondReader.CancelPressed -= Back;
            }
            if (players)
            {
                players.MenuNavigate -= FirstNavigate;
                players.MenuSubmit -= GamepadSubmit;
                players.MenuCancel -= Back;
            }

            firstReader = null;
            secondReader = null;
            players = null;
            onDone = null;
            onBack = null;
            if (root)
                root.SetActive(false);
        }
    }
}
