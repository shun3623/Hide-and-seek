using UnityEngine;
using UnityEngine.AI;

public abstract class DoorBase : MonoBehaviour, IInteractable, IDoor
{
    [Header("ã§í SEê›íË")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip doorOpenClip;
    [SerializeField] private AudioClip doorCloseClip;
    [SerializeField] private float doorSoundRange = 5f;

    protected bool isOpen = false;
    protected NavMeshObstacle navMeshObstacle;

    public bool IsOpen => isOpen;
    public abstract string InteractMessage { get; }

    protected virtual void Start()
    {
        navMeshObstacle = GetComponentInParent<NavMeshObstacle>();
    }

    public abstract void Interact();
    public abstract void Open();

    // ã§í èàóù : âπÇ∆ìGÇ÷ÇÃí ímÅANavMeshêÿÇËë÷Ç¶
    protected void PlayOpenSoundAndNotify()
    {
        if (audioSource != null && doorOpenClip != null)
            audioSource.PlayOneShot(doorOpenClip);

        SoundManager.EmitSound(transform.position, doorSoundRange);

        if (navMeshObstacle != null) navMeshObstacle.carving = false;
    }

    protected void PlayCloseSoundAndNotify()
    {
        if (audioSource != null && doorCloseClip != null)
            audioSource.PlayOneShot(doorCloseClip);

        SoundManager.EmitSound(transform.position, doorSoundRange);

        if (navMeshObstacle != null) navMeshObstacle.carving = true;
    }
}
