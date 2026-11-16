using UnityEngine;

public class Battery : ItemBase, IInteractable
{
    [SerializeField] private int healBattery = 30;

    public string InteractMessage => $"[F] アイテム:{ItemName} 拾う";

    public void Interact()
    {
        InteractBattery();
    }

    public void InteractBattery()
    {
        // シーン内の InventoryManager を探す
        InventoryManager inventory = FindFirstObjectByType<InventoryManager>();
        if(inventory != null)
        {
            Debug.Log("AddItem呼び出し");
            // 自分自身の ItemBase 情報をインベントリに渡す
            bool success = inventory.AddItem(this);
            if(success)
            {
                Debug.Log("インベントリに追加。オブジェクト削除");
                // 成功したらワールド上の電池を消す
                gameObject.SetActive(false);
            }
            else
            {
                Debug.Log("インベントリの追加に失敗");
            }
        }
        else
        {
            Debug.LogError("シーン内にInvenntoryManagerがない");
        }
        
    }

    public override void Use()
    {
        // シーン内からプレイヤーの懐中電灯コントローラーを取得して回復
        FlashlightController flashlight = FindFirstObjectByType<FlashlightController>();
        if(flashlight != null)
        {
            flashlight.AddBattery(healBattery);
            Debug.Log($"{ItemName}を使用。懐中電灯のバッテリーを{healBattery}回復");
        }
    }
}
