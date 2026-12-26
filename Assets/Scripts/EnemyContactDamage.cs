
using UnityEngine;

public class EnemyContactDamage : MonoBehaviour
{
    public int damage = 1;

    private bool isDead = false;

    public void SetDead()
    {
        isDead = true;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (isDead)
            return;

        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth =
                collision.gameObject.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }
    }
}

