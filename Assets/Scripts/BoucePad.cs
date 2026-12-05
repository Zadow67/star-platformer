
using UnityEngine;

public class BouncePad : MonoBehaviour
{
    public float bounceForce = 150f;
    public Animator animator;
    // audio manager
    audioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("audio").GetComponent<audioManager>();
    }

    private bool canBounce = true;

    private void OnTriggerEnter2D(Collider2D other)
    {

        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();

        canBounce = false;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x,bounceForce);

        animator.SetTrigger("Bounce");

        audioManager.playSFX(audioManager.bounce);

        Invoke(nameof(ResetBounce), 0.5f);
    }

    private void ResetBounce()
    {
        canBounce = true;
    }
}
