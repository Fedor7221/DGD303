using UnityEngine;

public class PlatformType : MonoBehaviour
{
    public enum Kind { Normal, Moving, Breakable }

    public const float MoveRange = 2.5f;

    public Kind kind = Kind.Normal;
    public float moveSpeed = 1.5f;

    private float baseX;
    private float phase;
    private bool breaking;
    private float breakTimer;
    private SpriteRenderer sr;
    private Collider2D col;
    private Vector3 baseScale;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        baseScale = transform.localScale;
    }

    // factor 1 = normal genişlik, daha küçükse platform daralır
    public void SetWidth(float factor)
    {
        transform.localScale = new Vector3(baseScale.x * factor, baseScale.y, baseScale.z);
    }

    public void SetKind(Kind newKind, float x)
    {
        kind = newKind;
        baseX = x;
        phase = Random.value * Mathf.PI * 2f;
        breaking = false;
        breakTimer = 0f;
        col.enabled = true;

        if (kind == Kind.Moving) sr.color = new Color(0.6f, 0.85f, 1f);
        else if (kind == Kind.Breakable) sr.color = new Color(0.85f, 0.55f, 0.4f);
        else sr.color = Color.white;
    }

    void Update()
    {
        if (breaking)
        {
            // kırılan platform 0.25 saniyede kaybolur, sonra yukarıda yeniden kullanılır
            breakTimer += Time.deltaTime;
            Color c = sr.color;
            c.a = Mathf.Max(0f, 1f - breakTimer / 0.25f);
            sr.color = c;

            if (breakTimer >= 0.25f) global::Destroy.instance.Place(transform);
            return;
        }

        if (kind == Kind.Moving)
        {
            float x = baseX + Mathf.Sin(Time.time * moveSpeed + phase) * MoveRange;
            transform.position = new Vector3(x, transform.position.y, transform.position.z);
        }
    }

    public void Break()
    {
        breaking = true;
        col.enabled = false;
    }
}
