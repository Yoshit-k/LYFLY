
using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    [Header("Audio Clips")]
    public AudioClip walkSound;
    public AudioClip jumpSound;
    public AudioClip shootSound;
    public AudioClip hitSound;
    public AudioClip dieSound;

    [Header("Audio Settings")]
    [Range(0f, 1f)]
    public float volume = 0.5f;

    private AudioSource audioSource;
    private float footstepTimer = 0f;
    public float footstepInterval = 0.35f;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.volume = volume;
    }

    public void PlayJump()
    {
        PlaySound(jumpSound);
    }

    public void PlayShoot()
    {
        PlaySound(shootSound);
    }

    public void PlayHit()
    {
        PlaySound(hitSound);
    }

    public void PlayDie()
    {
        PlaySound(dieSound);
    }

    public void PlayWalk()
    {
        if (walkSound == null)
            return;

        if (Time.time >= footstepTimer)
        {
            audioSource.PlayOneShot(walkSound, volume);
            footstepTimer = Time.time + footstepInterval;
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null)
            audioSource.PlayOneShot(clip, volume);
    }
}
