using UnityEngine;

public class LockedDoor : DoorBase
{
    [Header("Settings")]
    [SerializeField] private string NeedKeyName;
    [SerializeField]Animator animator = default;

    public override string InteractMessage
    {
        get
        {
            if (isOpen) return "";

            // インベントリを探して鍵を持っているか確認
            InventoryManager inventory = FindFirstObjectByType<InventoryManager>();
            if (inventory != null && inventory.HasItem(NeedKeyName))
                return $"[F] 開く (鍵消費)";
            else
                return $"鍵がかかっている(要: {NeedKeyName})";
        }
    }

    public override void Interact()
    {
        if (isOpen) return;

        // シーン内のインベントリマネージャーを探す
        InventoryManager inventory = FindFirstObjectByType<InventoryManager>();
        if(inventory != null)
        {
            // インベントリ内にこのドアに必要な鍵が入っているか確認
            if (inventory.HasItem(NeedKeyName))
            {
                inventory.ConsumeItem(NeedKeyName);
                Open();
            }
        }
    }

    public override void Open()
    {
        isOpen = true;
        animator.Play("Open");
        PlayOpenSoundAndNotify();
    }
}
