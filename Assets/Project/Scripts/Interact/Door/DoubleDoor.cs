using UnityEngine;
using System.Collections;

public class DoubleDoor : DoorBase
{
    [Header("ドアのパーツ")]
    [SerializeField] private Transform leftDoor;
    [SerializeField] private Transform rightDoor;

    [Header("開閉設定")]
    [SerializeField] private float openAngle = 125f;       // 開く角度
    [SerializeField] private float duration = 1f;           // 開閉にかかる時間

    [Header("参照設定")]
    [SerializeField] private Collider leftDoorCollider;
    [SerializeField] private Collider rightDoorCollider;

    private bool isAnimating = false;

    // 閉まっているときの初期角度を保存
    private Quaternion leftClosedRot;
    private Quaternion rightClosedRot;

    protected override void Start()
    {
        base.Start();

        if (leftDoor != null) leftClosedRot = leftDoor.localRotation;
        if (rightDoor != null) rightClosedRot = rightDoor.localRotation;
    }

    // インターフェースの文字表示
    public override string InteractMessage => isOpen ? "閉じる(F)" : "開く(F)";
    // Fキーで呼ばれる処理
    public override void Interact()
    {
        if (isAnimating) return;
        StartCoroutine(ToggleDoor());
    }

    public override void Open()
    {
        if (!isOpen && !isAnimating) StartCoroutine(ToggleDoor());
    }

    private IEnumerator ToggleDoor()
    {
        isAnimating = true;
        isOpen = !isOpen;

        if(isOpen)
        {
            PlayOpenSoundAndNotify();
        }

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

        if(!isOpen)
        {
            PlayCloseSoundAndNotify();
        }

        isAnimating = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            // Enemyとドアの物理衝突判定を無効化する
            if (leftDoorCollider != null && rightDoorCollider != null)
            {
                Collider enemyCollider = other.GetComponent<Collider>();
                if (enemyCollider != null)
                {
                    Physics.IgnoreCollision(leftDoorCollider, enemyCollider, true);
                    Physics.IgnoreCollision(rightDoorCollider, enemyCollider, true);
                }
            }

            Open();
        }
    }
}
