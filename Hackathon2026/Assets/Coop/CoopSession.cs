using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Utilities;

[RequireComponent(typeof(PlayerInputManager))]
public sealed class CoopSession : MonoBehaviour
{
    [SerializeField] private Camera waitingCamera;
    [SerializeField] private Transform firstSpawn;
    [SerializeField] private Transform secondSpawn;
    [SerializeField] private Color firstColor = new(0.42f, 0.89f, 1f);
    [SerializeField] private Color secondColor = new(1f, 0.65f, 0.37f);

    private PlayerInputManager manager;
    private IDisposable joinButtons;
    private int waitingCullingMask;

    private void Awake()
    {
        manager = GetComponent<PlayerInputManager>();
        waitingCullingMask = waitingCamera.cullingMask;
    }

    private void OnEnable()
    {
        manager.onPlayerJoined += OnPlayerJoined;
        manager.onPlayerLeft += OnPlayerLeft;
        joinButtons = InputSystem.onAnyButtonPress.Call(OnJoinButtonPressed);
    }

    private void OnDisable()
    {
        joinButtons?.Dispose();
        manager.onPlayerJoined -= OnPlayerJoined;
        manager.onPlayerLeft -= OnPlayerLeft;
    }

    private void OnJoinButtonPressed(InputControl control)
    {
        if (!manager.joiningEnabled || manager.playerCount >= 2)
            return;

        if (control is KeyControl key && key.device is Keyboard keyboard)
        {
            bool joinBoth = key.keyCode is Key.Enter or Key.NumpadEnter;
            if (joinBoth || key.keyCode is Key.UpArrow or Key.DownArrow or Key.LeftArrow or Key.RightArrow)
                JoinKeyboardPlayer(keyboard, 0, "KeyboardArrows");

            if (joinBoth || key.keyCode is Key.W or Key.A or Key.S or Key.D)
                JoinKeyboardPlayer(keyboard, 1, "KeyboardWASD");
        }
        else if (control.device is Gamepad gamepad && PlayerInput.FindFirstPairedToDevice(gamepad) == null)
        {
            manager.JoinPlayer(controlScheme: "Gamepad", pairWithDevice: gamepad);
        }
    }

    private void JoinKeyboardPlayer(Keyboard keyboard, int playerIndex, string scheme)
    {
        if (PlayerInput.GetPlayerByIndex(playerIndex) == null)
            manager.JoinPlayer(playerIndex: playerIndex, controlScheme: scheme, pairWithDevice: keyboard);
    }

    private void OnPlayerJoined(PlayerInput input)
    {
        bool firstPlayer = input.playerIndex == 0;
        Transform spawn = firstPlayer ? firstSpawn : secondSpawn;
        input.GetComponent<CoopPlayer>().SpawnAt(spawn.position, firstPlayer ? firstColor : secondColor);
        UpdateViews();
    }

    private void OnPlayerLeft(PlayerInput input)
    {
        UpdateViews();
    }

    private void UpdateViews()
    {
        int count = manager.playerCount;
        waitingCamera.cullingMask = count == 0 ? waitingCullingMask : 0;
        int width = count == 1 ? CoopPlayer.ViewWidth * 2 : CoopPlayer.ViewWidth;
        foreach (PlayerInput input in PlayerInput.all)
            input.GetComponent<CoopPlayer>().ConfigureView(width);
    }

    private void OnGUI()
    {
        if (Event.current.type != EventType.Repaint)
            return;

        int count = manager.playerCount;
        if (count > 0)
        {
            float slotWidth = Screen.width / (float)count;
            for (int slot = 0; slot < count; slot++)
            {
                RenderTexture view = PlayerInput.all[slot].GetComponent<CoopPlayer>().View;
                float fit = Mathf.Min(slotWidth / view.width, Screen.height / (float)view.height);
                float scale = fit >= 1f ? Mathf.Floor(fit) : fit;
                float width = view.width * scale;
                float height = view.height * scale;
                var rect = new Rect(
                    Mathf.Floor(slot * slotWidth + (slotWidth - width) / 2f),
                    Mathf.Floor((Screen.height - height) / 2f), width, height);
                GUI.DrawTexture(rect, view);
            }
        }

        if (count >= 2)
            return;

        string message = count == 0
            ? "Enter: Arrows + WASD  |  Gamepad: press a button"
            : "Enter or a gamepad button to add another player";
        float labelWidth = Mathf.Min(380f, Screen.width);
        GUI.Box(new Rect((Screen.width - labelWidth) / 2f, Screen.height - 42f, labelWidth, 26f), message);
    }
}
