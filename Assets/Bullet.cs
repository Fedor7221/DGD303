using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 18f;
    public float lifeTime = 1.5f;

    void Start()
    {
        GetComponent<Rigidbody2D>().velocity = transform.right * speed;
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Fly fly = other.GetComponent<Fly>();
        if (fly == null) return;

        fly.Shot();
        Destroy(gameObject);
    }
}
