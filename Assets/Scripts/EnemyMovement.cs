
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public Transform leftPoint;
    public Transform rightPoint;
    public float speed = 2f;

    [Header("Sprite Direction")]
    public bool startsFacingLeft = false;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private int direction = 1;
    private float leftLimit;
    private float rightLimit;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        leftLimit = leftPoint.position.x;
        rightLimit = rightPoint.position.x;
    }

    void Update()
    {
        if (transform.position.x >= rightLimit)
            direction = -1;
        else if (transform.position.x <= leftLimit)
            direction = 1;

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = startsFacingLeft
                ? direction > 0
                : direction < 0;
        }
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(direction * speed, rb.velocity.y);
    }
}
