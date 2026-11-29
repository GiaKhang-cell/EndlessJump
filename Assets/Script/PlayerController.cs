using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Cài đặt lực nhảy")]
    public float forwardJumpSpeed = 6.5f;
    public float minJumpForce = 6f;
    public float maxJumpForce = 20f;
    public float chargeSpeed = 18f;

    private Rigidbody2D rb;
    private float currentJumpForce;
    private bool isGrounded = false;
    private bool isCharging = false;
    private bool isJumping = false;
    private bool isDead = false;
    private int score = 0;
    private GameObject lastPlatform;
    private PlatformMover currentPlatform;

    private float jumpTimer = 0f;

    void Start()
    {
        // Đảm bảo thời gian chạy bình thường mỗi khi bắt đầu hoặc chơi lại ván mới
        Time.timeScale = 1f;

        rb = GetComponent<Rigidbody2D>();
        currentJumpForce = minJumpForce;
    }

    void Update()
    {
        if (isDead) return;

        if (jumpTimer > 0f)
        {
            jumpTimer -= Time.deltaTime;
        }

        bool isHolding = (Mouse.current != null && Mouse.current.leftButton.isPressed) ||
                         (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed);

        bool isReleased = (Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame) ||
                          (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasReleasedThisFrame);

        if (isHolding && isGrounded && !isCharging && !isJumping)
        {
            isCharging = true;
            currentJumpForce = minJumpForce;
        }

        if (isHolding && isCharging)
        {
            currentJumpForce += chargeSpeed * Time.deltaTime;
            currentJumpForce = Mathf.Clamp(currentJumpForce, minJumpForce, maxJumpForce);

            float squashRatio = (currentJumpForce - minJumpForce) / (maxJumpForce - minJumpForce);
            transform.localScale = new Vector3(1f + squashRatio * 0.2f, 1f - squashRatio * 0.35f, 1f);
        }

        if (isReleased && isCharging)
        {
            Jump();
        }
    }

    void FixedUpdate()
    {
        if (isDead) return;

        if (isJumping)
        {
            rb.linearVelocity = new Vector2(forwardJumpSpeed, rb.linearVelocity.y);
        }
        else if (isGrounded && currentPlatform != null)
        {
            rb.linearVelocity = new Vector2(-currentPlatform.moveSpeed, rb.linearVelocity.y);
        }
    }

    void Jump()
    {
        isCharging = false;
        isGrounded = false;
        isJumping = true;
        jumpTimer = 0.12f;
        currentPlatform = null;
        transform.localScale = Vector3.one;

        transform.position += Vector3.up * 0.05f;
        rb.linearVelocity = new Vector2(forwardJumpSpeed, currentJumpForce);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        if (collision.gameObject.CompareTag("SafeGround"))
        {
            if (jumpTimer > 0f) return;

            isGrounded = true;
            isJumping = false;
            currentPlatform = collision.gameObject.GetComponentInParent<PlatformMover>();

            if (collision.gameObject != lastPlatform)
            {
                lastPlatform = collision.gameObject;
                score++;
                UnityEngine.Debug.Log("Điểm: " + score);
            }
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            Die();
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (isDead || jumpTimer > 0f) return;

        if (collision.gameObject.CompareTag("SafeGround") && !isJumping)
        {
            isGrounded = true;
            if (currentPlatform == null)
            {
                currentPlatform = collision.gameObject.GetComponentInParent<PlatformMover>();
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("SafeGround"))
        {
            isGrounded = false;
            currentPlatform = null;
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;
        isCharging = false;
        isJumping = false;
        currentPlatform = null;
        rb.linearVelocity = Vector2.zero;

        // Đóng băng toàn bộ game (bục ngừng trôi, nhân vật đứng hình)
        Time.timeScale = 0f;

        UnityEngine.Debug.Log("Game Over! Tổng điểm: " + score);
    }
}