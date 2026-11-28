using UnityEngine;

namespace GameChangers.CameraRig
{
    public static class SharedCameraMath
    {
        public static Vector2 Midpoint(Vector2 first, Vector2 second) => (first + second) * 0.5f;

        public static Vector2 ClampCenter(Vector2 point, Rect room, Vector2 halfExtents) =>
            new Vector2(ClampAxis(point.x, room.xMin, room.xMax, halfExtents.x),
                ClampAxis(point.y, room.yMin, room.yMax, halfExtents.y));

        private static float ClampAxis(float position, float min, float max, float halfExtent) =>
            min + halfExtent <= max - halfExtent
                ? Mathf.Clamp(position, min + halfExtent, max - halfExtent)
                : (min + max) * 0.5f;
    }
}
