using UnityEngine;
using System.Collections.Generic;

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

        // スポーンポイントのリストをコピー
        List<Transform> availablePoints = new List<Transform>(spawnPoints);

        // 登録されているすべてのアイテムプレハブをループして処理
        foreach(GameObject prefab in itemPrefabs)
        {
            // プレハブから ItemBase コンポーネントを取り出す
            ItemBase itemBase = prefab.GetComponent<ItemBase>();
            if (itemBase == null) continue;

            // ItamBase で設定されている最大スポーン数を取得
            int countToSpawn = itemBase.MaxSpawnCount;

            // 指定された個数分だけ生成
            for(int i = 0; i < countToSpawn; i++)
            {
                if (availablePoints.Count == 0) break;

                // ランダムにポイントを1つ選んでリストから削除
                int randomIndex = Random.Range(0, availablePoints.Count);
                Transform selectedPoint = availablePoints[randomIndex];
                availablePoints.RemoveAt(randomIndex);

                // アイテムを生成する
                Instantiate(prefab, selectedPoint.position, selectedPoint.rotation, selectedPoint);
            }
        }
    }
}
