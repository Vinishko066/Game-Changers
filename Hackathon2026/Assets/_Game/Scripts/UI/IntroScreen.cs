using System;
using GameChangers.Core;
using GameChangers.Input;
using GameChangers.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameChangers.UI
{
    public sealed class IntroScreen : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Image logo;
        [SerializeField] private TMP_Text premise;
        [SerializeField] private TMP_Text controls;
        [SerializeField] private TMP_Text hint;
        [SerializeField, TextArea] private string premiseText =
            "Five students. One hackathon room. Two times.\nEvery choice you make now changes the room in the future.";
        [SerializeField, TextArea] private string controlsText =
            "WASD / Arrows / Stick: move    E / A: interact    Esc / B: back\nNap on the pink beanbag to see the future: only 2 naps per run!\nSubmit your project at the door.";
        [SerializeField, TextArea] private string sharedKeyboardText =
            "Sharing one keyboard: WASD + E, Esc back  ·  Arrows + Enter, Backspace back";
        [Tooltip("Optional. When both are set, players pick a student after choosing the mode.")]
        [SerializeField] private CharacterSelectScreen characterSelect;
        [SerializeField] private CharacterRoster roster;
        [SerializeField] private Button[] modeButtons;
        [SerializeField] private EndingGallery gallery;
        [SerializeField] private Button waitingBackButton;

        private enum MenuChoice { Solo, Coop, Endings }
        private enum MenuSource { Mouse, Keyboard, Gamepad }
        private static readonly Color SelectedColor = new Color32(108, 72, 166, 255);
        private static readonly Color RestingColor = new Color32(48, 36, 73, 255);

        private InputReader input;
        private LocalPlayers players;
        private Action onStart;
        private MenuChoice selection;
        private bool waiting;
        private bool startedOnGamepad;
        private bool selecting;

        private void Awake()
        {
            string missing = !root ? nameof(root) : !logo ? nameof(logo) : !premise ? nameof(premise) :
                !controls ? nameof(controls) : !hint ? nameof(hint) : !gallery ? nameof(gallery) :
                !waitingBackButton ? nameof(waitingBackButton) :
                modeButtons == null || modeButtons.Length != 3 || Array.Exists(modeButtons, button => !button)
                    ? nameof(modeButtons) : null;
            if (missing != null)
            {
                Debug.LogError($"{name}: {missing} is not assigned", this);
                enabled = false;
                return;
            }

            root.SetActive(false);
            gallery.BackRequested += Back;
            waitingBackButton.onClick.AddListener(Back);
            for (int index = 0; index < modeButtons.Length; index++)
            {
                var choice = (MenuChoice)index;
                modeButtons[index].onClick.AddListener(() => ClickChoice(choice));
            }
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
            selection = MenuChoice.Solo;
            waiting = false;
            premise.text = premiseText;
            controls.text = controlsText + "\n" + sharedKeyboardText;
            root.SetActive(true);
            SubscribeMenu();
            Refresh();
        }

        private void SubscribeMenu()
        {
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
        }

        private void Submit()
        {
            if (waiting)
                AfterSeat(players.SeatFromKeyboard());
            else
                Choose(MenuSource.Keyboard);
        }

        private void ClickChoice(MenuChoice choice)
        {
            if (waiting || gallery.IsOpen)
                return;

            selection = choice;
            Choose(MenuSource.Mouse);
        }

        private void Choose(MenuSource source)
        {
            if (waiting || gallery.IsOpen)
                return;

            if (selection == MenuChoice.Endings)
            {
                if (GameContext.Config)
                {
                    GameEvents.RaiseUiCue(UiCue.Confirm);
                    gallery.Show(GameContext.Config.AllEndings);
                    Refresh();
                }
                return;
            }

            GameEvents.RaiseUiCue(UiCue.Confirm);
            startedOnGamepad = source == MenuSource.Gamepad;
            if (players && selection == MenuChoice.Coop)
            {
                waiting = true;
                // Whoever picked Co-op is P1. A mouse click seats nobody, so both players press a button.
                players.OpenLobby();
                if (source == MenuSource.Keyboard) players.SeatFromKeyboard();
                else if (source == MenuSource.Gamepad) players.SeatFromGamepad();
                Refresh();
            }
            else
                Finish();
        }

        private void GamepadSubmit()
        {
            if (waiting)
                AfterSeat(players.SeatFromGamepad());
            else
                Choose(MenuSource.Gamepad);
        }

        private void AfterSeat(bool seated)
        {
            if (!seated)
                return;
            GameEvents.RaiseUiCue(UiCue.Confirm);
            if (players.IsCoop)
                Finish();
            else
                Refresh();
        }

        private void Navigate(Vector2 direction)
        {
            if (waiting || gallery.IsOpen || direction == Vector2.zero)
                return;

            bool forward = Mathf.Abs(direction.y) >= Mathf.Abs(direction.x) ? direction.y < 0f : direction.x > 0f;
            int lastChoice = GameContext.Config ? (int)MenuChoice.Endings : players ? (int)MenuChoice.Coop : 0;
            var next = (MenuChoice)Mathf.Clamp((int)selection + (forward ? 1 : -1), 0, lastChoice);
            if (next == selection)
                return;

            selection = next;
            GameEvents.RaiseUiCue(UiCue.Navigate);
            Refresh();
        }

        private void Back()
        {
            if (!waiting && !gallery.IsOpen)
                return;

            GameEvents.RaiseUiCue(UiCue.Back);
            gallery.Hide();
            waiting = false;
            Refresh();
        }

        private void Refresh()
        {
            bool showMenu = !gallery.IsOpen;
            logo.gameObject.SetActive(showMenu);
            premise.gameObject.SetActive(showMenu);
            hint.gameObject.SetActive(showMenu);
            controls.gameObject.SetActive(showMenu && waiting);
            waitingBackButton.gameObject.SetActive(showMenu && waiting);
            for (int index = 0; index < modeButtons.Length; index++)
            {
                var button = modeButtons[index];
                button.gameObject.SetActive(showMenu && !waiting);
                button.interactable = index == (int)MenuChoice.Solo ||
                    (index == (int)MenuChoice.Coop ? players != null : GameContext.Config != null);
                button.image.color = index == (int)selection ? SelectedColor : RestingColor;
            }

            if (waiting)
                hint.text = players.LobbyLayout switch
                {
                    null => "Player 1: press E, Enter, or A on a controller",
                    ControlLayout.Gamepad => "Player 2: press A on another controller, or E / Enter on the keyboard",
                    ControlLayout.KeyboardRight => "Player 2: press A on a controller, or E on the keyboard",
                    _ => "Player 2: press A on a controller, or Enter on the keyboard"
                };
            else
                hint.text = "↑ / ↓ Choose     E / A Select";
        }

        private void Finish()
        {
            if (characterSelect && roster && roster.Count > 0 && !selecting)
            {
                // The mode is set (and P2 joined in co-op): pick students next. The gamepad menu stays on for it.
                selecting = true;
                UnsubscribeMenu();
                root.SetActive(false);
                characterSelect.Show(roster, input, players, players && players.IsCoop, OnPicked, ReturnFromCharacterSelect);
                if (characterSelect.IsOpen)
                    return;
                // A disabled select screen must not trap the players on the intro.
            }

            Complete();
        }

        private void ReturnFromCharacterSelect()
        {
            players?.CancelMenuJoin();
            selecting = false;
            waiting = false;
            startedOnGamepad = false;
            root.SetActive(true);
            SubscribeMenu();
            Refresh();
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

        private void OnDestroy()
        {
            if (gallery)
                gallery.BackRequested -= Back;
            if (waitingBackButton)
                waitingBackButton.onClick.RemoveListener(Back);
        }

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
            if (gallery)
                gallery.Hide();
            if (root)
                root.SetActive(false);
        }
    }
}
