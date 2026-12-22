using System.Collections.Generic;
using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float cooldown = 0.3f;
    public float raiseTime = 0.4f;

    [Header("Sprite'lar")]
    public Sprite idleSprite;
    public Sprite aimForward;
    public Sprite aimDiagonal;
    public Sprite aimUp;

    public int poolSize = 10;

    private List<GameObject> bulletPool = new List<GameObject>();
    private SpriteRenderer sr;
    private float nextShot;
    private float raisedUntil;
    private Vector2 aimDir = Vector2.right;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        for (int i = 0; i < poolSize; i++)
        {
            GameObject bullet = Instantiate(bulletPrefab);
            bullet.SetActive(false);
            bulletPool.Add(bullet);
        }
    }

    GameObject GetBullet()
    {
        foreach (GameObject bullet in bulletPool)
        {
            if (!bullet.activeSelf) return bullet;
        }

        GameObject extra = Instantiate(bulletPrefab);
        extra.SetActive(false);
        bulletPool.Add(extra);
        return extra;
    }

    void Update()
    {
        aimDir = GetAimDirection();

        if (Input.GetMouseButton(0) && Time.time >= nextShot)
        {
            Shoot();
        }
    }

    void LateUpdate()
    {
        if (Time.time < raisedUntil)
        {
            sr.flipX = aimDir.x > 0;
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

        GameObject bullet = GetBullet();
        bullet.transform.position = muzzle;
        bullet.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        bullet.SetActive(true);

        Sfx.Play("shoot", 0.7f);
    }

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

    Sprite PickAimSprite()
    {
        float elevation = Mathf.Atan2(aimDir.y, Mathf.Abs(aimDir.x)) * Mathf.Rad2Deg;

        if (elevation > 65f && aimUp != null) return aimUp;
        if (elevation > 25f && aimDiagonal != null) return aimDiagonal;
        return aimForward;
    }
}
