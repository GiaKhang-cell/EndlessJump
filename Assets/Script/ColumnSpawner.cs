using System.Collections.Generic;
using UnityEngine;

public class ColumnSpawner : MonoBehaviour
{
    [Header("Kéo thả Prefab & Player vào đây")]
    public GameObject columnPrefab;
    public Transform player;

    [Header("Cài đặt khoảng cách & độ cao")]
    public float minDistanceX = 5.0f;
    public float maxDistanceX = 9.5f;
    public float minY = -3.5f;
    public float maxY = 0.0f;
    public float maxStepUp = 2.2f; // Độ cao chênh lệch tối đa cho phép giữa 2 bục liên tiếp

    [Header("Vị trí bục khởi đầu dưới chân Player")]
    public float startOffsetY = -2.2f;

    private GameObject lastSpawnedColumn;
    private List<GameObject> activeColumns = new List<GameObject>();

    void Start()
    {
        if (player == null || columnPrefab == null) return;

        Vector3 startPos = new Vector3(player.position.x, player.position.y + startOffsetY, 0f);
        GameObject firstCol = Instantiate(columnPrefab, startPos, Quaternion.identity);
        activeColumns.Add(firstCol);
        lastSpawnedColumn = firstCol;

        SpawnNextColumn();
        SpawnNextColumn();
    }

    void Update()
    {
        if (player == null || columnPrefab == null || lastSpawnedColumn == null) return;

        if (lastSpawnedColumn.transform.position.x < player.position.x + 15f)
        {
            SpawnNextColumn();
        }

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
        float prevY = lastSpawnedColumn.transform.position.y;

        // Giới hạn độ cao mới không được vọt quá cao so với bục trước đó
        float allowedMaxY = Mathf.Min(maxY, prevY + maxStepUp);
        float randomY = UnityEngine.Random.Range(minY, allowedMaxY);

        float heightDiff = randomY - prevY;

        // Nếu bục mới cao hơn bục cũ -> tự động nới khoảng cách ngang tối thiểu ra để đủ góc bay qua mép!
        float adjustedMinX = minDistanceX;
        if (heightDiff > 0.5f)
        {
            adjustedMinX = Mathf.Max(minDistanceX, 6.5f + heightDiff * 0.8f);
        }

        float randomDistance = UnityEngine.Random.Range(adjustedMinX, Mathf.Max(adjustedMinX + 1.5f, maxDistanceX));
        float spawnX = lastSpawnedColumn.transform.position.x + randomDistance;

        Vector3 spawnPos = new Vector3(spawnX, randomY, 0f);
        GameObject newCol = Instantiate(columnPrefab, spawnPos, Quaternion.identity);

        activeColumns.Add(newCol);
        lastSpawnedColumn = newCol;
    }
}