
using UnityEngine;

public class ExtraLife : MonoBehaviour
{
    public AudioClip collectSound;
    public float soundVolume = 1f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth =
                other.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.AddExtraLife();

                if (collectSound != null)
                {
                    AudioSource.PlayClipAtPoint(
                        collectSound,
                        transform.position,
                        soundVolume
                    );
                }

                Destroy(gameObject);
            }
        }
    }
}
