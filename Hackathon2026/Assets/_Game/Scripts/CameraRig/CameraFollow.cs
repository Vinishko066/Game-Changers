using UnityEngine;

namespace GameChangers.CameraRig
{
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Rect roomBounds;
        [SerializeField, Min(0f)] private float smoothTime = 0.12f;

        private Camera view;
        private Vector3 velocity;
        private Transform partner;

        public void SetPartner(Transform second) => partner = second;

        public Vector2 LimitVelocity(Vector2 position, Vector2 desired)
        {
            Vector2 half = ViewHalfExtents() - new Vector2(0.45f, 0.55f);
            Vector2 offset = position - (Vector2)transform.position;
            float approach = 0.65f;
            desired.x *= Mathf.Clamp01((half.x - offset.x * Mathf.Sign(desired.x)) / approach);
            desired.y *= Mathf.Clamp01((half.y - offset.y * Mathf.Sign(desired.y)) / approach);
            return desired;
        }

        private void Awake()
        {
            if (!target)
            {
                Debug.LogError($"{name}: target is not assigned", this);
                enabled = false;
                return;
            }

            view = GetComponent<Camera>();
        }

        private void Start()
        {
            transform.position = ClampToRoom(target.position, ViewHalfExtents());
        }

        private void LateUpdate()
        {
            var halfExtents = ViewHalfExtents();
            Vector2 center = partner ? SharedCameraMath.Midpoint(target.position, partner.position) : (Vector2)target.position;
            var destination = ClampToRoom(center, halfExtents);
            var position = Vector3.SmoothDamp(transform.position, destination, ref velocity, smoothTime,
                Mathf.Infinity, Time.unscaledDeltaTime);

            // A resized pixel-perfect view can place the previous position outside the new bounds.
            var clamped = ClampToRoom(position, halfExtents);
            if (clamped.x != position.x)
                velocity.x = 0f;
            if (clamped.y != position.y)
                velocity.y = 0f;

            transform.position = clamped;
        }

        private Vector2 ViewHalfExtents()
        {
            var halfHeight = view.orthographicSize;
            return new Vector2(halfHeight * view.aspect, halfHeight);
        }

        private Vector3 ClampToRoom(Vector3 point, Vector2 halfExtents)
        {
            Vector2 center = SharedCameraMath.ClampCenter(point, roomBounds, halfExtents);
            return new Vector3(center.x, center.y, transform.position.z);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.DrawWireCube(roomBounds.center, roomBounds.size);
        }
    }
}
