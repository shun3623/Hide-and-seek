using UnityEngine;

public class Door : MonoBehaviour, IInteractable, IDoor
{
    [SerializeField] Animator animator = default;
    public bool isOpen = default;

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
        isOpen = true;
        animator.Play("Open");
    }

    public void Close()
    {
        isOpen = false;
        animator.Play("Close");
    }
}
