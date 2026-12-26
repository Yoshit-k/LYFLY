
using UnityEngine;

public class ExtraHeart : MonoBehaviour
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
                playerHealth.AddExtraHeart();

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
