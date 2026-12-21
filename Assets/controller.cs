
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Controller : MonoBehaviour
{
    private Rigidbody2D rb2d;
    private float moveInput;
    private float speed = 10f;
    public GameObject chTrail;
    public float trailDuration = 3f;
    public ParticleSystem normaljumpParticle;
    public ParticleSystem fanjumpParticle;
    private bool isStarted = false;
    private float topScore = 0.0f;

    public Text scoreText;
    public Text startText;

    private int playerLives = 3;
    public Image[] hearts;

    private Transform lastPlatform;

    private int bonusScore = 0;
    private float knockX;
    private float knockTimer;
    private const float knockDuration = 0.35f;

    private Vector3 originalScoreScale;
    private int lastDisplayedScore = 0;
    private Coroutine scorePunchCoroutine;

    void Start()
    {
        originalScoreScale = scoreText.transform.localScale;
        rb2d = GetComponent<Rigidbody2D>();
        rb2d.gravityScale = 0;
        rb2d.linearVelocity = Vector3.zero;
        chTrail = transform.Find("VFX_FanJumpChTrail").gameObject;
        UpdateHeartsUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isStarted == false)
        {
            isStarted = true;
            startText.gameObject.SetActive(false);
            rb2d.gravityScale = 5f;
        }

        if (isStarted == true)
        {
            if (moveInput < 0)
            {
                GetComponent<SpriteRenderer>().flipX = false;
            }
            else
            {
                GetComponent<SpriteRenderer>().flipX = true;
            }

            if (rb2d.linearVelocity.y > 0 && transform.position.y > topScore)
            {
                topScore = transform.position.y;
            }

            int currentScore = Mathf.RoundToInt(topScore) + bonusScore;
            scoreText.text = "Score: " + currentScore;

            if (currentScore > lastDisplayedScore)
            {
                lastDisplayedScore = currentScore;
                if (scorePunchCoroutine != null) StopCoroutine(scorePunchCoroutine);
                scorePunchCoroutine = StartCoroutine(ScorePunch());
            }

            if (transform.position.y + 30 < topScore)
            {
                PlayerFell();
            }
        }
    }

    void FixedUpdate()
    {
        if (isStarted == true)
        {
            moveInput = Input.GetAxis("Horizontal");
            float vx = moveInput * speed;

            if (knockTimer > 0f)
            {
                knockTimer -= Time.fixedDeltaTime;
                vx = Mathf.Lerp(vx, knockX, Mathf.Clamp01(knockTimer / knockDuration));
            }

            rb2d.linearVelocity = new Vector2(vx, rb2d.linearVelocity.y);
        }
    }

    public void AddScore(int amount)
    {
        bonusScore += amount;
    }

    public void Knockback(Vector2 velocity)
    {
        knockX = velocity.x;
        knockTimer = knockDuration;
        rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, Mathf.Min(rb2d.linearVelocity.y, velocity.y));
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
        {
            // kırılan platforma basınca zıplama efekti yok
            PlatformType platformType = collision.gameObject.GetComponent<PlatformType>();
            if (platformType != null && platformType.kind == PlatformType.Kind.Breakable) return;

            lastPlatform = collision.transform;
            SpawnParticle(normaljumpParticle, collision);
        }

        if (collision.gameObject.CompareTag("FanPlatform"))
        {
            lastPlatform = collision.transform;
            StartCoroutine(ActivateTrail());
            SpawnParticle(fanjumpParticle, collision);
        }
    }

    // Çarpma noktasında parçacık efekti oluşturur, süresi dolunca siler
    void SpawnParticle(ParticleSystem prefab, Collision2D collision)
    {
        ContactPoint2D contact = collision.GetContact(0);
        ParticleSystem effect = Instantiate(prefab, contact.point, Quaternion.FromToRotation(Vector3.up, contact.normal));
        effect.Play();
        Destroy(effect.gameObject, effect.main.duration + effect.main.startLifetime.constantMax);
    }

    void PlayerFell()
    {
        playerLives--;
        UpdateHeartsUI();

        if (playerLives <= 0)
        {
            SceneManager.LoadScene("Menu");
        }
        else if (lastPlatform != null)
        {
            // son bastığı platformun üstüne geri koy
            transform.position = new Vector3(lastPlatform.position.x, lastPlatform.position.y + 1, transform.position.z);
            rb2d.linearVelocity = Vector3.zero;
        }
    }

    void UpdateHeartsUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].enabled = i < playerLives;
        }
    }

    IEnumerator ActivateTrail()
    {
        chTrail.SetActive(true);

        yield return new WaitForSeconds(trailDuration);

        chTrail.SetActive(false);
    }

    IEnumerator ScorePunch()
    {
        const float duration = 0.05f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float scale = 1f + Mathf.Sin(elapsed / duration * Mathf.PI);
            scoreText.transform.localScale = originalScoreScale * scale;
            yield return null;
        }

        scoreText.transform.localScale = originalScoreScale;
        scorePunchCoroutine = null;
    }
    public void TakeDamage(int damage)
    {
        playerLives -= damage;
        playerLives = Mathf.Max(0, playerLives);

        UpdateHeartsUI();

        if (playerLives <= 0)
        {
            SceneManager.LoadScene("Menu");
        }
    }
}
