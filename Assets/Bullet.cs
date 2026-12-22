using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 18f;
    public float lifeTime = 1.5f;

    void OnEnable()
    {
        GetComponent<Rigidbody2D>().velocity = transform.right * speed;
        Invoke("Disable", lifeTime);
    }

    void OnDisable()
    {
        CancelInvoke();
    }

    void Disable()
    {
        gameObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Fly fly = other.GetComponent<Fly>();
        if (fly == null) return;

        fly.Shot();
        Disable();
    }
}
