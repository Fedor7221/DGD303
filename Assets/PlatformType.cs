using System.Collections;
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
    private SpriteRenderer sr;
    private Collider2D col;

    private Vector3 baseScale;
    private bool ready;

    void Awake()
    {
        if (ready) return;
        ready = true;
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        baseScale = transform.localScale;
    }

    public void SetWidth(float factor)
    {
        Awake();
        transform.localScale = new Vector3(baseScale.x * factor, baseScale.y, baseScale.z);
    }

    public void SetKind(Kind newKind, float x)
    {
        Awake();

        kind = newKind;
        baseX = x;
        phase = Random.value * Mathf.PI * 2f;
        breaking = false;
        col.enabled = true;

        if (kind == Kind.Moving) sr.color = new Color(0.6f, 0.85f, 1f);
        else if (kind == Kind.Breakable) sr.color = new Color(0.85f, 0.55f, 0.4f);
        else sr.color = Color.white;
    }

    void Update()
    {
        if (kind == Kind.Moving && !breaking)
        {
            float x = baseX + Mathf.Sin(Time.time * moveSpeed + phase) * MoveRange;
            transform.position = new Vector3(x, transform.position.y, transform.position.z);
        }
    }

    public void Break()
    {
        if (breaking) return;
        breaking = true;
        col.enabled = false;
        StartCoroutine(BreakRoutine());
    }

    IEnumerator BreakRoutine()
    {
        float t = 0f;
        Color c = sr.color;
        while (t < 0.25f)
        {
            t += Time.deltaTime;
            sr.color = new Color(c.r, c.g, c.b, 1f - t / 0.25f);
            yield return null;
        }

        global::Destroy.instance.Place(transform);
    }
}
