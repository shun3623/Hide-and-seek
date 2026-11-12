using UnityEngine;

public class Key : ItemBase, IInteractable
{
    public string InteractMessage => $"[F] {ItemName}Take";

    public void Interact()
    {
        InteractKey();
    }

    public void InteractKey()
    {
        // シーン内の InventoryManager を探す
        InventoryManager inventory = FindFirstObjectByType<InventoryManager>();
        if(inventory != null)
        {
            // 自分自身の ItemBase 情報をインベントリに渡す
            bool success = inventory.AddItem(this);

            // 取得したらワールド上の鍵を消す
            if (success) gameObject.SetActive(false);
        }
    }

    public override void Use()
    {
        
    }
}
