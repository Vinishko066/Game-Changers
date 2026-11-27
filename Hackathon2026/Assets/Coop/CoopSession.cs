using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInputManager))]
public sealed class CoopSession : MonoBehaviour
{
    [SerializeField] private Camera waitingCamera;
    [SerializeField] private Transform firstSpawn;
    [SerializeField] private Transform secondSpawn;
    [SerializeField] private Color firstColor = new(0.42f, 0.89f, 1f);
    [SerializeField] private Color secondColor = new(1f, 0.65f, 0.37f);

    private PlayerInputManager manager;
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
    }

    private void OnDisable()
    {
        manager.onPlayerJoined -= OnPlayerJoined;
        manager.onPlayerLeft -= OnPlayerLeft;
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
            ? "Press a key or a gamepad button to join"
            : "Player 2: press a button on another device to join";
        float labelWidth = Mathf.Min(380f, Screen.width);
        GUI.Box(new Rect((Screen.width - labelWidth) / 2f, Screen.height - 42f, labelWidth, 26f), message);
    }
}
