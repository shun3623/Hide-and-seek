using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.InputSystem;

[System.Serializable]
public class InventoryItemData
{
    public ItemBase itemPrefabRaf;      // アイテムの参照
    public Sprite icon;                 // アイコン
    public int count;                   // 所持数
}

public class InventoryManager : MonoBehaviour
{
    [Header("スロットのリスト")]
    [SerializeField] private List<InventorySlot> slots = new List<InventorySlot>();

    [Header("選択中の枠の見た目設定")]
    [SerializeField] private Color normalColor;        // 通常時の枠の色
    [SerializeField] private Color selectColor;      // 選択時の枠の色

    // 現在インベントリに入っているアイテムデータのリスト
    private List<InventoryItemData> heldItems = new List<InventoryItemData>();
    private int selectedSlotIndex = 0;      // 現在選択しているスロットの番号

    void Start()
    {
        UpdateHighlight();  // ゲーム開始時に選択枠の見た目を初期化
    }

    void Update()
    {
        if(Mouse.current != null)
        {
            // マウスホイールで選択スロットを切り替える
            float scrollY = Mouse.current.scroll.ReadValue().y;
            if (scrollY != 0f)
            {
                Debug.Log($"ホイール検知 値 : {scrollY}");
                if (scrollY > 0f)
                {
                    selectedSlotIndex--;    // 上に回すと左へ
                }
                else
                {
                    selectedSlotIndex++;    // 下に回すと右へ
                }

                // スロットの個数分でループさせる
                if (selectedSlotIndex < 0) selectedSlotIndex = slots.Count - 1;
                if (selectedSlotIndex >= slots.Count) selectedSlotIndex = 0;

                Debug.Log($"[選択変更] 現在の選択スロット番号:{ selectedSlotIndex}");
                // 選択が変わったら枠の見た目を更新
                UpdateHighlight();
            }
        }

        // Eキーが押されたら、現在選択しているスロットのアイテムを使う
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            UseSelectedItem();
        }
    }

    // アイテムを追加する関数
    public bool AddItem(ItemBase item)
    {
        // 既に同じ種類のアイテムを持っているか探す
        InventoryItemData existingItem = heldItems.Find(x => x.itemPrefabRaf.ItemName == item.ItemName);

        if(existingItem != null)
        {
            // 既に持っていれば個数を増やす
            existingItem.count++;
        }
        else
        {
            // 新規の場合、空いているスロットがあるか確認
            if(heldItems.Count >= slots.Count)
            {
                Debug.Log("インベントリ空き無し");
                return false;
            }

            // 新しいデータとしてリストに追加
            InventoryItemData newItem = new InventoryItemData
            {
                itemPrefabRaf = item,
                icon = item.ItemIcon,
                count = 1
            };
            heldItems.Add(newItem);
        }

        // UIの表示を更新する
        RefreshUI();
        return true;
    }

    // 選択中のアイテムを使用する処理
    private void UseSelectedItem()
    {
        // 選択しているインデックスにアイテムが存在するか確認
        if(selectedSlotIndex < heldItems.Count)
        {
            InventoryItemData targetData = heldItems[selectedSlotIndex];

            // アイテムの Use() を実行
            if(targetData != null && targetData.itemPrefabRaf != null)
            {
                // インベントリから手動使用できないアイテムを弾く
                if (!targetData.itemPrefabRaf.IsUsableFromInventory) return;

                Debug.Log($"{targetData.itemPrefabRaf.ItemName} を使用");

                // アイテムの Use() を実行
                targetData.itemPrefabRaf.Use();

                // 個数を減らす
                targetData.count--;

                // 個数が0になったらインベントリから削除
                if(targetData.count <= 0)
                {
                    heldItems.RemoveAt(selectedSlotIndex);

                    // 削除したあと、選択インデックスがはみ出さないように調整
                    if(selectedSlotIndex >= heldItems.Count && heldItems.Count > 0)
                    {
                        selectedSlotIndex = heldItems.Count - 1;
                    }
                }

                // UIを再描画
                RefreshUI();
                UpdateHighlight();
            }
            else
            {
                Debug.Log("選択したスロットにアイテムなし");
            }
        }
    }

    // UIの見た目を現在の所持データに合わせて一括更新する関数
    public void RefreshUI()
    {
        for(int i = 0; i < slots.Count; i++)
        {
            if(i < heldItems.Count)
            {
                // データがあるスロットにはアイコンと個数を反映
                slots[i].SetItem(heldItems[i].icon, heldItems[i].count);
            }
            else
            {
                // データがないスロットは空にする
                slots[i].ClearSlot();
            }
        }
    }

    // どのスロットが選択されているか可視化のため枠の色を変える
    private void UpdateHighlight()
    {
        for(int i = 0; i < slots.Count; i++)
        {
            // 各スロットのImageを取得して色を変更する
            Image slotImage = slots[i].GetComponent<Image>();
            if(slotImage != null)
            {
                if(i == selectedSlotIndex)
                {
                    slotImage.color = selectColor;
                }
                else
                {
                    slotImage.color = normalColor;
                }
            }
        }
    }

    // 指定した名前のアイテムを持っているかチェックする関数
    public bool HasItem(string itemName)
    {
        return heldItems.Exists(x => x.itemPrefabRaf != null && x.itemPrefabRaf.ItemName == itemName);
    }

    // 指定したアイテムを消費する関数
    public bool ConsumeItem(string itemName)
    {
        InventoryItemData targetData = heldItems.Find(x => x.itemPrefabRaf != null && x.itemPrefabRaf.ItemName == itemName);

        if(targetData != null)
        {
            targetData.count--;

            // 個数が0になったらインベントリから削除
            if(targetData.count <= 0)
            {
                heldItems.Remove(targetData);

                // 選択インデックスが範囲外にならないように調整
                if (selectedSlotIndex >= heldItems.Count && heldItems.Count > 0)
                    selectedSlotIndex = heldItems.Count - 1;
            }

            RefreshUI();
            UpdateHighlight();
            return true;
        }

        // 持っていなかった場合
        return false;
    }
}
