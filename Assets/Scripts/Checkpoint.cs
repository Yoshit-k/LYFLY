
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private bool activated = false;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated)
            return;

        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth =
                other.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.SetCheckpoint(transform);

                activated = true;

                animator.SetTrigger("Activate");

                Debug.Log("Checkpoint Activated!");
            }
        }
    }
}

