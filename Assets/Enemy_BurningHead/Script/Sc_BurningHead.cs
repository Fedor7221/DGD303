using UnityEngine;
using System.Collections;

public class EnemyController : MonoBehaviour
{
    [Header("Target")]
    public Transform player;
    private Controller playerController;
    [Header("Movement")]
    public float followSpeed = 5f;
    public float spawnHeight = 50f;

    [Header("Respawn")]
    public float respawnTime = 10f;

    [Header("Components")]
    public Animator animator;
    public BoxCollider2D boxCollider;

    private bool isDead = false;

    void Start()
    {
        // Find Player1
        GameObject playerObject = GameObject.Find("Player1");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogError("Player1 not found!");
            return;
        }
        if (playerObject != null)
        {
            player = playerObject.transform;
            playerController = playerObject.GetComponent<Controller>();
        }
        // Get components if not assigned
        if (animator == null)
            animator = GetComponent<Animator>();

        if (boxCollider == null)
            boxCollider = GetComponent<BoxCollider2D>();

        // Initial spawn
        SpawnEnemy();
    }

    void FixedUpdate()
    {
        if (player == null || isDead)
            return;

        // Follow Player1
        transform.position = Vector2.MoveTowards(
            transform.position,
            player.position,
            followSpeed * Time.fixedDeltaTime
        );
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead)
            return;

        if (other.gameObject.name == "Player1")
        {
            StartCoroutine(ExplodeAndRespawn());
        }
    }

    IEnumerator ExplodeAndRespawn()
    {
        isDead = true;

        // Disable collision
        boxCollider.enabled = false;

        // Reduce player health
        if (playerController != null)
        {
            playerController.TakeDamage(1);
        }

        // Play explosion animation
        animator.SetTrigger("Explode");

        // Wait 10 seconds
        yield return new WaitForSeconds(respawnTime);

        // Respawn
        SpawnEnemy();
    }

    void SpawnEnemy()
    {
        // Spawn position
        transform.position = new Vector3(
            player.position.x,
            player.position.y + spawnHeight,
            transform.position.z
        );

        // Reset animation
        animator.Rebind();
        animator.Update(0f);

        // Play Idle animation
        animator.Play("Idle", 0, 0f);

        // Enable collision
        boxCollider.enabled = true;

        isDead = false;
}
}


