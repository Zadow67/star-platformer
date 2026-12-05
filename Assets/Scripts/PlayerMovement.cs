using System;
using System.Runtime.ConstrainedExecution;
using Unity.Hierarchy;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static UnityEngine.Audio.ProcessorInstance;
public class PlayerMovement : MonoBehaviour
{
    public Animator animator;
    public ParticleSystem smokeFX;
    public ParticleSystem doubleJumpFX;
    private bool isFacingRight = true;
    private float facingDirection;
    public Rigidbody2D rb;
    [Header("Movement")]
    public float movementSpeed = 5f;
    float horizontalMovement;
    [Header("Jumping")]
    public float jumpPower = 10f;
    public int maxJumps = 2;
    private int jumpsRemaining;

    [Header("Gravity")]
    public float baseGravity = 2f;
    public float maxfallspeed = 18f;
    public float FallSpeedMultipiler = 2f;

    [Header("GroundCheck")]
    public Transform groundCheckPos;
    public Vector2 groundcheckSize = new Vector2(0.5f, 0.5f);
    public LayerMask groundLayer;
    private bool isGrounded;

    [Header("WallCheck")]
    public Transform wallCheckPos;
    public Vector2 wallcheckSize = new Vector2(0.5f, 0.5f);
    public LayerMask wallLayer;

    [Header("wallMovement")]
    public float wallSlideSpeed = 2f;
    private bool isWalling;
    private bool isWallSliding;

    [Header("fixDoubleJumpEffect")]
    public ParticleSystem ParticleSystemDoubleJump;
    public Sprite spriteJumpRight;
    public Sprite spriteJumpLeft;


    [Header("SpikeCheck")]
    public LayerMask spikeLayer;
    private bool onSpike;

    // wall jump
    bool isWallJumping;
    float wallJumpDirection;
    float wallJumpTime = 0.5f;
    float wallJumpTimer;
    public Vector2 wallJumpPower = new Vector2(5f, 10f);

    private Vector2 platformVelocity;

