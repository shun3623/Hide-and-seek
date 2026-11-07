using UnityEngine;

public abstract class ItemBase : MonoBehaviour
{
    [Header("アイテム共通の基本情報")]
    [SerializeField] private string itemName;
    [SerializeField] private int maxSpawnCount;
    [SerializeField] private Sprite itemIcon;

    public string ItemName => itemName;
    public int MaxSpawnCount => maxSpawnCount;
    public Sprite ItemIcon => itemIcon;

    // アイテムごとの効果
    public abstract void Use();
}
