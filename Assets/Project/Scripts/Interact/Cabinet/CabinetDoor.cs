using UnityEngine;

public class CabinetDoor : MonoBehaviour, IInteractable
{
    [SerializeField] Animator animator = default;

    public bool isOpen = default;


    void Start()
    {
        
    }

    public string InteractMessage => isOpen ? "•Â‚¶‚é(F)" : "ŠJ‚­(F)";

    public void Interact()
    {
        InteractCabinetDoor();
    }

    public void InteractCabinetDoor()
    {
        if (!isOpen)
            Open();
        else
            Close();
    }

    public void Open()
    {
        isOpen = true;
        animator.Play("CabinetDoorOpen");
    }

    public void Close()
    {
        isOpen = false;
        animator.Play("CabinetDoorClose");
    }

}
