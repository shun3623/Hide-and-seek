using UnityEngine;

public class Closet : MonoBehaviour, IInteractable
{
    [SerializeField] Animator animator = default;
    public bool isOpen = default;

    void Start()
    {
        
    }

    public string InteractMessage => isOpen ? "•Â‚¶‚é(F)" : "ŠJ‚­(F)";
    public void Interact()
    {
        InteractCloset();
    }

    public void InteractCloset()
    {
        if (!isOpen)
            Open();
        else
            Close();
    }

    public void Open()
    {
        isOpen = true;
        animator.Play("ClosetOpen");
    }

    public void Close()
    {
        isOpen = false;
        animator.Play("ClosetClose");
    }
}
