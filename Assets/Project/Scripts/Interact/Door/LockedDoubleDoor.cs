using System.Collections;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class LockedDoubleDoor : MonoBehaviour, IInteractable, IDoor
{
    [Header("ドアのパーツ")]
    [SerializeField] private Transform leftDoor;
    [SerializeField] private Transform rightDoor;
    [SerializeField] private string NeedKeyName;

    [Header("開閉設定")]
    [SerializeField] private float openAngle = 125f;       // 開く角度
    [SerializeField] private float duration = 1f;           // 開閉にかかる時間

    private bool isOpen = false;
    private bool isAnimating = false;

    // 閉まっているときの初期角度を保存
    private Quaternion leftClosedRot;
    private Quaternion rightClosedRot;

    void Start()
    {
        if (leftDoor != null) leftClosedRot = leftDoor.localRotation;
        if (rightDoor != null) rightClosedRot = rightDoor.localRotation;
    }

    public string InteractMessage
    {
        get
        {
            if (isOpen) return "";

            // インベントリを探して鍵を持っているか確認
            InventoryManager inventory = FindFirstObjectByType<InventoryManager>();
            if (inventory != null && inventory.HasItem(NeedKeyName))
                return $"[F] 開く ({NeedKeyName}消費)";
            else
                return $"鍵がかかっている(要: {NeedKeyName})";

        }
    }

    public bool IsOpen => isOpen;

    public void Interact()
    {
        if (isAnimating) return;

        // シーン内のインベントリマネジャーを探す
        InventoryManager inventory = FindFirstObjectByType<InventoryManager>();
        if(inventory != null)
        {
            // インベントリ内にこのドアに必要な鍵が入っているか確認
            if(inventory.HasItem(NeedKeyName))
            {
                inventory.ConsumeItem(NeedKeyName);
                StartCoroutine(ToggleDoor());
            }
        }

    }

    public void Open()
    {
        if (!isOpen && !isAnimating) StartCoroutine(ToggleDoor());
    }

    private IEnumerator ToggleDoor()
    {
        isAnimating = true;
        isOpen = !isOpen;

        // 開いたときの目標角度
        Quaternion leftTargetRot = isOpen ? leftClosedRot * Quaternion.Euler(0, openAngle, 0) : leftClosedRot;
        Quaternion rightTargetRot = isOpen ? rightClosedRot * Quaternion.Euler(0, -openAngle, 0) : rightClosedRot;

        Quaternion leftStartRot = leftDoor.localRotation;
        Quaternion rightStartRot = rightDoor.localRotation;

        float time = 0;
        while(time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            // 滑らかに回転させる
            if (leftDoor != null) leftDoor.localRotation = Quaternion.Slerp(leftStartRot, leftTargetRot, t);
            if (rightDoor != null) rightDoor.localRotation = Quaternion.Slerp(rightStartRot, rightTargetRot, t);

            yield return null;
        }

        // 目標角度に合わせる
        if (leftDoor != null) leftDoor.localRotation = leftTargetRot;
        if (rightDoor != null) rightDoor.localRotation = rightTargetRot;

        isAnimating = false;
    }
}
