using UnityEngine;

namespace GameChangers.Player
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class PlayerWalkVisual : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D body;
        [SerializeField] private Sprite firstFrame;
        [SerializeField] private Sprite secondFrame;
        [SerializeField, Min(1f)] private float framesPerSecond = 8f;

        private const float HorizontalSpeedThreshold = 0.01f;
        private const int FrameCount = 2;

        private SpriteRenderer spriteRenderer;
        private float frame;

        private void Awake()
        {
            string missing = !body ? nameof(body) : !firstFrame ? nameof(firstFrame) :
                !secondFrame ? nameof(secondFrame) : null;
            if (missing != null)
            {
                Debug.LogError($"{name}: {missing} is not assigned", this);
                enabled = false;
                return;
            }

            spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = firstFrame;
        }

        private void LateUpdate()
        {
            float horizontalSpeed = body.linearVelocity.x;
            if (Mathf.Abs(horizontalSpeed) <= HorizontalSpeedThreshold)
            {
                frame = 0f;
                spriteRenderer.sprite = firstFrame;
                return;
            }

            spriteRenderer.flipX = horizontalSpeed > 0f;
            spriteRenderer.sprite = frame < 1f ? firstFrame : secondFrame;
            frame = Mathf.Repeat(frame + Time.deltaTime * framesPerSecond, FrameCount);
        }
    }
}
