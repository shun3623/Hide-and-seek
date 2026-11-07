using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI countText;

    // スロットにアイテムのアイコンと数をセットする
    public void SetItem(Sprite icon, int count)
    {
        iconImage.gameObject.SetActive(true);
        iconImage.sprite = icon;
        countText.text = count > 1 ? "× " + count : "";     // 2個以上なら数を表示
    }

    // スロットを空にする
    public void ClearSlot()
    {
        iconImage.sprite = null;
        iconImage.gameObject.SetActive(false);
        countText.text = "";
    }
}