    // audio manager
    audioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("audio").GetComponent<audioManager>();
    }

    void Start()
    {
    }
    void Update()
    {
        if (onSpike) return;

        GroundCheck();
        WallCheck();
        Gravity();
        wallSlide();
        wallJump();
        spikeDeath();

        if (!isWallJumping)
        {
            rb.linearVelocity = new Vector2(horizontalMovement * movementSpeed + platformVelocity.x, rb.linearVelocity.y);
            flip();
        }
        animator.SetFloat("yVelocity", rb.linearVelocityY);
        animator.SetFloat("magnitude", Mathf.Abs(horizontalMovement * movementSpeed));
        animator.SetBool("isWallSliding", isWallSliding);
    }




    public void move(InputAction.CallbackContext context)
    {
        horizontalMovement = context.ReadValue<Vector2>().x;
    }
    public void jump(InputAction.CallbackContext context)
    {
        if (jumpsRemaining > 0 && !isWallSliding) { 
            if (context.performed)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpPower);
                jumpsRemaining--;
                playJumpEffect();
            }
            else if (context.canceled)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocityX, rb.linearVelocityY * 0.5f);
                jumpsRemaining--;
                playJumpEffect();

            }
        }
        if (context.performed && wallJumpTimer > 0f)
        {
            isWallJumping = true;
            rb.linearVelocity = new Vector2(wallJumpDirection * wallJumpPower.x, wallJumpPower.y);
            wallJumpTimer = 0;
            playJumpEffect();


            // forced flip
            if (transform.localScale.x != wallJumpDirection)
            {
                Vector2 lclscale = transform.localScale;
                lclscale.x *= -1;
                transform.localScale = lclscale;
                isFacingRight = !isFacingRight;
            }

            Invoke(nameof(cancleWallJump), wallJumpTime + 0.1f); // wall jump = 0.5f and jump agian after 0.6f
        }
    }

    private void playJumpEffect()
    {
        animator.SetTrigger("jump");
        if (jumpsRemaining == 1)
        {
            smokeFX.Play();
            
        }
        if (jumpsRemaining == 0)
        {
            doubleJumpFX.Play();

            if (isFacingRight)
            {
                ParticleSystemDoubleJump.transform.localRotation = Quaternion.Euler(0, 180, 0);
                ParticleSystemDoubleJump.textureSheetAnimation.SetSprite(0, spriteJumpRight);
            }
            else
            {
                ParticleSystemDoubleJump.transform.localRotation = Quaternion.identity;
                ParticleSystemDoubleJump.textureSheetAnimation.SetSprite(0, spriteJumpLeft);
            }

            if (facingDirection == 1)
            {
                ParticleSystemDoubleJump.textureSheetAnimation.SetSprite(0, spriteJumpRight);
            }
            else
            {
                ParticleSystemDoubleJump.textureSheetAnimation.SetSprite(0, spriteJumpLeft);
            }
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(groundCheckPos.position, groundcheckSize);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(wallCheckPos.position, wallcheckSize);
    }

    private void GroundCheck()
    {
        if (Physics2D.OverlapBox(groundCheckPos.position, groundcheckSize, 0, groundLayer))
        {
            jumpsRemaining = maxJumps;
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }
    }

    private void WallCheck()
    {
        if (Physics2D.OverlapBox(wallCheckPos.position, wallcheckSize, 0, wallLayer))
        {
            isWalling = true;
        }
        else
        {
            isWalling = false;
        }
    }
    private void flip()
    {
        if (isFacingRight && horizontalMovement < 0 || !isFacingRight && horizontalMovement > 0)
        {
            Vector2 lclscale = transform.localScale;
            lclscale.x *= -1;
            facingDirection = lclscale.x;
            transform.localScale = lclscale;
            isFacingRight = !isFacingRight;
            smokeFX.Play();
        }
    }

    private void Gravity()
    {
        if (rb.linearVelocityY < 0)
        {
            rb.gravityScale = baseGravity * FallSpeedMultipiler; // Fall Speed Increase
            rb.linearVelocity = new Vector2(rb.linearVelocityX, Mathf.Max(rb.linearVelocityY, -maxfallspeed));
        }
        else
        {
            rb.gravityScale = baseGravity;
        }
    }

    private void wallSlide()
    {
        if (!isGrounded && isWalling && horizontalMovement != 0)
        {
            smokeFX.Play();
            isWallSliding = true;
            rb.linearVelocity = new Vector2(rb.linearVelocityX, Mathf.Max(rb.linearVelocityY, -wallSlideSpeed));
        }
        else
        {
            isWallSliding = false;
        }
    }

    private void wallJump()
    {
        if (isWallSliding)
        {
            isWallJumping = false;
            wallJumpDirection = -transform.localScale.x;
            wallJumpTimer = wallJumpTime;

            CancelInvoke(nameof(cancleWallJump));
        }
        else if (wallJumpTimer > 0f)
        {
            wallJumpTimer -= Time.deltaTime;
        }

    }


    private void cancleWallJump()
    {
        isWallJumping = false;
    }

    public void SetPlatformVelocity(Vector2 velocity)
    {
        platformVelocity = velocity;
    }

    private void spikeDeath()
    {
        if (!onSpike && Physics2D.OverlapBox(groundCheckPos.position, groundcheckSize, 0, spikeLayer))
        {
            audioManager.playSFX(audioManager.death);
            HandleDeath();
        }
    }

    private async void HandleDeath()
    {
        onSpike = true;
        GetComponent<BoxCollider2D>().enabled = false;
        rb.linearVelocity = new Vector2(-rb.linearVelocity.x, 5f);
        Time.timeScale = 0.4f;
        await Awaitable.WaitForSecondsAsync(0.5f, destroyCancellationToken);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

