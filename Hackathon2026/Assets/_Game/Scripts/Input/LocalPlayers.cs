using System;
using GameChangers.CameraRig;
using GameChangers.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GameChangers.Input
{
    public sealed class LocalPlayers : MonoBehaviour
    {
        [SerializeField] private InputReader keyboardPlayer;
        [SerializeField] private PlayerInput playerTwoPrefab;
        [SerializeField] private CameraFollow sharedCamera;
        [SerializeField] private Vector2 secondSpawnOffset = new Vector2(0.8f, 0f);

        private static Gamepad restartDevice;
        private InputActionAsset menuActions;
        private PlayerInput secondInput;
        private Gamepad menuGamepad;
        private InputReader second;

        public InputReader First => keyboardPlayer;
        public InputReader Second => second;
        public bool IsCoop => second;
        public bool HasGamepad => Gamepad.all.Count > 0;
        public string ConnectionMessage => secondInput && secondInput.devices.Count == 0
            ? "P2 controller disconnected. Reconnect to continue." : string.Empty;
        public event Action<Vector2> MenuNavigate;
        public event Action MenuCancel;
        public event Action MenuSubmit;
        public event Action DevicesChanged;

        private void OnEnable() => InputSystem.onDeviceChange += OnDeviceChange;
        private void OnDisable()
        {
            InputSystem.onDeviceChange -= OnDeviceChange;
            EndMenu();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ClearRestart() => restartDevice = null;

        public void PrepareKeyboard()
        {
            var input = keyboardPlayer.GetComponent<PlayerInput>();
            input.neverAutoSwitchControlSchemes = true;
            if (Keyboard.current != null && (input.currentControlScheme != "Keyboard" || input.devices.Count == 0))
                input.SwitchCurrentControlScheme("Keyboard", Keyboard.current);
        }

        public void BeginMenu()
        {
            if (menuActions)
                return;
            var source = keyboardPlayer.GetComponent<PlayerInput>().actions;
            menuActions = Instantiate(source);
            menuActions.devices = null;
            menuActions.bindingMask = InputBinding.MaskByGroup("Gamepad");
            var map = menuActions.FindActionMap("UI", true);
            map.FindAction("Navigate", true).performed += OnNavigate;
            map.FindAction("Cancel", true).performed += OnCancel;
            map.FindAction("Submit", true).performed += OnSubmit;
            map.Enable();
        }

        public void EndMenu()
        {
            if (!menuActions)
                return;
            menuActions.Disable();
            Destroy(menuActions);
            menuActions = null;
            menuGamepad = null;
        }

        public bool JoinFromMenu() => Join(menuGamepad);

        public bool RestoreCoop()
        {
            Gamepad device = restartDevice;
            restartDevice = null;
            return Join(device);
        }

        public void PreserveForRestart() => restartDevice = secondInput && secondInput.devices.Count > 0
            ? secondInput.devices[0] as Gamepad : null;

        private bool Join(Gamepad device)
        {
            if (second)
                return true;
            if (device == null || !device.added)
                return false;
            secondInput = PlayerInput.Instantiate(playerTwoPrefab.gameObject, 1, "Gamepad", pairWithDevice: device);
            secondInput.neverAutoSwitchControlSchemes = true;
            secondInput.transform.position = keyboardPlayer.transform.position + (Vector3)secondSpawnOffset;
            second = secondInput.GetComponent<InputReader>();
            sharedCamera.SetPartner(second.transform);
            keyboardPlayer.GetComponent<PlayerMotor>().SetCameraLimit(sharedCamera);
            second.GetComponent<PlayerMotor>().SetCameraLimit(sharedCamera);
            keyboardPlayer.GetComponent<PlayerBadge>()?.Show();
            second.GetComponent<PlayerBadge>()?.Show();
            return true;
        }

        private void OnNavigate(InputAction.CallbackContext context) => MenuNavigate?.Invoke(context.ReadValue<Vector2>());
        private void OnCancel(InputAction.CallbackContext context) => MenuCancel?.Invoke();
        private void OnSubmit(InputAction.CallbackContext context)
        {
            menuGamepad = (Gamepad)context.control.device;
            MenuSubmit?.Invoke();
        }

        private void OnDeviceChange(InputDevice device, InputDeviceChange change)
        {
            if (device is Gamepad)
                DevicesChanged?.Invoke();
        }
    }
}
