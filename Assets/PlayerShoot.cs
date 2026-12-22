using UnityEngine;

// Fareyle nişan alır, sol tıkla ateş eder
public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float cooldown = 0.3f;     // iki atış arası bekleme
    public float raiseTime = 0.4f;    // ateşten sonra silah bu kadar süre havada kalır

    [Header("Sprite'lar")]
    public Sprite idleSprite;         // silah inik
    public Sprite aimForward;         // yatay nişan
    public Sprite aimDiagonal;        // çapraz yukarı nişan
    public Sprite aimUp;              // dik yukarı nişan

    private Controller controller;
    private SpriteRenderer sr;
    private float nextShot;
    private float raisedUntil;
    private Vector2 aimDir = Vector2.right;

    void Start()
    {
        controller = GetComponent<Controller>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!controller.IsStarted) return;

        aimDir = GetAimDirection();

        if (Input.GetMouseButton(0) && Time.time >= nextShot)
        {
            Shoot();
        }
    }

    // Controller.Update'ten sonra çalışır: silahı indirir / kaldırır ve karakteri nişan yönüne çevirir
    void LateUpdate()
    {
        if (!controller.IsStarted) return;

        if (Time.time < raisedUntil)
        {
            sr.flipX = aimDir.x > 0;   // sprite sola bakıyor, sağa nişan alınca çevrilir
            sr.sprite = PickAimSprite();
        }
        else if (idleSprite != null)
        {
            sr.sprite = idleSprite;
        }
    }

    void Shoot()
    {
        nextShot = Time.time + cooldown;
        raisedUntil = Time.time + raiseTime;

        Vector3 muzzle = transform.position + (Vector3)(aimDir * 0.7f);
        float angle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
        Instantiate(bulletPrefab, muzzle, Quaternion.Euler(0f, 0f, angle));

        Sfx.Play("shoot", 0.7f);
    }

    // Farenin oyundaki yerine doğru yön
    Vector2 GetAimDirection()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.forward, transform.position);

        float distance;
        if (plane.Raycast(ray, out distance))
        {
            Vector3 point = ray.GetPoint(distance);
            Vector2 dir = point - transform.position;
            if (dir.sqrMagnitude > 0.01f) return dir.normalized;
        }
        return aimDir;
    }

    // Nişan yukarı doğru dikleştikçe farklı sprite seçer
    Sprite PickAimSprite()
    {
        float elevation = Mathf.Atan2(aimDir.y, Mathf.Abs(aimDir.x)) * Mathf.Rad2Deg;

        if (elevation > 65f && aimUp != null) return aimUp;
        if (elevation > 25f && aimDiagonal != null) return aimDiagonal;
        return aimForward;
    }
}
