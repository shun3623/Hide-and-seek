using UnityEngine;

public abstract class ItemBase : MonoBehaviour
{
    [Header("アイテム共通の基本情報")]
    [SerializeField] private string itemName;
    [SerializeField] private int maxSpawnCount;
    [SerializeField] private Sprite itemIcon;

    [Header("使用設定")]
    [SerializeField] private bool isUsableFromInventory = true;

    public string ItemName => itemName;
    public int MaxSpawnCount => maxSpawnCount;
    public Sprite ItemIcon => itemIcon;

    public bool IsUsableFromInventory => isUsableFromInventory;

    // アイテムごとの効果
    public virtual void Use() { }
}
