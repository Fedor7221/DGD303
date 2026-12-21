using System.Collections;
using UnityEngine;

public class Fly : MonoBehaviour
{
    public float roamX = 3f;
    public float roamY = 1.6f;
    public float speed = 2f;
    public float chaseRange = 6f;
    public float chaseStrength = 0.4f;
    public float knockForce = 12f;
    public float stompVelocity = 20f;
    public int killScore = 10;

    public Sprite[] flySprites;
    public Sprite[] deathSprites;
    public float flyFps = 10f;
    public float deathFps = 14f;
    private float animTime;

    private Rigidbody2D body;
    private SpriteRenderer sr;
    private Collider2D col;
    private Transform player;
    private Vector3 baseScale;
    private Vector2 home, cur, target;
    private float retarget, nextHit, phase;
    private bool dead;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        if (body == null)
        {
            body = gameObject.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
        }
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        baseScale = transform.localScale;
    }

    void Start()
    {
        Controller c = FindObjectOfType<Controller>();
        if (c != null) player = c.transform;
        if (home == Vector2.zero) SetBase(transform.position);
    }

    public void SetBase(Vector3 pos)
    {
        home = pos;
        cur = pos;
        target = pos;
        retarget = 0f;
        phase = Random.value * Mathf.PI * 2f;
        animTime = Random.value;
        dead = false;
        transform.localScale = baseScale;
        transform.rotation = Quaternion.identity;
        transform.position = pos;
        if (body != null) body.position = pos;
    }

    void Update()
    {
        if (dead || sr == null || flySprites == null || flySprites.Length == 0) return;

        animTime += Time.deltaTime;
        sr.sprite = flySprites[(int)(animTime * flyFps) % flySprites.Length];
    }

    void FixedUpdate()
    {
        if (dead) return;

        retarget -= Time.fixedDeltaTime;
        if (retarget <= 0f)
        {
            retarget = Random.Range(0.6f, 1.6f);
            target = home + new Vector2(Random.Range(-roamX, roamX), Random.Range(-roamY, roamY));

            if (player != null)
            {
                Vector2 pp = player.position;
                if ((pp - cur).sqrMagnitude < chaseRange * chaseRange)
                {
                    Vector2 chase = new Vector2(
                        Mathf.Clamp(pp.x, home.x - roamX, home.x + roamX),
                        Mathf.Clamp(pp.y, home.y - roamY, home.y + roamY));
                    target = Vector2.Lerp(target, chase, chaseStrength);
                }
            }

            float limit = Mathf.Max(1f, ScreenBounds.HalfWidth() - 0.5f);
            target.x = Mathf.Clamp(target.x, -limit, limit);
        }

        Vector2 prev = cur;
        cur = Vector2.MoveTowards(cur, target, speed * Time.fixedDeltaTime);
        if (sr != null && Mathf.Abs(cur.x - prev.x) > 0.001f) sr.flipX = cur.x > prev.x;

        Vector2 buzz = new Vector2(
            Mathf.Sin(Time.time * 17f + phase) * 0.05f,
            Mathf.Sin(Time.time * 13f + phase) * 0.08f);
        body.MovePosition(cur + buzz);
    }

    void OnTriggerEnter2D(Collider2D other) { Hit(other); }
    void OnTriggerStay2D(Collider2D other) { Hit(other); }

    private void Hit(Collider2D other)
    {
        if (dead || Time.time < nextHit) return;

        Controller c = other.GetComponent<Controller>();
        if (c == null) return;
        Rigidbody2D prb = other.attachedRigidbody;
        if (prb == null) return;

        nextHit = Time.time + 0.4f;

        Vector2 dir = (Vector2)other.transform.position - (Vector2)transform.position;
        dir = dir.sqrMagnitude < 0.0001f ? Vector2.up : dir.normalized;

        if (dir.y > 0.55f && prb.velocity.y <= 1f)
        {
            prb.velocity = new Vector2(prb.velocity.x, stompVelocity);
            c.AddScore(killScore);
            Die();
            return;
        }

        if (Mathf.Abs(dir.x) < 0.3f) dir.x = dir.x >= 0f ? 0.3f : -0.3f;
        c.Knockback(dir * knockForce);
    }

    private void Die()
    {
        dead = true;
        if (col != null) col.enabled = false;
        StartCoroutine(DieRoutine());
    }

    private IEnumerator DieRoutine()
    {
        int n = deathSprites != null ? deathSprites.Length : 0;
        float duration = n > 0 ? n / deathFps : 0.2f;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            if (n > 0 && sr != null) sr.sprite = deathSprites[Mathf.Min(n - 1, (int)(t * deathFps))];
            yield return null;
        }

        global::Destroy.instance.RespawnFly(this);
    }
}
