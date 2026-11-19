using UnityEngine;

public class Closet : MonoBehaviour, IInteractable
{
    [SerializeField] Animator animator = default;
    [SerializeField] AudioSource audioSource;
    [SerializeField] private AudioClip ClosetSE;
    [SerializeField] private float ClosetSoundRange = 3f;
    public bool isOpen = default;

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
        audioSource.PlayOneShot(ClosetSE);
        SoundManager.EmitSound(transform.position, ClosetSoundRange);
    }

    public void Close()
    {
        isOpen = false;
        animator.Play("ClosetClose");
        audioSource.PlayOneShot(ClosetSE);
        SoundManager.EmitSound(transform.position, ClosetSoundRange);
    }
}
