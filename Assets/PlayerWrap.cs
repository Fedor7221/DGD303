using UnityEngine;

public class PlayerWrap : MonoBehaviour
{
    public float edgeMargin = 0.6f;

    private float screenLimitX = 4f;

    void Update()
    {
        screenLimitX = ScreenBounds.HalfWidth(transform.position.z) + edgeMargin;
        CheckWrapAround();
    }

    void CheckWrapAround()
    {

        if (transform.position.x > screenLimitX)
        {
            transform.position = new Vector3(-screenLimitX, transform.position.y, transform.position.z);
        }
        
        else if (transform.position.x < -screenLimitX)
        {
            transform.position = new Vector3(screenLimitX, transform.position.y, transform.position.z);
        }
    }
}

