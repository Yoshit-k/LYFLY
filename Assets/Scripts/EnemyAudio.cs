
using UnityEngine;

public class EnemyAudio : MonoBehaviour
{
    [Header("Audio Clips")]
    public AudioClip hitSound;
    public AudioClip dieSound;
    public AudioClip crawlingSound;

    [Header("Volume")]
    [Range(0f, 1f)]
    public float volume = 0.5f;

    [Range(0f, 1f)]
    public float crawlingVolume = 0.35f;

    private AudioSource audioSource;
    private AudioSource crawlingAudioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;

        // Separate AudioSource for crawling
        crawlingAudioSource = gameObject.AddComponent<AudioSource>();

        crawlingAudioSource.clip = crawlingSound;
        crawlingAudioSource.playOnAwake = false;
        crawlingAudioSource.loop = true;
        crawlingAudioSource.volume = crawlingVolume;
        crawlingAudioSource.spatialBlend = 1f;
        crawlingAudioSource.minDistance = 2f;
        crawlingAudioSource.maxDistance = 10f;
    }

    void Start()
    {
        PlayCrawling();
    }

    public void PlayHit()
    {
        PlaySound(hitSound);
    }

    public void PlayDie()
    {
        StopCrawling();
        PlaySound(dieSound);
    }

    public void PlayCrawling()
    {
        if (crawlingSound != null && !crawlingAudioSource.isPlaying)
        {
            crawlingAudioSource.clip = crawlingSound;
            crawlingAudioSource.volume = crawlingVolume;
            crawlingAudioSource.Play();
        }
    }

    public void StopCrawling()
    {
        if (crawlingAudioSource != null)
            crawlingAudioSource.Stop();
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null)
            audioSource.PlayOneShot(clip, volume);
    }
}
