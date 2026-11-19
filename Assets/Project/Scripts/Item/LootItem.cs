using UnityEngine;

public class LootItem : MonoBehaviour, IInteractable
{
    [Header("ValueSettings")]
    [SerializeField] private string lootName;
    [SerializeField] private int ItemValue;

    [Header("SpawnSettings")]
    [SerializeField] private int maxSpawnCount;
    public int MaxSpawnCount => maxSpawnCount;

    [Header("SoundSettings")]
    [SerializeField] private AudioClip CollectSE;
    [SerializeField] private float SoundRange;
    [SerializeField][Range(0f, 1f)] private float volume = 1f;

    public string InteractMessage => $"[F] {lootName} ÇìêÇﬁ (+{ItemValue}â~)";

    public void Interact()
    {
        GameManager gameManager = FindFirstObjectByType<GameManager>();
        if (gameManager != null) gameManager.AddMoney(ItemValue);

        SoundManager.EmitSound(transform.position, SoundRange);

        if (CollectSE != null) AudioSource.PlayClipAtPoint(CollectSE, transform.position, volume);

        gameObject.SetActive(false);
    }
}
