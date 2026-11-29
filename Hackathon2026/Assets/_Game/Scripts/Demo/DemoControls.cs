using System;
using GameChangers.Core;
using GameChangers.Endings;
using GameChangers.Flow;
using GameChangers.Input;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GameChangers.Demo
{
    // Operator controls for a demo laptop: hold Esc (or Start) to go back to the main menu, Ctrl+Shift+F9 to reset found endings.
    // They work in release builds, where the F1/F9 debug tools are off.
    public sealed class DemoControls : MonoBehaviour
    {
        [SerializeField] private LocalPlayers players;
        [SerializeField] private GameFlowController flow;
        [Tooltip("The hold bar: \"Hold Esc / Start: main menu\".")]
        [SerializeField] private GameObject quitRoot;
        [SerializeField] private Image quitFill;
        [SerializeField] private TMP_Text toast;
        [SerializeField, Min(0.5f)] private float holdSeconds = 2f;
        [Tooltip("The bar appears only after this long, so a normal Esc tap does not flash it.")]
        [SerializeField, Min(0f)] private float showAfterSeconds = 0.3f;
        [SerializeField, Min(0.1f)] private float toastSeconds = 2f;
        [SerializeField] private string resetText = "Ending progress reset";
        [Tooltip("In builds the cursor shows while the mouse is in use and hides again after it rests.")]
        [SerializeField] private bool hideCursorInBuilds = true;
        [SerializeField, Min(0.5f)] private float cursorIdleSeconds = 3f;

        private HoldTimer quitTimer;
        private InputReader comboReader;
        private float toastRemaining;
        private float cursorIdle;

        public event Action MenuRequested;

        public float QuitProgress => quitTimer?.Progress ?? 0f;

        private void Awake()
        {
            string missing = !players ? nameof(players) : !flow ? nameof(flow) : !quitRoot ? nameof(quitRoot) : !quitFill ? nameof(quitFill) :
                !toast ? nameof(toast) : null;
            if (missing != null)
            {
                Debug.LogError($"{name}: {missing} is not assigned", this);
                enabled = false;
                return;
            }

            quitTimer = new HoldTimer(holdSeconds);
            quitRoot.SetActive(false);
            toast.gameObject.SetActive(false);
            cursorIdle = cursorIdleSeconds;
            if (hideCursorInBuilds && !Application.isEditor)
                Cursor.visible = false;
        }

        private void OnEnable()
        {
            if (!players || !players.First)
                return;
            comboReader = players.First;
            comboReader.ResetProgressComboPressed += ResetProgress;
        }

        private void OnDisable()
        {
            if (comboReader)
                comboReader.ResetProgressComboPressed -= ResetProgress;
            comboReader = null;
        }

        private void Update()
        {
            float delta = Time.unscaledDeltaTime;
            // Only in a run: on the main menu itself there is nowhere to go back to, so the hold does nothing.
            bool held = flow.CanReturnToMenu && (IsHeld(players.First) || IsHeld(players.Second));
            if (quitTimer.Tick(held, delta))
                ReturnToMenu();

            bool showBar = held && !quitTimer.IsComplete && quitTimer.Held >= showAfterSeconds;
            if (quitRoot.activeSelf != showBar)
                quitRoot.SetActive(showBar);
            if (showBar)
                quitFill.fillAmount = quitTimer.Progress;

            if (toastRemaining > 0f)
            {
                toastRemaining -= delta;
                if (toastRemaining <= 0f)
                    toast.gameObject.SetActive(false);
            }

            if (hideCursorInBuilds && !Application.isEditor)
                UpdateCursor(delta);
        }

        // The menus have mouse buttons, so the cursor comes back whenever the mouse moves or clicks.
        private void UpdateCursor(float delta)
        {
            var mouse = Mouse.current;
            bool used = mouse != null && (mouse.delta.ReadValue().sqrMagnitude > 0f || mouse.leftButton.isPressed);
            cursorIdle = used ? 0f : cursorIdle + delta;
            bool visible = cursorIdle < cursorIdleSeconds;
            if (Cursor.visible != visible)
                Cursor.visible = visible;
        }

        private static bool IsHeld(InputReader reader) => reader && reader.QuitHeld;

        private void ResetProgress()
        {
            if (!GameContext.IsReady)
                return;
            EndingProgress.ResetAll(GameContext.Config.AllEndings);
            toast.text = resetText;
            toast.gameObject.SetActive(true);
            toastRemaining = toastSeconds;
        }

        // The game never closes from the pad or keyboard during a demo; Alt+F4 still closes the window.
        private void ReturnToMenu()
        {
            MenuRequested?.Invoke();
            flow.ReturnToMainMenu();
        }
    }
}
