using UnityEngine;

// Kameranın gördüğü alanın yarı genişliğini / yarı yüksekliğini verir (z = 0 düzleminde)
public static class ScreenBounds
{
    public static float HalfHeight()
    {
        Camera cam = Camera.main;
        float distance = Mathf.Abs(cam.transform.position.z);
        return distance * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
    }

    public static float HalfWidth()
    {
        return HalfHeight() * Camera.main.aspect;
    }
}
