using UnityEngine;

public class CabinetDrawer : MonoBehaviour, IInteractable
{
    [SerializeField] Animator animator = default;
    [SerializeField] AudioSource audioSource;
    [SerializeField] private AudioClip CabinetDrawerSE;
    [SerializeField] private float CDSoundRange = 3f;
    public bool isOpen = default;

    void Start()
    {
        
    }

    public string InteractMessage => isOpen ? "•Â‚¶‚é(F)" : "ŠJ‚­(F)";

    public void Interact()
    {
        InteractCabinetDrawer();
        audioSource.PlayOneShot(CabinetDrawerSE);
        SoundManager.EmitSound(transform.position, CDSoundRange);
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
