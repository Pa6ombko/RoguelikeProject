using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Движение")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    [Header("Проверка земли")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Задержка прыжка")]
    public float jumpCooldown = 0.2f;

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 moveInput;
    private bool isGrounded;
    private bool jumpRequested;
    private float lastJumpTime;
    private bool isTouchingWall;
    private float turnTimer = 0f;
    private bool wasGroundedLastFrame;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        rb.freezeRotation = true;
        lastJumpTime = -jumpCooldown;
        if (PlayerPrefs.HasKey("PlayerPosX")){
        float x = PlayerPrefs.GetFloat("PlayerPosX");
        float y = PlayerPrefs.GetFloat("PlayerPosY");
        transform.position = new Vector3(x, y, 0);


        PlayerPrefs.DeleteKey("PlayerPosX");
        PlayerPrefs.DeleteKey("PlayerPosY");
    }


    if (PlayerPrefs.HasKey("PlayerHealth"))
    {
        int health = PlayerPrefs.GetInt("PlayerHealth");
        Entity entity = GetComponent<Entity>();
        if (entity != null)
            entity.currentHealth = health;
    }
    }

    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (jumpRequested && isGrounded && Time.time - lastJumpTime > jumpCooldown)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpRequested = false;
            lastJumpTime = Time.time;
        }

        if (moveInput.x > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput.x < 0)
            transform.localScale = new Vector3(-1, 1, 1);


        if (turnTimer > 0)
            turnTimer -= Time.deltaTime;

        UpdateAnimation();

        wasGroundedLastFrame = isGrounded;
    }

    void FixedUpdate()
    {
        if (!isGrounded && isTouchingWall)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (Mathf.Abs(contact.normal.x) > 0.7f)
                {
                    isTouchingWall = true;
                    return;
                }
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            isTouchingWall = false;
        }
    }

    void UpdateAnimation()
    {

        if (!isGrounded && rb.linearVelocity.y < -0.5f)
        {
            animator.SetInteger("State", 4);
        }
        // Прыжок: в воздухе, скорость вверх
        else if (!isGrounded && rb.linearVelocity.y > 0.5f)
        {
            animator.SetInteger("State", 2);
        }

        else if (isGrounded && Mathf.Abs(moveInput.x) > 0.1f)
        {
            animator.SetInteger("State", 1);
        }

        else if (isGrounded)
        {
            animator.SetInteger("State", 0);
        }
    }

    public void OnMove(InputValue value)
{
    Vector2 newInput = value.Get<Vector2>();


    if (moveInput.x != newInput.x && isGrounded && Mathf.Abs(moveInput.x) > 0.1f)
    {
        turnTimer = 0.2f;
    }

    moveInput = newInput;
}

    public void OnJump()
    {
        jumpRequested = true;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}