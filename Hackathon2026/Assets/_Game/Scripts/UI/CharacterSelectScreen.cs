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
    // Co-op: P1 uses the keyboard, P2 the gamepad, and they cannot take the same student.
    public sealed class CharacterSelectScreen : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text hint;
        [SerializeField] private Image[] portraits;
        [SerializeField] private TMP_Text[] names;
        [SerializeField] private GameObject[] firstMarkers;
        [SerializeField] private GameObject[] secondMarkers;
        [SerializeField] private string titleText = "Who are you?";

        private CharacterRoster roster;
        private InputReader keyboard;
        private LocalPlayers players;
        private bool coop;
        private Action<CharacterDefinition, CharacterDefinition, bool> onDone;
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
            string missing = !root ? nameof(root) : !title ? nameof(title) : !hint ? nameof(hint) :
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
        }

        public void Show(CharacterRoster characters, InputReader keyboardPlayer, LocalPlayers localPlayers, bool twoPlayers,
            Action<CharacterDefinition, CharacterDefinition, bool> done)
        {
            if (!isActiveAndEnabled || IsOpen)
                return;
            roster = characters ? characters : throw new ArgumentNullException(nameof(characters));
            keyboard = keyboardPlayer ? keyboardPlayer : throw new ArgumentNullException(nameof(keyboardPlayer));
            onDone = done ?? throw new ArgumentNullException(nameof(done));
            players = localPlayers;
            coop = twoPlayers && players;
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
            keyboard.NavigatePerformed += KeyboardNavigate;
            keyboard.SubmitPressed += KeyboardSubmit;
            keyboard.CancelPressed += KeyboardCancel;
            if (players)
            {
                players.MenuNavigate += GamepadNavigate;
                players.MenuSubmit += GamepadSubmit;
                players.MenuCancel += GamepadCancel;
            }
            Refresh();
        }

        private void KeyboardNavigate(Vector2 direction) => Move(first, second, direction);
        private void KeyboardSubmit() => Confirm(first, second);
        private void KeyboardCancel() => Undo(first);

        // In single player the gamepad drives P1's cursor; in co-op it belongs to P2.
        private void GamepadNavigate(Vector2 direction)
        {
            if (coop) Move(second, first, direction);
            else Move(first, second, direction);
        }

        private void GamepadSubmit()
        {
            if (coop) Confirm(second, first);
            else
            {
                usedGamepad = true;
                Confirm(first, second);
            }
        }

        private void GamepadCancel() => Undo(coop ? second : first);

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

        private void Undo(Cursor cursor)
        {
            if (!IsOpen || !cursor.Confirmed)
                return;
            cursor.Confirmed = false;
            GameEvents.RaiseUiCue(UiCue.Back);
            Refresh();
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
                ? "P1: ←/→ choose, E confirm    P2: ←/→ choose, A confirm    Esc / B undo"
                : "←/→ choose    E / A confirm";
        }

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

        private void Hide()
        {
            if (keyboard)
            {
                keyboard.NavigatePerformed -= KeyboardNavigate;
                keyboard.SubmitPressed -= KeyboardSubmit;
                keyboard.CancelPressed -= KeyboardCancel;
            }
            if (players)
            {
                players.MenuNavigate -= GamepadNavigate;
                players.MenuSubmit -= GamepadSubmit;
                players.MenuCancel -= GamepadCancel;
            }

            keyboard = null;
            players = null;
            onDone = null;
            if (root)
                root.SetActive(false);
        }
    }
}
