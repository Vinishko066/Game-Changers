using GameChangers.Input;
using GameChangers.CameraRig;
using UnityEngine;

namespace GameChangers.Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(InputReader))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float speed = 4f;

        private Rigidbody2D body;
        private InputReader input;
        private CameraFollow cameraLimit;

        public void SetCameraLimit(CameraFollow sharedCamera) => cameraLimit = sharedCamera;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            input = GetComponent<InputReader>();
        }

        private void FixedUpdate()
        {
            Vector2 desired = Vector2.ClampMagnitude(input.Move, 1f) * speed;
            body.linearVelocity = cameraLimit ? cameraLimit.LimitVelocity(body.position, desired) : desired;
        }
    }
}
