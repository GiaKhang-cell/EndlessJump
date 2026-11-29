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

    private float jumpTimer = 0f; // Bộ đếm chống dính bục ngay khoảnh khắc vừa bật nhảy

    void Start()
    {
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
            // Ép cứng vận tốc bay sang phải trong suốt thời gian bay trên không
            rb.linearVelocity = new Vector2(forwardJumpSpeed, rb.linearVelocity.y);
        }
        else if (isGrounded && currentPlatform != null)
        {
            // Trôi sang trái cùng tốc độ với bục khi đang đứng
            rb.linearVelocity = new Vector2(-currentPlatform.moveSpeed, rb.linearVelocity.y);
        }
    }

    void Jump()
    {
        isCharging = false;
        isGrounded = false;
        isJumping = true;
        jumpTimer = 0.12f; // Khóa kiểm tra tiếp đất trong 0.12s đầu để thoát hẳn khỏi mặt bục
        currentPlatform = null;
        transform.localScale = Vector3.one;

        // Nhấc nhẹ nhân vật lên 0.05 đơn vị để không bao giờ bị cấn collider lúc phình lại scale
        transform.position += Vector3.up * 0.05f;

        rb.linearVelocity = new Vector2(forwardJumpSpeed, currentJumpForce);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        if (collision.gameObject.CompareTag("SafeGround"))
        {
            // Bỏ qua nếu vừa mới bấm nhảy chưa được 0.12 giây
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

        // Đảm bảo luôn nhận diện đang đứng trên bục kể cả khi vừa trượt nhẹ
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
        UnityEngine.Debug.Log("Game Over! Tổng điểm: " + score);
    }
}