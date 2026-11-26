
using UnityEngine;
using UnityEngine.InputSystem; // Thêm thư viện này

public class PlayerController : MonoBehaviour
{
    [Header("Cài đặt lực nhảy")]
    public float minJumpForce = 6f;
    public float maxJumpForce = 18f;
    public float chargeSpeed = 16f;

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

        // Hỗ trợ cả chuột trái trên PC lẫn chạm ngón tay trên điện thoại
        bool isPressedDown = (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) ||
                             (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame);

        bool isHolding = (Mouse.current != null && Mouse.current.leftButton.isPressed) ||
                         (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed);

        bool isReleased = (Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame) ||
                          (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasReleasedThisFrame);

        if (isPressedDown && isGrounded)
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

    void Jump()
    {
        isCharging = false;
        isGrounded = false;
        transform.localScale = Vector3.one;

        rb.linearVelocity = new Vector2(0f, 0f);
        rb.AddForce(Vector2.up * currentJumpForce, ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        if (collision.gameObject.CompareTag("SafeGround"))
        {
            isGrounded = true;

            if (collision.gameObject != lastPlatform)
            {
                lastPlatform = collision.gameObject;
                score++;
                Debug.Log("Điểm: " + score);
            }
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            isDead = true;
            isCharging = false;
            Debug.Log("Game Over! Tổng điểm: " + score);
        }
    }
}