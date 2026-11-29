using UnityEngine;

namespace GameChangers.Player
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class PlayerWalkVisual : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D body;
        [SerializeField] private Sprite firstFrame;
        [SerializeField] private Sprite secondFrame;
        [SerializeField] private Sprite downFirstFrame;
        [SerializeField] private Sprite downSecondFrame;
        [SerializeField] private Sprite upFirstFrame;
        [SerializeField] private Sprite upSecondFrame;
        [SerializeField] private bool horizontalFramesFaceRight;
        [SerializeField, Min(1f)] private float framesPerSecond = 8f;

        private const float SpeedThreshold = 0.01f;
        private const int FrameCount = 2;

        private SpriteRenderer spriteRenderer;
        private float frame;
        private Vector2Int facing = Vector2Int.left;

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

        public void Apply(CharacterDefinition character)
        {
            if (!character || !character.IsValid(out _))
                return;
            firstFrame = character.SideFirst;
            secondFrame = character.SideSecond;
            horizontalFramesFaceRight = character.SideFramesFaceRight;
            downFirstFrame = character.DownFirst;
            downSecondFrame = character.DownSecond;
            upFirstFrame = character.UpFirst;
            upSecondFrame = character.UpSecond;
            spriteRenderer ??= GetComponent<SpriteRenderer>();
            // The prefab tint marked P2 before characters existed; picked art is shown as drawn.
            spriteRenderer.color = Color.white;
            spriteRenderer.sprite = facing.y < 0 ? downFirstFrame : facing.y > 0 ? upFirstFrame : firstFrame;
        }

        private void LateUpdate()
        {
            Vector2 velocity = body.linearVelocity;
            float horizontal = Mathf.Abs(velocity.x);
            float vertical = Mathf.Abs(velocity.y);
            bool moving = Mathf.Max(horizontal, vertical) > SpeedThreshold;
            if (moving)
            {
                Vector2Int nextFacing = vertical > horizontal
                    ? new Vector2Int(0, velocity.y > 0f ? 1 : -1)
                    : new Vector2Int(velocity.x > 0f ? 1 : -1, 0);
                if (facing != nextFacing)
                    frame = 0f;
                facing = nextFacing;
            }
            else
                frame = 0f;

            Sprite a = firstFrame;
            Sprite b = secondFrame;
            if (facing.y < 0 && downFirstFrame && downSecondFrame)
            {
                a = downFirstFrame;
                b = downSecondFrame;
            }
            else if (facing.y > 0 && upFirstFrame && upSecondFrame)
            {
                a = upFirstFrame;
                b = upSecondFrame;
            }

            spriteRenderer.flipX = facing.x != 0 && (facing.x > 0) != horizontalFramesFaceRight;
            spriteRenderer.sprite = frame < 1f ? a : b;
            if (moving)
                frame = Mathf.Repeat(frame + Time.deltaTime * framesPerSecond, FrameCount);
        }
    }
}
