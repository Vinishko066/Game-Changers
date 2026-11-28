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
            if (device == null || !device.added || !TryFindSecondSpawn(out Vector2 spawn))
                return false;
            secondInput = PlayerInput.Instantiate(playerTwoPrefab.gameObject, 1, "Gamepad", pairWithDevice: device);
            secondInput.neverAutoSwitchControlSchemes = true;
            secondInput.GetComponent<Rigidbody2D>().position = spawn;
            secondInput.transform.position = new Vector3(spawn.x, spawn.y, keyboardPlayer.transform.position.z);
            second = secondInput.GetComponent<InputReader>();
            sharedCamera.SetPartner(second.transform);
            keyboardPlayer.GetComponent<PlayerMotor>().SetCameraLimit(sharedCamera);
            second.GetComponent<PlayerMotor>().SetCameraLimit(sharedCamera);
            keyboardPlayer.GetComponent<PlayerBadge>()?.Show();
            second.GetComponent<PlayerBadge>()?.Show();
            return true;
        }

        private bool TryFindSecondSpawn(out Vector2 spawn)
        {
            Physics2D.SyncTransforms();
            var feet = playerTwoPrefab.GetComponent<CapsuleCollider2D>();
            Vector2 scale = playerTwoPrefab.transform.localScale;
            Vector2 size = Vector2.Scale(feet.size, scale);
            Vector2 firstPosition = keyboardPlayer.transform.position;
            Vector2 origin = firstPosition + Vector2.Scale(feet.offset, scale);
            int collisionMask = Physics2D.GetLayerCollisionMask(playerTwoPrefab.gameObject.layer);
            var overlapFilter = new ContactFilter2D { useTriggers = false };
            overlapFilter.SetLayerMask(collisionMask);
            var castFilter = overlapFilter;
            castFilter.SetLayerMask(collisionMask & ~(1 << keyboardPlayer.gameObject.layer));
            var overlaps = new Collider2D[1];
            var hits = new RaycastHit2D[1];
            float contactMargin = 2f * Physics2D.defaultContactOffset;
            Vector2 firstSize = keyboardPlayer.GetComponent<CapsuleCollider2D>().bounds.size;
            Vector2 clearance = (firstSize + size) * 0.5f + Vector2.one * contactMargin;
            // Leave the sweep a little room to start next to a wall the first player is touching.
            Vector2 sweepSize = size - Vector2.one * contactMargin;
            Vector2 preferredDirection = secondSpawnOffset.normalized;
            float preferredDistance = secondSpawnOffset.magnitude;

            for (int i = 0; i < 8; i++)
            {
                // Try the four main directions before the diagonals.
                float angle = i < 4 ? i * 90f : 45f + (i - 4) * 90f;
                Vector2 direction = Quaternion.Euler(0f, 0f, angle) * preferredDirection;
                float minimumDistance = Mathf.Max(Mathf.Abs(direction.x) * clearance.x,
                    Mathf.Abs(direction.y) * clearance.y);
                float distance = Mathf.Max(preferredDistance, minimumDistance);
                Vector2 target = origin + direction * distance;
                if (Physics2D.OverlapCapsule(target, size, feet.direction, 0f, overlapFilter, overlaps) != 0 ||
                    Physics2D.CapsuleCast(origin, sweepSize, feet.direction, 0f, direction,
                        castFilter, hits, distance) != 0)
                    continue;

                spawn = firstPosition + direction * distance;
                return true;
            }

            spawn = default;
            return false;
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
