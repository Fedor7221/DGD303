using System.Collections.Generic;
using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float cooldown = 0.3f;
    public float raiseTime = 0.4f;

    public Sprite idleSprite;
    public Sprite aimForward;
    public Sprite aimDiagonal;
    public Sprite aimUp;

    private List<GameObject> bulletPool = new List<GameObject>();
    private SpriteRenderer sr;
    private float nextShot;
    private float raisedUntil;
    private Vector2 aimDir = Vector2.right;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        Vector3 mouse = Input.mousePosition;
        mouse.z = Mathf.Abs(Camera.main.transform.position.z);
        Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(mouse);
        aimDir = (mouseWorld - (Vector2)transform.position).normalized;

        if (Input.GetMouseButton(0) && Time.time >= nextShot)
        {
            Shoot();
        }
    }

    void LateUpdate()
    {
        if (Time.time >= raisedUntil)
        {
            sr.sprite = idleSprite;
            return;
        }

        sr.flipX = aimDir.x > 0;
        if (aimDir.y > 0.9f) sr.sprite = aimUp;
        else if (aimDir.y > 0.4f) sr.sprite = aimDiagonal;
        else sr.sprite = aimForward;
    }

    void Shoot()
    {
        nextShot = Time.time + cooldown;
        raisedUntil = Time.time + raiseTime;

        float angle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;

        GameObject bullet = GetBullet();
        bullet.transform.position = transform.position + (Vector3)(aimDir * 0.7f);
        bullet.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        bullet.SetActive(true);

        Sfx.Play("shoot", 0.7f);
    }

    GameObject GetBullet()
    {
        foreach (GameObject bullet in bulletPool)
        {
            if (!bullet.activeSelf) return bullet;
        }

        GameObject newBullet = Instantiate(bulletPrefab);
        newBullet.SetActive(false);
        bulletPool.Add(newBullet);
        return newBullet;
    }
}
