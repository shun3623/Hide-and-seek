using System.Collections;
using UnityEngine;

public class LockedDoubleDoor : DoorBase
{
    [Header("クリア条件")]
    [SerializeField] private bool isExitDoor = false;   // 出口のドアかどうか

    [Header("ドアのパーツ")]
    [SerializeField] private Transform leftDoor;
    [SerializeField] private Transform rightDoor;
    [SerializeField] private string NeedKeyName;

    [Header("開閉設定")]
    [SerializeField] private float openAngle = 125f;       // 開く角度
    [SerializeField] private float duration = 1f;           // 開閉にかかる時間
    private bool isAnimating = false;

    // 閉まっているときの初期角度を保存
    private Quaternion leftClosedRot;
    private Quaternion rightClosedRot;

    protected override void Start()
    {
        if (leftDoor != null) leftClosedRot = leftDoor.localRotation;
        if (rightDoor != null) rightClosedRot = rightDoor.localRotation;
    }

    public override string InteractMessage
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

    public override void Interact()
    {
        if (isAnimating || isOpen) return;

        // シーン内のインベントリマネジャーを探す
        InventoryManager inventory = FindFirstObjectByType<InventoryManager>();
        if (inventory == null || !inventory.HasItem(NeedKeyName)) return;

        // 玄関ドアなら、鍵を消費する前に GameManager に開いていいか聞く
        if(isExitDoor && GameManager.Instance != null)
        {
            if (!GameManager.Instance.CanOpenExitDoor()) return;        
        }

        inventory.ConsumeItem(NeedKeyName);
        StartCoroutine(ToggleDoor());

        if (isExitDoor && GameManager.Instance != null)
            GameManager.Instance.TryClearGame();
    }

    public override void Open()
    {
        if (!isOpen && !isAnimating) StartCoroutine(ToggleDoor());
    }

    private IEnumerator ToggleDoor()
    {
        isAnimating = true;
        isOpen = !isOpen;

        PlayOpenSoundAndNotify();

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
