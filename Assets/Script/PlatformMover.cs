using UnityEngine;

public class PlatformMover : MonoBehaviour
{
    public float moveSpeed = 3.5f;
    public float destroyX = -10f; // Trôi quá mép trái màn hình thì tự xóa

    void Update()
    {
        transform.Translate(Vector2.left * moveSpeed * Time.deltaTime);

        if (transform.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }
}