using UnityEngine;

public class CabinetDrawer : MonoBehaviour, IInteractable
{
    [SerializeField] Animator animator = default;
    public bool isOpen = default;

    void Start()
    {
        
    }

    public string InteractMessage => isOpen ? "•Â‚¶‚é(F)" : "ŠJ‚­(F)";

    public void Interact()
    {
        InteractCabinetDrawer();
    }

    public void InteractCabinetDrawer()
    {
        if (!isOpen)
            Open();
        else
            Close();
    }

    public void Open()
    {
        isOpen = true;
        animator.Play("CabinetDrawerOpen");
    }

    public void Close()
    {
        isOpen = false;
        animator.Play("CabinetDrawerClose");
    }
}
