using System;
using System.Collections.Generic;
using GameChangers.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GameChangers.Input
{
    // PlayerInput must initialize and enable its default map before we select an input mode.
    [DefaultExecutionOrder(10)]
    [RequireComponent(typeof(PlayerInput))]
    public sealed class InputReader : MonoBehaviour
    {
        private const string PlayerMap = "Player";
        private const string UiMap = "UI";
        private const string DebugMap = "Debug";
        private const string MovePath = PlayerMap + "/Move";
        private const string InteractPath = PlayerMap + "/Interact";
        private const string NavigatePath = UiMap + "/Navigate";
        private const string SubmitPath = UiMap + "/Submit";
        private const string CancelPath = UiMap + "/Cancel";
        private const string ToggleOverlayPath = DebugMap + "/ToggleOverlay";
        private const string ResetProgressPath = DebugMap + "/ResetProgress";
        private const string SystemMap = "System";
        private const string QuitHoldPath = SystemMap + "/QuitHold";
        private const string ResetProgressComboPath = SystemMap + "/ResetProgressCombo";

        [SerializeField] private InputMode initialMode = InputMode.Gameplay;
        [SerializeField] private bool debugLog = false;

        private PlayerInput playerInput;
        private InputAction moveAction;
        private InputAction interactAction;
        private InputAction navigateAction;
        private InputAction submitAction;
        private InputAction cancelAction;
        private InputAction toggleOverlayAction;
        private InputAction resetProgressAction;
        private InputAction quitHoldAction;
        private InputAction resetProgressComboAction;
        private Vector2 previousMove;
        private Vector2 previousNavigation;
        private string lastScheme;
        private InputDevice lastDevice;

        public InputMode Mode { get; private set; }
        public int PlayerNumber => playerInput ? playerInput.playerIndex + 1 : 1;
        public ControlLayout Layout => (playerInput ? playerInput.currentControlScheme : null) switch
        {
            nameof(ControlLayout.Gamepad) => ControlLayout.Gamepad,
            nameof(ControlLayout.KeyboardLeft) => ControlLayout.KeyboardLeft,
            nameof(ControlLayout.KeyboardRight) => ControlLayout.KeyboardRight,
            _ => ControlLayout.Keyboard
        };
        public bool UsesGamepad => Layout == ControlLayout.Gamepad;
        public string InteractKey => ControlLabels.InteractKey(Layout);
        // The control behind the latest SubmitPressed, so the co-op lobby can tell the two keyboard sides apart.
        internal InputControl SubmitControl { get; private set; }
        public string DeviceLabel => playerInput && playerInput.devices.Count > 0 ? playerInput.devices[0].displayName : "Disconnected";
        public Vector2 Move => Mode == InputMode.Gameplay && playerInput.devices.Count > 0 ? previousMove : Vector2.zero;
        public Vector2 Navigate => Mode == InputMode.UI ? previousNavigation : Vector2.zero;
        public bool SubmitHeld => Mode == InputMode.UI && submitAction != null && submitAction.IsPressed();
        // The System map stays on in every mode and build, so a demo operator can always quit.
        public bool QuitHeld => quitHoldAction != null && quitHoldAction.enabled && quitHoldAction.IsPressed();

        public event Action InteractPressed;
        public event Action<Vector2> NavigatePerformed;
        public event Action SubmitPressed;
        public event Action SubmitReleased;
        public event Action CancelPressed;
        public event Action ToggleOverlayPressed;
        public event Action ResetProgressPressed;
        public event Action ResetProgressComboPressed;
        // Raised when the control scheme or the paired device changes, so prompts can relabel their keys.
        public event Action ControlsChanged;

        private void Awake()
        {
            playerInput = GetComponent<PlayerInput>();
            var actions = playerInput.actions;
            if (actions == null)
            {
                Debug.LogError($"{name}: PlayerInput actions is not assigned", this);
                enabled = false;
                return;
            }

            try
            {
                moveAction = actions.FindAction(MovePath, throwIfNotFound: true);
                interactAction = actions.FindAction(InteractPath, throwIfNotFound: true);
                navigateAction = actions.FindAction(NavigatePath, throwIfNotFound: true);
                submitAction = actions.FindAction(SubmitPath, throwIfNotFound: true);
                cancelAction = actions.FindAction(CancelPath, throwIfNotFound: true);
                toggleOverlayAction = actions.FindAction(ToggleOverlayPath, throwIfNotFound: true);
                resetProgressAction = actions.FindAction(ResetProgressPath, throwIfNotFound: true);
                quitHoldAction = actions.FindAction(QuitHoldPath, throwIfNotFound: true);
                resetProgressComboAction = actions.FindAction(ResetProgressComboPath, throwIfNotFound: true);
            }
            catch (KeyNotFoundException exception)
            {
                Debug.LogError($"{name}: {exception.Message}", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (resetProgressComboAction == null)
            {
                enabled = false;
                return;
            }

            moveAction.performed += OnMoveChanged;
            moveAction.canceled += OnMoveChanged;
            interactAction.performed += OnInteract;
            navigateAction.performed += OnNavigate;
            navigateAction.canceled += OnNavigateCanceled;
            submitAction.performed += OnSubmit;
            submitAction.canceled += OnSubmitReleased;
            cancelAction.performed += OnCancel;
            toggleOverlayAction.performed += OnToggleOverlay;
            resetProgressAction.performed += OnResetProgress;
            resetProgressComboAction.performed += OnResetProgressCombo;

            SetMode(initialMode);
            if (Debug.isDebugBuild)
                toggleOverlayAction.actionMap.Enable();
            quitHoldAction.actionMap.Enable();
        }

        private void OnDisable()
        {
            if (resetProgressComboAction == null)
                return;

            moveAction.performed -= OnMoveChanged;
            moveAction.canceled -= OnMoveChanged;
            interactAction.performed -= OnInteract;
            navigateAction.performed -= OnNavigate;
            navigateAction.canceled -= OnNavigateCanceled;
            submitAction.performed -= OnSubmit;
            submitAction.canceled -= OnSubmitReleased;
            cancelAction.performed -= OnCancel;
            toggleOverlayAction.performed -= OnToggleOverlay;
            resetProgressAction.performed -= OnResetProgress;
            resetProgressComboAction.performed -= OnResetProgressCombo;

            toggleOverlayAction.actionMap.Disable();
            quitHoldAction.actionMap.Disable();
            if (playerInput)
                playerInput.currentActionMap = null;
            Mode = InputMode.None;
            previousMove = Vector2.zero;
            previousNavigation = Vector2.zero;
        }

        // Polled, because PlayerInput only reports control changes through its configured notification
        // behavior, and a solo player may switch devices at any frame.
        private void Update()
        {
            string scheme = playerInput.currentControlScheme;
            InputDevice device = playerInput.devices.Count > 0 ? playerInput.devices[0] : null;
            if (scheme == lastScheme && device == lastDevice)
                return;

            lastScheme = scheme;
            lastDevice = device;
            ControlsChanged?.Invoke();
        }

        public void SetMode(InputMode mode)
        {
            if (!isActiveAndEnabled || !playerInput || !playerInput.isActiveAndEnabled)
                return;

            Mode = mode;
            switch (mode)
            {
                case InputMode.Gameplay:
                    if (playerInput.currentActionMap != moveAction.actionMap || !moveAction.enabled)
                        playerInput.SwitchCurrentActionMap(PlayerMap);
                    break;
                case InputMode.UI:
                    if (playerInput.currentActionMap != navigateAction.actionMap || !navigateAction.enabled)
                        playerInput.SwitchCurrentActionMap(UiMap);
                    break;
                default:
                    playerInput.currentActionMap = null;
                    break;
            }
        }

        private void OnMoveChanged(InputAction.CallbackContext context)
        {
            var value = context.ReadValue<Vector2>();
            if (value == previousMove)
                return;

            previousMove = value;
            if (debugLog)
                Debug.Log($"Move {value}", this);
        }

        private void OnNavigate(InputAction.CallbackContext context)
        {
            var value = context.ReadValue<Vector2>();
            if (value == previousNavigation)
                return;

            previousNavigation = value;
            if (value == Vector2.zero)
                return;

            if (debugLog)
                Debug.Log($"{nameof(NavigatePerformed)} {value}", this);
            NavigatePerformed?.Invoke(value);
        }

        private void OnNavigateCanceled(InputAction.CallbackContext context)
        {
            previousNavigation = Vector2.zero;
        }

        private void OnInteract(InputAction.CallbackContext context) =>
            RaisePressed(InteractPressed, nameof(InteractPressed));

        private void OnSubmit(InputAction.CallbackContext context)
        {
            SubmitControl = context.control;
            RaisePressed(SubmitPressed, nameof(SubmitPressed));
        }

        private void OnSubmitReleased(InputAction.CallbackContext context) =>
            RaisePressed(SubmitReleased, nameof(SubmitReleased));

        private void OnCancel(InputAction.CallbackContext context) =>
            RaisePressed(CancelPressed, nameof(CancelPressed));

        private void OnToggleOverlay(InputAction.CallbackContext context) =>
            RaisePressed(ToggleOverlayPressed, nameof(ToggleOverlayPressed));

        private void OnResetProgressCombo(InputAction.CallbackContext context) =>
            RaisePressed(ResetProgressComboPressed, nameof(ResetProgressComboPressed));

        private void OnResetProgress(InputAction.CallbackContext context) =>
            RaisePressed(ResetProgressPressed, nameof(ResetProgressPressed));

        private void RaisePressed(Action pressed, string eventName)
        {
            if (debugLog)
                Debug.Log(eventName, this);
            pressed?.Invoke();
        }

        [ContextMenu("Debug/Set Mode Gameplay")]
        private void SetGameplayMode() => SetMode(InputMode.Gameplay);

        [ContextMenu("Debug/Set Mode UI")]
        private void SetUiMode() => SetMode(InputMode.UI);
    }
}
