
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
    public bool IsStarted { get { return isStarted; } }
    private float topScore = 0.0f;

    public Text scoreText;
    private int bestScore;
    private int lastScore;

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
        rb2d.velocity = Vector3.zero;
        chTrail = transform.Find("VFX_FanJumpChTrail").gameObject;
        UpdateHeartsUI();

        bestScore = PlayerPrefs.GetInt("HighScore", 0);

        // oyun menüden gelince direkt başlar
        isStarted = true;
        rb2d.gravityScale = 5f;
    }

    void Update()
    {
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

            if (rb2d.velocity.y > 0 && transform.position.y > topScore)
            {
                topScore = transform.position.y;
            }

            int currentScore = Mathf.RoundToInt(topScore) + bonusScore;
            scoreText.text = "Score: " + currentScore;
            lastScore = currentScore;
            if (currentScore > bestScore) bestScore = currentScore;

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

    // oyun ortasında kapatılırsa da en yüksek skor kaybolmasın
    void OnApplicationQuit()
    {
        PlayerPrefs.SetInt("HighScore", bestScore);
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

            rb2d.velocity = new Vector2(vx, rb2d.velocity.y);
        }
    }

    public void AddScore(int amount)
    {
        bonusScore += amount;
    }

    public void Knockback(Vector2 velocity)
    {
        Sfx.Play("damage");
        knockX = velocity.x;
        knockTimer = knockDuration;
        rb2d.velocity = new Vector2(rb2d.velocity.x, Mathf.Min(rb2d.velocity.y, velocity.y));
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
            // skoru kaydet, menü bu değerleri gösterir
            PlayerPrefs.SetInt("HighScore", bestScore);
            PlayerPrefs.SetInt("LastScore", lastScore);
            PlayerPrefs.Save();

            Sfx.PlayPersistent("game_over");
            SceneManager.LoadScene("menu");
        }
        else if (lastPlatform != null)
        {
            Sfx.Play("damage");
            // son bastığı platformun üstüne geri koy
            transform.position = new Vector3(lastPlatform.position.x, lastPlatform.position.y + 1, transform.position.z);
            rb2d.velocity = Vector3.zero;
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
}
