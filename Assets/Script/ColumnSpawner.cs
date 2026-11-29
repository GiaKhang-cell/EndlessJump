using System.Collections.Generic;
using UnityEngine;

public class ColumnSpawner : MonoBehaviour
{
    [Header("Kéo thả Prefab & Player vào đây")]
    public GameObject columnPrefab; // Mẫu cái bục (Column) trong thư mục Prefabs
    public Transform player;        // Đối tượng Player trong Hierarchy

    [Header("Cài đặt khoảng cách & độ cao")]
    public float minDistanceX = 8.5f;  // Khoảng cách ngang gần nhất giữa 2 bục
    public float maxDistanceX = 11.5f; // Khoảng cách ngang xa nhất giữa 2 bục
    public float minY = -3.5f;         // Độ cao thấp nhất của bục
    public float maxY = -1.0f;         // Độ cao cao nhất của bục

    [Header("Vị trí bục khởi đầu dưới chân Player")]
    public float startOffsetY = -2.2f; // Độ lệch Y từ tâm Player xuống tâm bục

    private GameObject lastSpawnedColumn;
    private List<GameObject> activeColumns = new List<GameObject>();

    void Start()
    {
        if (player == null || columnPrefab == null) return;

        // 1. Sinh ngay 1 bục cố định dưới chân Player lúc bắt đầu
        Vector3 startPos = new Vector3(player.position.x, player.position.y + startOffsetY, 0f);
        GameObject firstCol = Instantiate(columnPrefab, startPos, Quaternion.identity);
        activeColumns.Add(firstCol);
        lastSpawnedColumn = firstCol;

        // 2. Sinh sẵn 2 bục kế tiếp phía trước
        SpawnNextColumn();
        SpawnNextColumn();
    }

    void Update()
    {
        if (player == null || columnPrefab == null || lastSpawnedColumn == null) return;

        // 1. Khi bục cuối cùng trôi sang trái tới gần mép phải Camera -> sinh tiếp bục mới nối đuôi vô tận!
        if (lastSpawnedColumn.transform.position.x < player.position.x + 15f)
        {
            SpawnNextColumn();
        }

        // 2. Tự động xóa những bục đã trôi quá xa phía sau mép trái màn hình
        if (activeColumns.Count > 0 && activeColumns[0] != null)
        {
            if (activeColumns[0].transform.position.x < player.position.x - 15f)
            {
                Destroy(activeColumns[0]);
                activeColumns.RemoveAt(0);
            }
        }
    }

    void SpawnNextColumn()
    {
        float randomDistance = UnityEngine.Random.Range(minDistanceX, maxDistanceX);
        float spawnX = lastSpawnedColumn.transform.position.x + randomDistance;
        float randomY = UnityEngine.Random.Range(minY, maxY);

        Vector3 spawnPos = new Vector3(spawnX, randomY, 0f);
        GameObject newCol = Instantiate(columnPrefab, spawnPos, Quaternion.identity);

        activeColumns.Add(newCol);
        lastSpawnedColumn = newCol;
    }
}