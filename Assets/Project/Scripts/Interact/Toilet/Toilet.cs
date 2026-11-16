using UnityEngine;

public class Toilet : MonoBehaviour, IInteractable
{
    [SerializeField] Animator animator = default;
    public bool isOpen = default;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public string InteractMessage => isOpen ? "•Â‚¶‚é(F)" : "ŠJ‚­(F)";

    public void Interact()
    {
        InteractToilet();
    }

    public void InteractToilet()
    {
        if (!isOpen)
            Open();
        else
            Close();
    }
    public void Open()
    {
        isOpen = true;
        animator.Play("ToiletCoverOpen");
    }

    public void Close()
    {
        isOpen = false;
        animator.Play("ToiletCoverClose");
    }
}
