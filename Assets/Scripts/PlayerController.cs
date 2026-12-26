
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float jumpForce = 12f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("References")]
    public Transform visual;
    public Animator animator;
    public PlayerAudio playerAudio;

    private Rigidbody2D rb;

    private float horizontalInput;
    private bool isRunning;
    private bool isGrounded;
    private bool wasGrounded;

    private int facingDirection = 1;
    private bool isDead = false;

    private int jumpsRemaining = 2;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (animator == null && visual != null)
        {
            animator = visual.GetComponent<Animator>();
        }
    }

    void Update()
    {
        if (isDead)
            return;

        horizontalInput = Input.GetAxisRaw("Horizontal");
        isRunning = Input.GetKey(KeyCode.LeftShift);

        isGrounded = Physics2D.OverlapCircle(
        groundCheck.position,
        groundCheckRadius,
        groundLayer
        );

        // Reset jumps only when the player lands
        if (isGrounded && !wasGrounded)
        {
            jumpsRemaining = 2;
        }

        wasGrounded = isGrounded;

        // Jump input
        if (Input.GetKeyDown(KeyCode.Space) && jumpsRemaining > 0)
        {
            if (playerAudio != null)
                playerAudio.PlayJump();

            rb.velocity = new Vector2(rb.velocity.x, jumpForce);

            jumpsRemaining--;
        }
        if (isGrounded && Mathf.Abs(horizontalInput) > 0.1f)
        {
            if (playerAudio != null)
                playerAudio.PlayWalk();
        }

        if (horizontalInput > 0)
            facingDirection = 1;
        else if (horizontalInput < 0)
            facingDirection = -1;

        visual.localScale = new Vector3(
            Mathf.Abs(visual.localScale.x) * facingDirection,
            visual.localScale.y,
            visual.localScale.z
        );

        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
            animator.SetBool("IsGrounded", isGrounded);
            animator.SetBool(
                "IsRunning",
                isRunning && Mathf.Abs(horizontalInput) > 0.1f
            );
        }
    }

    void FixedUpdate()
    {
        if (isDead)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        float currentSpeed = isRunning ? runSpeed : walkSpeed;

        rb.velocity = new Vector2(
            horizontalInput * currentSpeed,
            rb.velocity.y
        );
    }

    public void SetDead()
    {
        isDead = true;
        rb.velocity = Vector2.zero;
    }

    public void Revive()
    {
        isDead = false;
        rb.velocity = Vector2.zero;

        horizontalInput = 0f;
        jumpsRemaining = 2;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
