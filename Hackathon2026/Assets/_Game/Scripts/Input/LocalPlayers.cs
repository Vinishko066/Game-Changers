using System;
using GameChangers.CameraRig;
using GameChangers.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GameChangers.Input
{
    public sealed class LocalPlayers : MonoBehaviour
    {
        [SerializeField] private InputReader keyboardPlayer;
        [SerializeField] private PlayerInput playerTwoPrefab;
        [SerializeField] private CameraFollow sharedCamera;
        [SerializeField] private Vector2 secondSpawnOffset = new Vector2(0.8f, 0f);

        // One player's place: a gamepad, the whole keyboard, or one side of a shared keyboard.
        private readonly struct Seat
        {
            public readonly ControlLayout Layout;
            public readonly InputDevice Device;

            public Seat(ControlLayout layout, InputDevice device)
            {
                Layout = layout;
                Device = device;
            }

            public bool IsUsable => Device != null && Device.added;
            public bool IsKeyboard => Layout != ControlLayout.Gamepad;
            public Seat WholeKeyboard() => IsKeyboard ? new Seat(ControlLayout.Keyboard, Device) : this;
        }

        // A deliberate press or a clear stick push, not drift, moves a solo player to another device.
        private const float SoloSwitchThreshold = 0.5f;

        private static Seat firstRestartSeat;
        private static Seat secondRestartSeat;
        private Seat lobbySeat;
        private PlayerInput soloInput;
        private InputDevice pendingSoloDevice;
        private bool followingSolo;
        private InputActionAsset menuActions;
        private PlayerInput secondInput;
        private Gamepad menuGamepad;
        private InputReader second;

        public InputReader First => keyboardPlayer;
        public InputReader Second => second;
        public bool IsCoop => second;
        // Who already sits in the co-op lobby, or null while P1 has not pressed a button yet.
        public ControlLayout? LobbyLayout => lobbySeat.IsUsable ? lobbySeat.Layout : (ControlLayout?)null;
        public string ConnectionMessage => !second ? string.Empty
            : keyboardPlayer.GetComponent<PlayerInput>().devices.Count == 0 ? DisconnectedMessage(1)
            : secondInput.devices.Count == 0 ? DisconnectedMessage(2) : string.Empty;
        public event Action<Vector2> MenuNavigate;
        public event Action MenuCancel;
        public event Action MenuSubmit;
        public event Action DevicesChanged;

        private void OnEnable() => InputSystem.onDeviceChange += OnDeviceChange;
        private void OnDisable()
        {
            InputSystem.onDeviceChange -= OnDeviceChange;
            StopSolo();
            EndMenu();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ClearRestart()
        {
            firstRestartSeat = default;
            secondRestartSeat = default;
        }

        public void PrepareKeyboard()
        {
            var input = keyboardPlayer.GetComponent<PlayerInput>();
            input.neverAutoSwitchControlSchemes = true;
            if (Keyboard.current != null)
                SeatFirst(new Seat(ControlLayout.Keyboard, Keyboard.current));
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

        // Co-op lobby: the first button press seats P1 and the next one, on anything still free, seats P2.
        public void OpenLobby() => lobbySeat = default;

        public bool SeatFromGamepad() => TakeSeat(new Seat(ControlLayout.Gamepad, menuGamepad));

        public bool SeatFromKeyboard()
        {
            var control = keyboardPlayer.SubmitControl;
            if (!(control?.device is Keyboard keyboard))
                return false;
            bool right = control == keyboard.enterKey || control == keyboard.numpadEnterKey;
            return TakeSeat(new Seat(right ? ControlLayout.KeyboardRight : ControlLayout.KeyboardLeft, keyboard));
        }

        private bool TakeSeat(Seat seat)
        {
            if (second || !seat.IsUsable)
                return false;
            if (!lobbySeat.IsUsable)
            {
                lobbySeat = seat;
                return true;
            }

            bool taken = lobbySeat.Device == seat.Device && lobbySeat.Layout == seat.Layout;
            return !taken && Join(lobbySeat, seat);
        }

        internal void CancelMenuJoin()
        {
            if (!secondInput)
                return;

            var joinedPlayer = secondInput.gameObject;
            second = null;
            secondInput = null;
            menuGamepad = null;
            joinedPlayer.SetActive(false);
            Destroy(joinedPlayer);
            sharedCamera.SetPartner(null);
            keyboardPlayer.GetComponent<PlayerMotor>().SetCameraLimit(null);
            keyboardPlayer.GetComponent<PlayerBadge>()?.SetVisible(false);
            lobbySeat = default;
            // The menu expects P1 on the whole keyboard again.
            PrepareKeyboard();
        }

        public bool RestoreCoop()
        {
            Seat seat = secondRestartSeat;
            secondRestartSeat = default;
            return Join(firstRestartSeat, seat);
        }

        public void PreserveForRestart()
        {
            firstRestartSeat = SeatOf(keyboardPlayer);
            secondRestartSeat = second ? SeatOf(second) : default;
        }

        private static Seat SeatOf(InputReader reader)
        {
            var devices = reader.GetComponent<PlayerInput>().devices;
            return devices.Count > 0 ? new Seat(reader.Layout, devices[0]) : default;
        }

        // Solo: P1 starts on the device that chose Single Player and then follows whichever device is used.
        public void StartSolo(bool fromMenuGamepad) => BeginSolo(fromMenuGamepad ? menuGamepad : null);

        public void RestoreSolo()
        {
            var device = firstRestartSeat.Device as Gamepad;
            firstRestartSeat = default;
            BeginSolo(device);
        }

        private void BeginSolo(Gamepad device)
        {
            if (second)
                return;
            soloInput = keyboardPlayer.GetComponent<PlayerInput>();
            if (device != null && device.added)
                SeatFirst(new Seat(ControlLayout.Gamepad, device));
            // PlayerInput's own auto-switch keeps a global listener count that breaks across scene reloads,
            // so solo follows the last used device here instead.
            if (!followingSolo)
            {
                followingSolo = true;
                InputSystem.onEvent += OnSoloEvent;
            }
        }

        private void StopSolo()
        {
            if (followingSolo)
                InputSystem.onEvent -= OnSoloEvent;
            followingSolo = false;
            pendingSoloDevice = null;
        }

        private void OnSoloEvent(InputEventPtr eventPtr, InputDevice device)
        {
            if (second || !soloInput || !(device is Keyboard || device is Gamepad) ||
                (!eventPtr.IsA<StateEvent>() && !eventPtr.IsA<DeltaStateEvent>()))
                return;
            foreach (var paired in soloInput.devices)
                if (paired == device)
                    return;
            foreach (var control in eventPtr.EnumerateChangedControls(device, SoloSwitchThreshold))
            {
                if (control.noisy || control.synthetic)
                    continue;
                pendingSoloDevice = device;
                return;
            }
        }

        // Switching is deferred out of event processing, so the actions are not rebound mid-update.
        private void Update()
        {
            if (pendingSoloDevice == null)
                return;
            var device = pendingSoloDevice;
            pendingSoloDevice = null;
            if (second || !soloInput || !device.added)
                return;
            SeatFirst(new Seat(device is Gamepad ? ControlLayout.Gamepad : ControlLayout.Keyboard, device));
        }

        private void SeatFirst(Seat seat)
        {
            var input = keyboardPlayer.GetComponent<PlayerInput>();
            string scheme = seat.Layout.ToString();
            if (input.currentControlScheme != scheme || input.devices.Count == 0 || input.devices[0] != seat.Device)
                input.SwitchCurrentControlScheme(scheme, seat.Device);
        }

        private bool Join(Seat firstSeat, Seat secondSeat)
        {
            if (second)
                return true;
            if (!firstSeat.IsUsable || !secondSeat.IsUsable || !TryFindSecondSpawn(out Vector2 spawn))
                return false;
            // Only two keyboard players split the keys. Next to a gamepad, the keyboard player keeps all of them.
            if (!firstSeat.IsKeyboard || !secondSeat.IsKeyboard)
            {
                firstSeat = firstSeat.WholeKeyboard();
                secondSeat = secondSeat.WholeKeyboard();
            }

            SeatFirst(firstSeat);
            secondInput = PlayerInput.Instantiate(playerTwoPrefab.gameObject, 1, secondSeat.Layout.ToString(),
                pairWithDevice: secondSeat.Device);
            secondInput.neverAutoSwitchControlSchemes = true;
            secondInput.GetComponent<Rigidbody2D>().position = spawn;
            secondInput.transform.position = new Vector3(spawn.x, spawn.y, keyboardPlayer.transform.position.z);
            second = secondInput.GetComponent<InputReader>();
            sharedCamera.SetPartner(second.transform);
            keyboardPlayer.GetComponent<PlayerMotor>().SetCameraLimit(sharedCamera);
            second.GetComponent<PlayerMotor>().SetCameraLimit(sharedCamera);
            keyboardPlayer.GetComponent<PlayerBadge>()?.SetVisible(true);
            second.GetComponent<PlayerBadge>()?.SetVisible(true);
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

        private static string DisconnectedMessage(int player) =>
            $"P{player} controller disconnected. Reconnect to continue.";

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
