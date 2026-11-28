
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Cài đặt lực nhảy")]
    public float forwardJumpSpeed = 4.5f; // Tốc độ bay tới khi nhảy
    public float minJumpForce = 6f;       // Lực nhảy lên tối thiểu
    public float maxJumpForce = 18f;      // Lực nhảy lên tối đa
    public float chargeSpeed = 18f;       // Tốc độ tích lực

    private Rigidbody2D rb;
    private float currentJumpForce;
    private bool isGrounded = false;
    private bool isCharging = false;
    private bool isDead = false;
    private int score = 0;
    private GameObject lastPlatform;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentJumpForce = minJumpForce;
    }

    void Update()
    {
        if (isDead) return;

      

        bool isPressedDown = (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) ||
                             (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame);

        bool isHolding = (Mouse.current != null && Mouse.current.leftButton.isPressed) ||
                         (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed);

        bool isReleased = (Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame) ||
                          (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasReleasedThisFrame);

        // 1. Bắt đầu giữ màn hình để tụ lực
        if (isPressedDown && isGrounded)
        {
            isCharging = true;
            currentJumpForce = minJumpForce;
        }

        // 2. Đang giữ -> Tăng lực & ép lùn nhân vật
        if (isHolding && isCharging)
        {
            currentJumpForce += chargeSpeed * Time.deltaTime;
            currentJumpForce = Mathf.Clamp(currentJumpForce, minJumpForce, maxJumpForce);

            float squashRatio = (currentJumpForce - minJumpForce) / (maxJumpForce - minJumpForce);
            transform.localScale = new Vector3(1f + squashRatio * 0.2f, 1f - squashRatio * 0.35f, 1f);
        }

        // 3. Thả tay -> Nhảy vọt chéo về phía trước!
        if (isReleased && isCharging)
        {
            Jump();
        }
    }

    void Jump()
    {
        isCharging = false;
        isGrounded = false;
        transform.localScale = Vector3.one;

        // Bay tới phía trước với vận tốc forwardJumpSpeed và bật lên cao
        rb.linearVelocity = new Vector2(forwardJumpSpeed, 0f);
        rb.AddForce(Vector2.up * currentJumpForce, ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        if (collision.gameObject.CompareTag("SafeGround"))
        {
            isGrounded = true;
            // Đáp xuống mặt cột là dừng trượt ngang ngay lập tức để đứng vững
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

            if (collision.gameObject != lastPlatform)
            {
                lastPlatform = collision.gameObject;
                score++;
                Debug.Log("Điểm: " + score);
            }
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            Die();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("SafeGround"))
        {
            isGrounded = false;
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;
        isCharging = false;
        rb.linearVelocity = Vector2.zero;
        Debug.Log("Game Over! Tổng điểm: " + score);
    }
}