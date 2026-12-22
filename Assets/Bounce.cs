using UnityEngine;

public class Bounce : MonoBehaviour
{
    private float nextBounce;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlatformType type = GetComponent<PlatformType>();
        if (type != null && type.kind == PlatformType.Kind.Breakable)
        {
            type.Break();
            return;
        }

        TryBounce(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        PlatformType type = GetComponent<PlatformType>();
        if (type != null && type.kind == PlatformType.Kind.Breakable) return;

        TryBounce(collision);
    }

    private void TryBounce(Collision2D collision)
    {
        if (Time.time < nextBounce) return;

        Rigidbody2D rb = collision.rigidbody;
        if (rb == null || rb.velocity.y > 0.1f) return;
        if (collision.GetContact(0).point.y > collision.transform.position.y) return;

        nextBounce = Time.time + 0.15f;
        rb.AddForce(Vector3.up * 400f);
        Sfx.Play("jump", 0.6f);
    }
}
