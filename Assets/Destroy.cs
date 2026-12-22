using System.Collections.Generic;
using UnityEngine;

public class Destroy : MonoBehaviour
{
    public static Destroy instance;

    public GameObject player;
    public GameObject platformPrefab;
    public GameObject springPrefab;

    public float reachX = 5f;
    public float reachY = 3.7f;
    public float edgePadding = 0.8f;

    [Header("Zorluk (skor maxScore'a ulaşınca en zor hali)")]
    public float maxScore = 500f;
    public float startMinGap = 0.8f;
    public float startMaxGap = 1.2f;
    public float endMinGap = 1.3f;
    public float endMaxGap = 2.0f;
    public float movingStart = 30f;
    public float movingMax = 0.4f;
    public float breakableStart = 80f;
    public float breakableMax = 0.3f;
    public float shrinkStart = 60f;
    public float shrinkMax = 0.5f;
    public float shrinkMinWidth = 0.55f;
    public float flyStart = 120f;

    private float highestY;
    private List<Vector2> normals = new List<Vector2>();
    private List<Fly> allFlies = new List<Fly>();

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        LayoutInitialPlatforms();
    }

    void Update()
    {
        float limit = player.transform.position.y - 16f;
        foreach (Fly f in allFlies)
        {
            if (f.transform.position.y < limit) PlaceFly(f.transform);
        }
    }

    float Ramp(float score, float start)
    {
        return Mathf.Clamp01((score - start) / Mathf.Max(1f, maxScore - start));
    }

    void LayoutInitialPlatforms()
    {
        List<Transform> items = new List<Transform>();
        List<Transform> flies = new List<Transform>();

        foreach (GameObject go in FindObjectsOfType<GameObject>())
        {
            if (go.name.StartsWith("Platform") || go.name.StartsWith("Spring"))
            {
                items.Add(go.transform);
            }
            else if (go.name.StartsWith("Fly"))
            {
                flies.Add(go.transform);
                allFlies.Add(go.GetComponent<Fly>());
            }
        }
        allFlies.Sort((a, b) => string.CompareOrdinal(a.name, b.name));

        Transform start = null;
        float bestDist = float.MaxValue;
        foreach (Transform t in items)
        {
            if (t.position.y >= player.transform.position.y) continue;
            float dist = Mathf.Abs(t.position.x - player.transform.position.x);
            if (dist < bestDist) { bestDist = dist; start = t; }
        }

        start.position = new Vector3(player.transform.position.x, start.position.y, start.position.z);
        PlatformType startType = start.GetComponent<PlatformType>();
        startType.SetKind(PlatformType.Kind.Normal, start.position.x);
        startType.SetWidth(1f);

        highestY = start.position.y;
        normals.Clear();
        normals.Add(new Vector2(start.position.x, start.position.y));

        items.Remove(start);
        items.Sort((a, b) => a.position.y.CompareTo(b.position.y));
        foreach (Transform t in items)
        {
            Place(t);
        }

        foreach (Transform f in flies)
        {
            PlaceFly(f);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name.StartsWith("Platform"))
        {
            HandlePlatform(collision);
        }
        else if (collision.gameObject.name.StartsWith("Spring"))
        {
            HandleSpring(collision);
        }
    }

    void HandlePlatform(Collider2D collision)
    {
        if (Random.Range(1, 7) == 1)
        {
            Destroy(collision.gameObject);
            PlatformType.Kind kind;
            Vector2 spawnPosition = NextPosition(true, out kind);
            Instantiate(springPrefab, spawnPosition, Quaternion.identity);
        }
        else
        {
            Place(collision.transform);
        }
    }

    void HandleSpring(Collider2D collision)
    {
        if (Random.Range(1, 7) > 1)
        {
            GameObject newPlatform = Instantiate(platformPrefab, Vector3.zero, Quaternion.identity);
            Place(newPlatform.transform);
            Destroy(collision.gameObject);
        }
        else
        {
            PlatformType.Kind kind;
            collision.transform.position = NextPosition(true, out kind);
        }
    }

    public void Place(Transform t)
    {
        PlatformType.Kind kind;
        Vector2 pos = NextPosition(false, out kind);

        PlatformType type = t.GetComponent<PlatformType>();
        type.SetKind(kind, pos.x);

        float width = 1f;
        float shrink = Ramp(pos.y, shrinkStart);
        if (pos.y >= shrinkStart && Random.value < Mathf.Lerp(0.1f, shrinkMax, shrink))
        {
            width = Random.Range(Mathf.Lerp(0.85f, shrinkMinWidth, shrink), 0.85f);
        }
        type.SetWidth(width);

        t.position = new Vector3(pos.x, pos.y, t.position.z);
    }

    public void RespawnFly(Fly f)
    {
        PlaceFly(f.transform);
    }

    void PlaceFly(Transform t)
    {
        float limitX = Mathf.Max(1f, ScreenBounds.HalfWidth() - edgePadding);
        float screenTop = Camera.main.transform.position.y + ScreenBounds.HalfHeight();
        Vector3 pos = new Vector3(Random.Range(-limitX, limitX), screenTop + Random.Range(2.5f, 8f), t.position.z);
        t.position = pos;

        Fly fly = t.GetComponent<Fly>();
        float d = Ramp(pos.y, flyStart);

        int allowed = 0;
        if (pos.y >= flyStart)
        {
            allowed = Mathf.Min(allFlies.Count, 2 + Mathf.FloorToInt(d * (allFlies.Count - 1)));
        }
        bool active = allFlies.IndexOf(fly) < allowed;

        t.GetComponent<SpriteRenderer>().enabled = active;
        t.GetComponent<Collider2D>().enabled = active;

        fly.speed = Mathf.Lerp(1.5f, 3.0f, d);
        fly.SetBase(pos);
    }

    // Yeni platformun yerini ve türünü seçer.
    // Önce en yüksek platformun biraz üstüne bir y değeri belirler (boşluk yükseldikçe artar).
    // Sonra skora göre hareketli / kırılan / normal türünü rastgele seçer.
    // Son olarak x değerini rastgele seçer, ama oyuncu o platforma zıplayıp ulaşabilsin diye
    // IsReachable ile kontrol eder. 12 denemede bulamazsa son normal platformun yakınına koyar.
    // Normal platformlar normals listesine eklenir (en fazla son 5 tanesi tutulur).
    Vector2 NextPosition(bool forceNormal, out PlatformType.Kind kind)
    {
        float limitX = Mathf.Max(1f, ScreenBounds.HalfWidth() - edgePadding);
        float circle = (ScreenBounds.HalfWidth() + 0.6f) * 2f;

        float gapD = Ramp(highestY, 0f);
        float minGap = Mathf.Lerp(startMinGap, endMinGap, gapD);
        float maxGap = Mathf.Lerp(startMaxGap, endMaxGap, gapD);
        float y = highestY + Random.Range(minGap, maxGap);
        Vector2 last = normals.Count > 0 ? normals[normals.Count - 1] : new Vector2(0f, y - 1f);

        bool mustBeNormal = forceNormal || (y - last.y) > reachY - maxGap;

        float movingChance = 0f;
        if (y >= movingStart) movingChance = Mathf.Lerp(0.08f, movingMax, Ramp(y, movingStart));
        float breakableChance = 0f;
        if (y >= breakableStart) breakableChance = Mathf.Lerp(0.08f, breakableMax, Ramp(y, breakableStart));

        float r = Random.value;
        if (mustBeNormal) kind = PlatformType.Kind.Normal;
        else if (r < movingChance) kind = PlatformType.Kind.Moving;
        else if (r < movingChance + breakableChance) kind = PlatformType.Kind.Breakable;
        else kind = PlatformType.Kind.Normal;

        float range = limitX;
        if (kind == PlatformType.Kind.Moving) range = Mathf.Max(0.5f, limitX - PlatformType.MoveRange);
        float x = Random.Range(-range, range);

        if (kind != PlatformType.Kind.Breakable)
        {
            for (int i = 0; i < 12 && !IsReachable(x, y, circle); i++)
            {
                x = Random.Range(-range, range);
            }
            if (!IsReachable(x, y, circle))
            {
                x = Mathf.Clamp(last.x + Random.Range(-reachX, reachX) * 0.9f, -range, range);
            }
        }

        highestY = y;
        if (kind == PlatformType.Kind.Normal)
        {
            normals.Add(new Vector2(x, y));
            if (normals.Count > 5) normals.RemoveAt(0);
        }
        return new Vector2(x, y);
    }

    // (x, y) noktasına, son normal platformlardan en az birinden zıplayarak ulaşılabilir mi?
    // dy: platformun yukarıdaki yüksekliği, reachY'den fazlaysa oyuncu zıplayamaz.
    // dx: yatay uzaklık, reachX'ten fazlaysa oyuncu yetişemez.
    // Oyuncu ekranın bir kenarından çıkıp diğerinden girebildiği için yatay uzaklığın
    // ekranın etrafından dolanan kısa yolu da hesaplanır (circle = ekranın toplam genişliği).
    bool IsReachable(float x, float y, float circle)
    {
        foreach (Vector2 n in normals)
        {
            float dy = y - n.y;
            if (dy <= 0f || dy > reachY) continue;

            float dx = Mathf.Abs(x - n.x);
            dx = Mathf.Min(dx, circle - dx);
            if (dx <= reachX) return true;
        }
        return false;
    }
}
