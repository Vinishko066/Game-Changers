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
        private const string GamepadScheme = "Gamepad";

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
        private Vector2 previousMove;
        private Vector2 previousNavigation;
        private string lastScheme;
        private InputDevice lastDevice;

        public InputMode Mode { get; private set; }
        public int PlayerNumber => playerInput ? playerInput.playerIndex + 1 : 1;
        public bool UsesGamepad => playerInput && playerInput.currentControlScheme == GamepadScheme;
        public string InteractKey => UsesGamepad ? "A" : "E";
        public string DeviceLabel => playerInput && playerInput.devices.Count > 0 ? playerInput.devices[0].displayName : "Disconnected";
        public Vector2 Move => Mode == InputMode.Gameplay && playerInput.devices.Count > 0 ? previousMove : Vector2.zero;
        public Vector2 Navigate => Mode == InputMode.UI ? previousNavigation : Vector2.zero;
        public bool SubmitHeld => Mode == InputMode.UI && submitAction != null && submitAction.IsPressed();

        public event Action InteractPressed;
        public event Action<Vector2> NavigatePerformed;
        public event Action SubmitPressed;
        public event Action SubmitReleased;
        public event Action CancelPressed;
        public event Action ToggleOverlayPressed;
        public event Action ResetProgressPressed;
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
            }
            catch (KeyNotFoundException exception)
            {
                Debug.LogError($"{name}: {exception.Message}", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (resetProgressAction == null)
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

            SetMode(initialMode);
            if (Debug.isDebugBuild)
                toggleOverlayAction.actionMap.Enable();
        }

        private void OnDisable()
        {
            if (resetProgressAction == null)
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

            toggleOverlayAction.actionMap.Disable();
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

        private void OnSubmit(InputAction.CallbackContext context) =>
            RaisePressed(SubmitPressed, nameof(SubmitPressed));

        private void OnSubmitReleased(InputAction.CallbackContext context) =>
            RaisePressed(SubmitReleased, nameof(SubmitReleased));

        private void OnCancel(InputAction.CallbackContext context) =>
            RaisePressed(CancelPressed, nameof(CancelPressed));

        private void OnToggleOverlay(InputAction.CallbackContext context) =>
            RaisePressed(ToggleOverlayPressed, nameof(ToggleOverlayPressed));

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
