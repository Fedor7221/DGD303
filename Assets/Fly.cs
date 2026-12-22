using UnityEngine;

public class Fly : MonoBehaviour
{
    public float roamX = 3f;          // başlangıç noktasından en fazla bu kadar yana gider
    public float roamY = 1.6f;
    public float speed = 2f;
    public float knockForce = 12f;    // oyuncuyu ne kadar sert iter
    public float stompVelocity = 20f; // üstüne basınca oyuncunun zıplama hızı
    public int killScore = 10;

    public Sprite[] flySprites;
    public Sprite[] deathSprites;
    public float flyFps = 10f;
    public float deathFps = 14f;

    private Rigidbody2D body;
    private SpriteRenderer sr;
    private Collider2D col;
    private Transform player;

    private Vector2 home, cur, target;
    private float retarget;
    private float nextHit;
    private float animTime;
    private float deadTime;
    private bool dead;

    void Awake()
    {
        // sinek hareket ederken oyuncuyu kaçırmasın diye Rigidbody2D (kinematic) lazım
        body = GetComponent<Rigidbody2D>();
        if (body == null)
        {
            body = gameObject.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
        }
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    void Start()
    {
        player = FindObjectOfType<Controller>().transform;
    }

    // Sineği bir noktaya koyar ve yeniden canlandırır
    public void SetBase(Vector3 pos)
    {
        home = pos;
        cur = pos;
        target = pos;
        retarget = 0f;
        animTime = Random.value;
        deadTime = 0f;
        dead = false;
        transform.position = pos;
        body.position = pos;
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

        animTime += Time.deltaTime;
        sr.sprite = flySprites[(int)(animTime * flyFps) % flySprites.Length];
    }

    void FixedUpdate()
    {
        if (dead) return;

        // belli aralıklarla yeni bir hedef seç
        retarget -= Time.fixedDeltaTime;
        if (retarget <= 0f)
        {
            retarget = Random.Range(0.6f, 1.6f);
            target = home + new Vector2(Random.Range(-roamX, roamX), Random.Range(-roamY, roamY));

            // oyuncu yakındaysa hedef oyuncuya doğru kayar
            if (Vector2.Distance(player.position, cur) < 6f)
            {
                target = Vector2.Lerp(target, player.position, 0.4f);
            }
        }

        Vector2 old = cur;
        cur = Vector2.MoveTowards(cur, target, speed * Time.fixedDeltaTime);
        body.MovePosition(cur);

        // gittiği yöne bak (sprite sola bakıyor)
        if (cur.x != old.x) sr.flipX = cur.x > old.x;
    }

    // Mermi sineği vurunca çağrılır
    public void Shot()
    {
        if (dead) return;

        dead = true;
        col.enabled = false;
        player.GetComponent<Controller>().AddScore(killScore);
    }

    void OnTriggerEnter2D(Collider2D other) { Hit(other); }
    void OnTriggerStay2D(Collider2D other) { Hit(other); }

    private void Hit(Collider2D other)
    {
        if (dead || Time.time < nextHit) return;

        Controller c = other.GetComponent<Controller>();
        if (c == null) return;
        nextHit = Time.time + 0.4f;

        Rigidbody2D prb = other.attachedRigidbody;
        Vector2 dir = ((Vector2)other.transform.position - (Vector2)transform.position).normalized;

        // oyuncu sineğin üstündeyse ve düşüyorsa sineği ezer
        if (dir.y > 0.55f && prb.velocity.y <= 1f)
        {
            prb.velocity = new Vector2(prb.velocity.x, stompVelocity);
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
