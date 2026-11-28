using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;          // Kéo Player vào đây
    public float autoScrollSpeed = 2f; // Tốc độ Camera tự trôi sang phải
    public float leadOffsetX = 2.5f;   // Khoảng cách giữ nhân vật nếu nhảy vọt lên trước

    void LateUpdate()
    {
        // 1. Camera luôn tự động trôi sang phải
        float newX = transform.position.x + autoScrollSpeed * Time.deltaTime;

        // 2. Nếu nhân vật nhảy tiến lên nhanh hơn tốc độ trôi của Camera thì Camera bám theo
        if (player != null && player.position.x + leadOffsetX > newX)
        {
            newX = player.position.x + leadOffsetX;
        }

        transform.position = new Vector3(newX, transform.position.y, transform.position.z);
    }
}