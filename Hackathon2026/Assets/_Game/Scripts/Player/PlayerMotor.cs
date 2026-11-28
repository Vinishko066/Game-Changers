using GameChangers.Input;
using UnityEngine;

namespace GameChangers.Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(InputReader))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float speed = 4f;

        private Rigidbody2D body;
        private InputReader input;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            input = GetComponent<InputReader>();
        }

        private void FixedUpdate()
        {
            body.linearVelocity = Vector2.ClampMagnitude(input.Move, 1f) * speed;
        }
    }
}
