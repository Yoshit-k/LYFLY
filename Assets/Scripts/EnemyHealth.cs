
using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 3;
    public int currentHealth;

    [Header("References")]
    public Animator animator;
    public Rigidbody2D rb;
    public Collider2D enemyCollider;

    private bool isDead = false;
    private bool isHit = false;
    private EnemyAudio enemyAudio;
    void Start()
    {
        enemyAudio = GetComponent<EnemyAudio>();
        currentHealth = maxHealth;

        if (animator == null)
            animator = GetComponent<Animator>();

        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (enemyCollider == null)
            enemyCollider = GetComponent<Collider2D>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead || isHit)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        Debug.Log("Enemy Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            if (enemyAudio != null)
                enemyAudio.PlayHit();

            StartCoroutine(HitAnimation());
        }
    }
    IEnumerator HitAnimation()
    {
        isHit = true;

        animator.SetBool("IsHit", true);

        yield return new WaitForSeconds(0.3f);

        animator.SetBool("IsHit", false);

        isHit = false;
    }


    void Die()
    {
        isDead = true;

        // Play enemy death sound
        if (enemyAudio != null)
            enemyAudio.PlayDie();

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.gravityScale = 0;
            rb.bodyType = RigidbodyType2D.Dynamic;

            // Slowly move the enemy downward
            rb.velocity = new Vector2(0f, -1.0f);
        }

        if (enemyCollider != null)
            enemyCollider.enabled = false;

        EnemyMovement movement = GetComponent<EnemyMovement>();

        if (movement != null)
            movement.enabled = false;

        // Stop contact damage after death
        EnemyContactDamage contactDamage =
            GetComponent<EnemyContactDamage>();

        if (contactDamage != null)
            contactDamage.SetDead();

        animator.SetBool("IsDead", true);

        Destroy(gameObject, 0.7f);
    }

}
