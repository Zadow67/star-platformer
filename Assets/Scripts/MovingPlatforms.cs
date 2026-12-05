
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatforms : MonoBehaviour
{
    [Header("Offset Settings")]
    public float xAxis = 9f;
    public float speed = 2f;

    private Rigidbody2D rb;
    private Collider2D platformCollider;
    private Vector2 startPosition;
    private Vector2 platformVelocity;
    private bool movingRight = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        platformCollider = GetComponent<Collider2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    void Start()
    {
        startPosition = rb.position;
    }

    void FixedUpdate()
    {
        float targetX = movingRight
            ? startPosition.x + xAxis
            : startPosition.x;

        float nextX = Mathf.MoveTowards(
            rb.position.x,
            targetX,
            speed * Time.fixedDeltaTime
        );

        Vector2 nextPosition = new Vector2(nextX, rb.position.y);

        platformVelocity =
            (nextPosition - rb.position) / Time.fixedDeltaTime;

        rb.MovePosition(nextPosition);

        if (Mathf.Approximately(nextX, targetX))
        {
            movingRight = !movingRight;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        PlayerMovement player = collision.gameObject
            .GetComponent<PlayerMovement>();

        if (player == null)
            return;

        // Only carry the player when contacting the top surface.
        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint2D contact = collision.GetContact(i);

            if (contact.normal.y < -0.5f)
            {
                player.SetPlatformVelocity(platformVelocity);
                return;
            }
        }

        player.SetPlatformVelocity(Vector2.zero);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        PlayerMovement player = collision.gameObject
            .GetComponent<PlayerMovement>();

        if (player != null)
        {
            player.SetPlatformVelocity(Vector2.zero);
        }
    }
}
