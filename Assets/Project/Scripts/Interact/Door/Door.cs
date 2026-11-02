using UnityEngine;
using UnityEngine.AI;

public class Door : MonoBehaviour, IInteractable, IDoor
{
    [SerializeField] Animator animator = default;
    [SerializeField] private Collider doorCollider;
    public bool isOpen = default;

    private NavMeshObstacle navMeshObstacle;

    void Start()
    {
        navMeshObstacle = GetComponentInParent<NavMeshObstacle>();
        if (navMeshObstacle == null)
            navMeshObstacle = GetComponentInParent<NavMeshObstacle>();
    }

    // インターフェースで決めたプロパティを実装
    // 閉まっていたら「開ける」、開いていたら「閉める」を切り替える
    public string InteractMessage => isOpen ? "Close(F)" : "Open(F)";
    public bool IsOpen => isOpen;

    public void Interact()
    {
        InteractDoor();
    }

    public void InteractDoor()
    {
        if (!isOpen)
            Open();
        else
            Close();
    }

    public void Open()
    {
        if (isOpen) return;
        isOpen = true;
        animator.Play("Open");

        if (navMeshObstacle != null) navMeshObstacle.carving = false;

    }

    public void Close()
    {
        if (!isOpen) return;
        isOpen = false;
        animator.Play("Close");

        if (navMeshObstacle != null) navMeshObstacle.carving = true;

    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("トリガーにヒット" + other.gameObject.name + "(タグ:" + other.tag + ")");

        if(other.CompareTag("Enemy"))
        {
            // Enemyとドアの物理衝突判定を無効化する
            if(doorCollider != null)
            {
                Collider enemyCollider = other.GetComponent<Collider>();
                if(enemyCollider != null)
                {
                    Physics.IgnoreCollision(doorCollider, enemyCollider, true);
                }
            }
            Debug.Log("敵検知");
            Open();
        }
    }
}
