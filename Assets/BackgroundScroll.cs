using UnityEngine;

public class BackgroundScroll : MonoBehaviour
{
    public Transform target;
    public float maxScore = 500f;

    private SpriteRenderer sr;
    private Camera cam;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        cam = Camera.main;
        if (target == null)
        {
            Controller c = FindObjectOfType<Controller>();
            if (c != null) target = c.transform;
        }
    }

    void LateUpdate()
    {
        if (sr == null || sr.sprite == null || cam == null || target == null) return;

        float dist = Mathf.Abs(transform.position.z - cam.transform.position.z);
        float viewHeight = cam.orthographic
            ? cam.orthographicSize * 2f
            : 2f * dist * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);

        float spriteHeight = sr.sprite.bounds.size.y * transform.lossyScale.y;
        float travel = Mathf.Max(0f, spriteHeight - viewHeight);

        float t = Mathf.Clamp01(target.position.y / maxScore);
        Vector3 p = transform.localPosition;
        p.y = Mathf.Lerp(travel * 0.5f, -travel * 0.5f, t) / Mathf.Max(0.0001f, transform.parent != null ? transform.parent.lossyScale.y : 1f);
        transform.localPosition = p;
    }
}
