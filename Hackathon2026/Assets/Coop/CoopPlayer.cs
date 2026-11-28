using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(PlayerInput), typeof(Rigidbody2D), typeof(SpriteRenderer))]
public sealed class CoopPlayer : MonoBehaviour
{
    [SerializeField, Min(0f)] private float speed = 4f;
    [SerializeField, Min(1f)] private float chaserSpeedMultiplier = 1.15f;

    private Rigidbody2D body;
    private InputAction move;
    private Camera playerCamera;
    private CoopSession session;

    internal const int ViewWidth = 160;
    internal const int ViewHeight = 180;
    internal RenderTexture View { get; private set; }

    private void Start()
    {
        body = GetComponent<Rigidbody2D>();
        move = GetComponent<PlayerInput>().actions.FindAction("Player/Move", throwIfNotFound: true);
    }

    internal void SpawnAt(Vector2 position, Color color, CoopSession owner)
    {
        // PlayerInput can notify the session before this component's Awake or Start.
        session = owner;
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
        if (playerCamera == null)
            return;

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
        float movementSpeed = session != null && session.IsChaser(this) ? speed * chaserSpeedMultiplier : speed;
        body.linearVelocity = direction * movementSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (session != null && session.IsChaser(this) && collision.gameObject.TryGetComponent(out CoopPlayer other))
            session.TryPassFlag(this, other);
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
