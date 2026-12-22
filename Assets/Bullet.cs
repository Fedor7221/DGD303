using UnityEngine;

// Namlundan çıkan mermi: düz gider, sineğe değince sineği öldürür
public class Bullet : MonoBehaviour
{
    public float speed = 18f;
    public float lifeTime = 1.5f;   // bu süre sonra kendiliğinden silinir

    void Start()
    {
        // mermi sağa dönük çizildi, oluşturulurken nişan yönüne çevriliyor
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
