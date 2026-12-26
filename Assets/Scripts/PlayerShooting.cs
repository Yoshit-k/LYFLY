
using UnityEngine;
using System.Collections;

public class PlayerShooting : MonoBehaviour
{
    [Header("Shooting")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.3f;
    public float shootingDelay = 0.2f;

    [Header("References")]
    public Transform visual;
    public Animator animator;
    public AnimationClip attackClip;

    private float nextFireTime;
    private int facingDirection = 1;
    private Coroutine attackCoroutine;

    void Update()
    {
        facingDirection = visual.localScale.x >= 0 ? 1 : -1;

        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;

            if (attackCoroutine != null)
            {
                StopCoroutine(attackCoroutine);
            }

            attackCoroutine = StartCoroutine(AttackRoutine());
        }
    }

    IEnumerator AttackRoutine()
    {
        animator.SetBool("IsAttacking", true);

        // Wait until the character reaches the shooting pose
        yield return new WaitForSeconds(shootingDelay);
        PlayerAudio playerAudio = GetComponent<PlayerAudio>();

        if (playerAudio != null)
            playerAudio.PlayShoot();
        // Create the bullet
        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity
        );
       

        Bullet bulletScript = bullet.GetComponent<Bullet>();

        if (bulletScript != null)
        {
            bulletScript.SetDirection(facingDirection);
        }

        // Wait for the remaining attack animation
        float remainingTime = Mathf.Max(
            0f,
            attackClip.length - shootingDelay
        );

        yield return new WaitForSeconds(remainingTime);

        // Return to normal animation
        animator.SetBool("IsAttacking", false);

        attackCoroutine = null;
    }
}
