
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
        rb2d.velocity = Vector3.zero;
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

            if (rb2d.velocity.y > 0 && transform.position.y > topScore)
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
                Debug.Log("Player Fell!");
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

            rb2d.velocity = new Vector2(vx, rb2d.velocity.y);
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
        rb2d.velocity = new Vector2(rb2d.velocity.x, Mathf.Min(rb2d.velocity.y, velocity.y));
    }

    void OnCollisionEnter2D(Collision2D collision)
{
    if (collision.gameObject.CompareTag("Platform"))
    {
        PlatformType platformType = collision.gameObject.GetComponent<PlatformType>();
        if (platformType != null && platformType.kind == PlatformType.Kind.Breakable) return;

        lastPlatform = collision.transform;

        Debug.Log("Last Platform Updated: " + lastPlatform.position);

        ContactPoint2D contact = collision.GetContact(0);

        ParticleSystem newParticle = Instantiate(
            normaljumpParticle,
            contact.point,
            Quaternion.FromToRotation(Vector3.up, contact.normal)
        );

        newParticle.Play();

        Destroy(newParticle.gameObject, newParticle.main.duration + newParticle.main.startLifetime.constantMax);
    }
    
    if (collision.gameObject.CompareTag("FanPlatform"))
    {
        lastPlatform = collision.transform;
        StartCoroutine(ActivateTrail());
        Debug.Log("Last Platform Updated: " + lastPlatform.position);

        ContactPoint2D contact = collision.GetContact(0);

        ParticleSystem newParticle = Instantiate(
            fanjumpParticle,
            contact.point,
            Quaternion.FromToRotation(Vector3.up, contact.normal)
        );

        newParticle.Play();
        
        Destroy(newParticle.gameObject, newParticle.main.duration + newParticle.main.startLifetime.constantMax);
    }
}

    void PlayerFell()
    {
        playerLives--;
        UpdateHeartsUI();

        if (playerLives <= 0)
        {
            Debug.Log("Game Over - Going to Menu");
            SceneManager.LoadScene("Menu");
        }
        else if (lastPlatform != null)
        {
            transform.position = new Vector3(
                lastPlatform.position.x,
                lastPlatform.position.y + 1,
                transform.position.z
            );

            rb2d.velocity = Vector3.zero;
        }
        else
        {
            Debug.LogWarning("No Last Platform Found!");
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
