using UnityEngine;

public class CabinetDoor : MonoBehaviour, IInteractable
{
    [SerializeField] Animator animator = default;
    [SerializeField] AudioSource audioSource;
    [SerializeField] private AudioClip CabinetOpen;
    [SerializeField] private AudioClip CabinetClose;
    [SerializeField] private float CabinetSoundRange = 3f;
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
        audioSource.PlayOneShot(CabinetOpen);
        SoundManager.EmitSound(transform.position, CabinetSoundRange);
    }

    public void Close()
    {
        isOpen = false;
        animator.Play("CabinetDoorClose");
        audioSource.PlayOneShot(CabinetClose);
        SoundManager.EmitSound(transform.position, CabinetSoundRange);
    }

}
