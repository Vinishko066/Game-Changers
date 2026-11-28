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
            var destination = ClampToRoom(target.position, halfExtents);
            var position = Vector3.SmoothDamp(transform.position, destination, ref velocity, smoothTime);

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
            return new Vector3(
                ClampAxis(point.x, roomBounds.xMin, roomBounds.xMax, halfExtents.x),
                ClampAxis(point.y, roomBounds.yMin, roomBounds.yMax, halfExtents.y),
                transform.position.z);
        }

        private static float ClampAxis(float position, float min, float max, float halfExtent)
        {
            return min + halfExtent <= max - halfExtent
                ? Mathf.Clamp(position, min + halfExtent, max - halfExtent)
                : (min + max) * 0.5f;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.DrawWireCube(roomBounds.center, roomBounds.size);
        }
    }
}
