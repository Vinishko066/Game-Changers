using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(PlayerInput), typeof(Rigidbody2D), typeof(SpriteRenderer))]
public sealed class CoopPlayer : MonoBehaviour
{
    [SerializeField, Min(0f)] private float speed = 4f;

    private Rigidbody2D body;
    private InputAction move;
    private Camera playerCamera;

    internal const int ViewWidth = 160;
    internal const int ViewHeight = 180;
    internal RenderTexture View { get; private set; }

    private void Start()
    {
        body = GetComponent<Rigidbody2D>();
        move = GetComponent<PlayerInput>().actions.FindAction("Player/Move", throwIfNotFound: true);
    }

    internal void SpawnAt(Vector2 position, Color color)
    {
        // PlayerInput can notify the session before this component's Awake or Start.
        GetComponent<Rigidbody2D>().position = position;
        transform.position = new Vector3(position.x, position.y, transform.position.z);
        GetComponent<SpriteRenderer>().color = color;
    }

    internal void ConfigureView(int width)
    {
        if (View != null && View.width == width)
            return;

        ReleaseView();
        playerCamera = GetComponent<PlayerInput>().camera;
        // URP's Pixel Perfect Camera controls its own viewport. Give each camera a dedicated target.
        playerCamera.GetComponent<PixelPerfectCamera>().refResolutionX = width;
        playerCamera.depth = -1f;
        View = new RenderTexture(width, ViewHeight, 24)
        {
            name = $"{name} View",
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };
        playerCamera.targetTexture = View;
    }

    private void FixedUpdate()
    {
        Vector2 direction = Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f);
        body.linearVelocity = direction * speed;
    }

    private void OnDestroy()
    {
        ReleaseView();
    }

    private void ReleaseView()
    {
        if (View == null)
            return;

        if (playerCamera != null)
            playerCamera.targetTexture = null;
        View.Release();
        Destroy(View);
        View = null;
    }
}
