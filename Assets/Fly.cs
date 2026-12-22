using UnityEngine;

public class Fly : MonoBehaviour
{
    public float roamX = 3f;          // başlangıç noktasından en fazla bu kadar yana gider
    public float roamY = 1.6f;
    public float speed = 2f;
    public float knockForce = 22f;    // oyuncuyu ne kadar sert iter
    public float stompVelocity = 20f; // üstüne basınca oyuncunun zıplama hızı
    public int killScore = 10;

    public Sprite[] flySprites;
    public Sprite[] deathSprites;
    public float flyFps = 10f;
    public float deathFps = 14f;

    private SpriteRenderer sr;
    private Collider2D col;
    private Transform player;

    private Vector2 startPos;
    private Vector2 target;
    private float retargetTimer;
    private float nextHit;
    private float animTime;
    private float deadTime;
    private bool dead;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        player = FindObjectOfType<Controller>().transform;
    }

    // Sineği bir noktaya koyar ve yeniden canlandırır (Destroy scripti çağırır)
    public void SetBase(Vector3 pos)
    {
        startPos = pos;
        target = pos;
        retargetTimer = 0f;
        animTime = Random.value;
        deadTime = 0f;
        dead = false;
        transform.position = pos;
    }

    void Update()
    {
        if (dead)
        {
            // ölüm animasyonu bitince sinek yeniden doğar
            deadTime += Time.deltaTime;
            int frame = (int)(deadTime * deathFps);
            if (frame >= deathSprites.Length)
            {
                global::Destroy.instance.RespawnFly(this);
                return;
            }
            sr.sprite = deathSprites[frame];
            return;
        }

        // kanat animasyonu
        animTime += Time.deltaTime;
        sr.sprite = flySprites[(int)(animTime * flyFps) % flySprites.Length];

        Move();
    }

    void Move()
    {
        // belli aralıklarla yeni bir hedef seç
        retargetTimer -= Time.deltaTime;
        if (retargetTimer <= 0f)
        {
            retargetTimer = Random.Range(0.6f, 1.6f);
            target = startPos + new Vector2(Random.Range(-roamX, roamX), Random.Range(-roamY, roamY));

            // oyuncu yakındaysa hedef biraz oyuncuya doğru kayar
            if (Vector2.Distance(player.position, transform.position) < 6f)
            {
                target = Vector2.Lerp(target, player.position, 0.4f);
            }
        }

        Vector2 oldPos = transform.position;
        Vector2 newPos = Vector2.MoveTowards(oldPos, target, speed * Time.deltaTime);
        transform.position = new Vector3(newPos.x, newPos.y, transform.position.z);

        // gittiği yöne bak (sprite sola bakıyor)
        if (newPos.x != oldPos.x) sr.flipX = newPos.x > oldPos.x;
    }

    // Mermi sineğe çarpınca çağrılır
    public void Shot()
    {
        if (dead) return;

        dead = true;
        col.enabled = false;
        player.GetComponent<Controller>().AddScore(killScore);
    }

    void OnTriggerEnter2D(Collider2D other) { Hit(other); }
    void OnTriggerStay2D(Collider2D other) { Hit(other); }

    void Hit(Collider2D other)
    {
        if (dead || Time.time < nextHit) return;

        Controller c = other.GetComponent<Controller>();
        if (c == null) return;
        nextHit = Time.time + 0.4f;

        Rigidbody2D playerBody = other.attachedRigidbody;
        Vector2 dir = ((Vector2)other.transform.position - (Vector2)transform.position).normalized;

        // oyuncu sineğin üstündeyse ve düşüyorsa sineği ezer
        if (dir.y > 0.55f && playerBody.velocity.y <= 1f)
        {
            playerBody.velocity = new Vector2(playerBody.velocity.x, stompVelocity);
            c.AddScore(killScore);
            dead = true;
            col.enabled = false;
            return;
        }

        // değilse oyuncuyu çarpma yönüne doğru iter
        if (Mathf.Abs(dir.x) < 0.3f) dir.x = dir.x >= 0f ? 0.3f : -0.3f;
        c.Knockback(dir * knockForce);
    }
}
