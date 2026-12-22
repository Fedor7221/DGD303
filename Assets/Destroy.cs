using System.Collections.Generic;
using UnityEngine;

// Oyuncunun altındaki alan (trigger). Aşağıda kalan platformları yukarıda yeniden kullanır
// ve sinekleri yerleştirir.
public class Destroy : MonoBehaviour
{
    public static Destroy instance;

    public GameObject player;
    public GameObject platformPrefab;
    public GameObject springPrefab;

    public float reachX = 5f;        // oyuncunun yana en fazla ulaşabildiği mesafe
    public float reachY = 3.7f;      // oyuncunun yukarı en fazla ulaşabildiği mesafe
    public float edgePadding = 0.8f; // ekran kenarında bırakılan boşluk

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

    private float highestY;                                  // en yüksek platformun y değeri
    private List<Vector2> normals = new List<Vector2>();     // son normal platformlar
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
        // oyuncunun çok altında kalan sinekleri tekrar yukarı al
        float limit = player.transform.position.y - 16f;
        foreach (Fly f in allFlies)
        {
            if (f.transform.position.y < limit) PlaceFly(f.transform);
        }
    }

    // 0 ile 1 arası: skor start'tan maxScore'a giderken zorluk artar
    float Ramp(float score, float start)
    {
        return Mathf.Clamp01((score - start) / Mathf.Max(1f, maxScore - start));
    }

    // Oyun başında sahnedeki platform, yay ve sinekleri bulup yerleştirir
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

        // oyuncunun hemen altındaki platform başlangıç platformu olur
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

        // geri kalanları aşağıdan yukarıya sırayla yerleştir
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

    // Aşağıda kalan platform: 6'da 1 ihtimalle yaya dönüşür, yoksa yukarı taşınır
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

    // Aşağıda kalan yay: çoğunlukla platforma dönüşür, bazen yeni yerine taşınır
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

    // Platformu yukarıda yeni bir yere koyar (türünü ve genişliğini de belirler)
    public void Place(Transform t)
    {
        PlatformType.Kind kind;
        Vector2 pos = NextPosition(false, out kind);

        PlatformType type = t.GetComponent<PlatformType>();
        type.SetKind(kind, pos.x);

        // yükseldikçe bazı platformlar daralır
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

    // Sineği ekranın üstünde rastgele bir yere koyar, yükseklik arttıkça daha çok sinek aktif olur
    void PlaceFly(Transform t)
    {
        float limitX = Mathf.Max(1f, ScreenBounds.HalfWidth() - edgePadding);
        float screenTop = Camera.main.transform.position.y + ScreenBounds.HalfHeight();
        Vector3 pos = new Vector3(Random.Range(-limitX, limitX), screenTop + Random.Range(2.5f, 8f), t.position.z);
        t.position = pos;

        Fly fly = t.GetComponent<Fly>();
        float d = Ramp(pos.y, flyStart);

        // flyStart'tan önce sinek yok, sonra 2 sinekle başlar, yükseldikçe hepsi aktif olur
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

    // Bir sonraki platformun konumunu ve türünü seçer
    Vector2 NextPosition(bool forceNormal, out PlatformType.Kind kind)
    {
        float limitX = Mathf.Max(1f, ScreenBounds.HalfWidth() - edgePadding);
        float circle = (ScreenBounds.HalfWidth() + 0.6f) * 2f;   // ekranın sağından çıkan soldan girer

        // platformlar arası boşluk yükseldikçe artar
        float gapD = Ramp(highestY, 0f);
        float minGap = Mathf.Lerp(startMinGap, endMinGap, gapD);
        float maxGap = Mathf.Lerp(startMaxGap, endMaxGap, gapD);
        float y = highestY + Random.Range(minGap, maxGap);
        Vector2 last = normals.Count > 0 ? normals[normals.Count - 1] : new Vector2(0f, y - 1f);

        // son normal platform çok aşağıda kaldıysa bu platform normal olmak zorunda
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

        // hareketli platform yanlara kayacağı için daha dar alana konur
        float range = limitX;
        if (kind == PlatformType.Kind.Moving) range = Mathf.Max(0.5f, limitX - PlatformType.MoveRange);
        float x = Random.Range(-range, range);

        // kırılan platform dışındakiler oyuncunun ulaşabileceği yerde olmalı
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

    // Son normal platformlardan en az birinden bu noktaya zıplanabiliyor mu?
    bool IsReachable(float x, float y, float circle)
    {
        foreach (Vector2 n in normals)
        {
            float dy = y - n.y;
            if (dy <= 0f || dy > reachY) continue;

            float dx = Mathf.Abs(x - n.x);
            dx = Mathf.Min(dx, circle - dx);   // ekranın diğer ucundan sarma
            if (dx <= reachX) return true;
        }
        return false;
    }
}
