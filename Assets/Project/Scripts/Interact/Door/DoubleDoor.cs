using UnityEngine;
using System.Collections;
using UnityEngine.AI;

public class DoubleDoor : MonoBehaviour, IInteractable, IDoor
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

    private bool isOpen = false;
    private bool isAnimating = false;

    // 閉まっているときの初期角度を保存
    private Quaternion leftClosedRot;
    private Quaternion rightClosedRot;

    private NavMeshObstacle navMeshObstacle;

    void Start()
    {
        navMeshObstacle = GetComponentInParent<NavMeshObstacle>();

        if (leftDoor != null) leftClosedRot = leftDoor.localRotation;
        if (rightDoor != null) rightClosedRot = rightDoor.localRotation;
    }

    // インターフェースの文字表示
    public string InteractMessage => isOpen ? "Close(F)" : "Open(F)";
    public bool IsOpen => isOpen;
    // Fキーで呼ばれる処理
    public void Interact()
    {
        if (isAnimating) return;
        StartCoroutine(ToggleDoor());
    }

    public void Open()
    {
        if (!isOpen && !isAnimating) StartCoroutine(ToggleDoor());
    }

    private IEnumerator ToggleDoor()
    {
        isAnimating = true;
        isOpen = !isOpen;

        if(isOpen)
        {
            if(navMeshObstacle != null) navMeshObstacle.carving = false;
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
            if (navMeshObstacle != null) navMeshObstacle.carving = true;
        }

        isAnimating = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("トリガーにヒット" + other.gameObject.name + "(タグ:" + other.tag + ")");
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
