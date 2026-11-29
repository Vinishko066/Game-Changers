using System;
using GameChangers.Core;
using GameChangers.Input;
using GameChangers.Player;
using TMPro;
using UnityEngine;

namespace GameChangers.UI
{
    public sealed class IntroScreen : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text premise;
        [SerializeField] private TMP_Text controls;
        [SerializeField] private TMP_Text hint;
        [SerializeField] private string titleText = "Game Changers";
        [SerializeField, TextArea] private string premiseText =
            "Two students. One hackathon room. Two times.\nEvery choice you make now changes the room in the future.";
        [SerializeField, TextArea] private string controlsText =
            "WASD / Arrows / Stick: move    E / A: interact    Esc / B: back\nNap on the pink beanbag to see the future.\nSubmit your project at the door.";
        [Tooltip("Optional. When both are set, players pick a student after choosing the mode.")]
        [SerializeField] private CharacterSelectScreen characterSelect;
        [SerializeField] private CharacterRoster roster;

        private InputReader input;
        private LocalPlayers players;
        private Action onStart;
        private bool coopSelected;
        private bool waiting;
        private bool startedOnGamepad;
        private bool selecting;

        private void Awake()
        {
            string missing = !root ? nameof(root) : !title ? nameof(title) : !premise ? nameof(premise) :
                !controls ? nameof(controls) : !hint ? nameof(hint) : null;
            if (missing != null)
            {
                Debug.LogError($"{name}: {missing} is not assigned", this);
                enabled = false;
                return;
            }

            root.SetActive(false);
        }

        public void Show(InputReader input, LocalPlayers players, Action onStart)
        {
            if (!isActiveAndEnabled || this.onStart != null)
                return;
            if (!input)
                throw new ArgumentNullException(nameof(input));

            this.onStart = onStart ?? throw new ArgumentNullException(nameof(onStart));
            this.input = input;
            this.players = players;
            coopSelected = false;
            waiting = false;
            title.text = titleText;
            premise.text = premiseText;
            controls.text = controlsText;
            root.SetActive(true);
            input.SubmitPressed += Submit;
            input.NavigatePerformed += Navigate;
            input.CancelPressed += Back;
            if (players)
            {
                players.MenuSubmit += GamepadSubmit;
                players.MenuNavigate += Navigate;
                players.MenuCancel += Back;
                players.DevicesChanged += Refresh;
                players.BeginMenu();
            }
            Refresh();
        }

        private void Submit() => Choose(false);

        private void Choose(bool gamepad)
        {
            if (waiting)
                return;
            GameEvents.RaiseUiCue(UiCue.Confirm);
            startedOnGamepad = gamepad;
            if (players && coopSelected)
            {
                waiting = true;
                Refresh();
            }
            else
                Finish();
        }

        private void GamepadSubmit()
        {
            if (!waiting)
                Choose(true);
            else if (players.JoinFromMenu())
            {
                GameEvents.RaiseUiCue(UiCue.Confirm);
                Finish();
            }
        }

        private void Navigate(Vector2 direction)
        {
            if (waiting || direction == Vector2.zero)
                return;
            bool previousSelection = coopSelected;
            coopSelected = Mathf.Abs(direction.y) >= Mathf.Abs(direction.x) ? direction.y < 0f : direction.x > 0f;
            if (coopSelected != previousSelection) GameEvents.RaiseUiCue(UiCue.Navigate);
            Refresh();
        }

        private void Back()
        {
            if (!waiting)
                return;
            GameEvents.RaiseUiCue(UiCue.Back);
            waiting = false;
            Refresh();
        }

        private void Refresh()
        {
            if (!players)
            {
                hint.text = "Press E to start";
                return;
            }
            controls.text = waiting ? controlsText :
                $"{(coopSelected ? "  " : "› ")}Single Player\n{(coopSelected ? "› " : "  ")}Co-op";
            if (waiting)
                hint.text = players.HasGamepad ? "Player 2: press A on a controller    Esc / B back" :
                    "Connect a controller    Esc / B back";
            else
                hint.text = "↑/↓ choose    E / A confirm";
        }

        private void Finish()
        {
            if (characterSelect && roster && roster.Count > 0 && !selecting)
            {
                // The mode is set (and P2 joined in co-op): pick students next. The gamepad menu stays on for it.
                selecting = true;
                UnsubscribeMenu();
                root.SetActive(false);
                characterSelect.Show(roster, input, players, players && players.IsCoop, OnPicked);
                if (characterSelect.IsOpen)
                    return;
                // A disabled select screen must not trap the players on the intro.
            }

            Complete();
        }

        private void OnPicked(CharacterDefinition first, CharacterDefinition second, bool pickedOnGamepad)
        {
            PartySelection.Set(first ? first.Id : null, second ? second.Id : null);
            if (pickedOnGamepad)
                startedOnGamepad = true;
            Complete();
        }

        private void Complete()
        {
            // Before Hide ends the menu: the solo setup still needs the gamepad that pressed A.
            if (players && !players.IsCoop)
                players.StartSolo(startedOnGamepad);
            var callback = onStart;
            Hide();
            callback?.Invoke();
        }

        private void OnDisable() => Hide();

        private void UnsubscribeMenu()
        {
            if (input)
            {
                input.SubmitPressed -= Submit;
                input.NavigatePerformed -= Navigate;
                input.CancelPressed -= Back;
            }
            if (players)
            {
                players.MenuSubmit -= GamepadSubmit;
                players.MenuNavigate -= Navigate;
                players.MenuCancel -= Back;
                players.DevicesChanged -= Refresh;
            }
        }

        private void Hide()
        {
            UnsubscribeMenu();
            selecting = false;
            if (players)
                players.EndMenu();

            input = null;
            players = null;
            onStart = null;
            if (root)
                root.SetActive(false);
        }
    }
}
