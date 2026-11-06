using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [Header("スポーンポイント配列")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("スポーンさせるアイテムのプレハブ")]
    [SerializeField] private GameObject[] itemPrefabs;

    void Start()
    {
        SpawnRandomItem();
    }

    private void SpawnRandomItem()
    {
        if (spawnPoints.Length == 0 || itemPrefabs.Length == 0) return;

        // ランダムにスポーン位置を選ぶ
        Transform selectedPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        // ランダムにアイテムの種類を選ぶ
        GameObject selectedItemPrefab = itemPrefabs[Random.Range(0, itemPrefabs.Length)];

        // アイテムを生成する
        Instantiate(selectedItemPrefab, selectedPoint.position, selectedPoint.rotation, selectedPoint);
    }
}
