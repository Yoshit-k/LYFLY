
using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 3;
    public int currentHealth;
    public int defaultHealth = 3;
    [Header("Lives")]
    public int maxLives = 3;
    public int currentLives;

    [Header("Checkpoint")]
    public Transform currentCheckpoint;
    public float respawnDelay = 1f;

    [Header("Damage Settings")]
    public float invincibilityDuration = 1f;
    public float blinkInterval = 0.1f;

    [Header("References")]
    public Animator animator;
    public PlayerController playerController;
    public SpriteRenderer playerSprite;

    private bool isDead = false;
    private bool isInvincible = false;

    private Vector3 startingPosition;
    private int enemyLayer;
    private PlayerAudio playerAudio;

    void Start()
    {
        playerAudio = GetComponent<PlayerAudio>();
        enemyLayer = LayerMask.NameToLayer("Enemy");
        currentHealth = maxHealth;
        currentLives = maxLives;

        startingPosition = transform.position;

        if (playerSprite == null)
            playerSprite = GetComponentInChildren<SpriteRenderer>();
    }

    public void AddExtraLife()
    {
        currentLives++;

        Debug.Log("Extra Life Collected! Lives: " + currentLives);
    }

    public void TakeDamage(int damage)
    {
        if (isDead || isInvincible)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);
        if (currentHealth <= 0)
        {
            LoseLife();
        }
        else
        {
            if (playerAudio != null)
                playerAudio.PlayHit();

            StartCoroutine(DamageBlink());
        }
    }
    public void AddExtraHeart()
    {
        maxHealth++;
        currentHealth++;

        currentHealth = Mathf.Min(currentHealth, maxHealth);

        Debug.Log("Extra Heart Collected!");
        Debug.Log("Health: " + currentHealth + "/" + maxHealth);
    }

    void LoseLife()
    {
        currentLives--;

        Debug.Log("Life lost! Remaining lives: " + currentLives);

        // Play death sound whenever health reaches zero
        if (playerAudio != null)
            playerAudio.PlayDie();

        if (currentLives <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(Respawn());
        }
    }

    IEnumerator Respawn()
    {
        isDead = true;

        if (playerController != null)
            playerController.SetDead();

        if (animator != null)
            animator.SetBool("IsDead", true);

        yield return new WaitForSeconds(respawnDelay);

        Vector3 respawnPosition = currentCheckpoint != null
            ? currentCheckpoint.position
            : startingPosition;

        transform.position = respawnPosition;

        currentHealth = defaultHealth;

        if (animator != null)
        {
            animator.Rebind();
            animator.Update(0f);
        }

        if (playerController != null)
            playerController.Revive();

        isDead = false;

        StartCoroutine(DamageBlink());

        Debug.Log("Player Respawned!");
    }

    // Call this when the player reaches a new checkpoint.
    public void SetCheckpoint(Transform newCheckpoint)
    {
        if (newCheckpoint == null)
            return;

        currentCheckpoint = newCheckpoint;

        Debug.Log("Checkpoint updated: " + newCheckpoint.name);
    }

    IEnumerator DamageBlink()
    {
        
        isInvincible = true;
        Physics2D.IgnoreLayerCollision(
     LayerMask.NameToLayer("Player"),
     enemyLayer,
     true
     );

        float timer = 0f;

        while (timer < invincibilityDuration)
        {
            playerSprite.enabled = !playerSprite.enabled;

            yield return new WaitForSeconds(blinkInterval);

            timer += blinkInterval;
        }

        playerSprite.enabled = true;
        isInvincible = false;
        Physics2D.IgnoreLayerCollision(
     LayerMask.NameToLayer("Player"),
     enemyLayer,
     false
     );
    }


    void Die()
    {
        isDead = true;
    

        if (playerController != null)
            playerController.SetDead();

        if (animator != null)
            animator.SetBool("IsDead", true);

        Debug.Log("GAME OVER!");

        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
    }


    // TEMPORARY TEST - Press H to take damage
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage(1);
        }
    }
}

