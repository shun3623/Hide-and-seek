using UnityEngine;

public class Door : DoorBase
{
    [SerializeField] Animator animator = default;
    [SerializeField] private Collider doorCollider;

    // インターフェースで決めたプロパティを実装
    // 閉まっていたら「開ける」、開いていたら「閉める」を切り替える
    public override string InteractMessage => isOpen ? "閉じる(F)" : "開く(F)";

    public override void Interact()
    {
        if (!isOpen)
            Open();
        else
            Close();
    }

    public override void Open()
    {
        if (isOpen) return;
        isOpen = true;
        animator.Play("Open");

        PlayOpenSoundAndNotify();
    }

    public void Close()
    {
        if (!isOpen) return;
        isOpen = false;
        animator.Play("Close");

        PlayCloseSoundAndNotify();
    }

    private void OnTriggerEnter(Collider other)
    {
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
            Open();
        }
    }
}
