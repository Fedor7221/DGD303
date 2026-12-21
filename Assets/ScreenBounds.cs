using UnityEngine;

public static class ScreenBounds
{
    public static float HalfWidth(float zPlane = 0f)
    {
        Camera cam = Camera.main;
        if (cam == null) return 4f;

        if (cam.orthographic)
        {
            return cam.orthographicSize * cam.aspect;
        }

        float distance = Mathf.Abs(cam.transform.position.z - zPlane);
        float halfHeight = distance * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
        return halfHeight * cam.aspect;
    }
}
