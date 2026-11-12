using UnityEngine;

public class LockedDoor : MonoBehaviour, IInteractable, IDoor
{
    [Header("Settings")]
    [SerializeField] private string NeedKeyName;
    [SerializeField]Animator animator = default;

    public bool isOpen = default;

    public string InteractMessage
    {
        get
        {
            if (isOpen) return "";

            // インベントリを探して鍵を持っているか確認
            InventoryManager inventory = FindFirstObjectByType<InventoryManager>();
            if (inventory != null && inventory.HasItem(NeedKeyName))
                return $"[F] Open (need Key)";
            else
                return $"LokedDoor(need to Key)";
        }
    }

    public bool IsOpen => isOpen;

    public void Interact()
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
        else
        {

        }
    }

    public void Open()
    {
        isOpen = true;
        animator.Play("Open");
    }
}
