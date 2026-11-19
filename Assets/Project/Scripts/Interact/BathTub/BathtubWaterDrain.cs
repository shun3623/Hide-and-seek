using System.Collections;
using UnityEngine;

public class BathtubWaterDrain : MonoBehaviour, IInteractable
{
    [Header("水面オブジェクト")]
    [SerializeField] private GameObject waterPlane;
    [SerializeField] private float drainDuration = 3.0f;
    [SerializeField] private float targetY = -0.5f;

    [Header("アイテム")]
    [SerializeField] private GameObject hiddenItem;

    [Header("音設定")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] private AudioClip BustubSE;
    [SerializeField] private float BusSoundRange = 10f;

    private bool isDrained = false;

    public string InteractMessage
    {
        get
        {
            if (isDrained) return "";
            return "[F} 浴槽の栓を抜く";
        }
    }

    public void Interact()
    {
        if (isDrained) return;
        StartCoroutine(DrainWaterRoutine());
    }
    private IEnumerator DrainWaterRoutine()
    {
        isDrained = true;
        // 水抜きSE
        audioSource.PlayOneShot(BustubSE);
        SoundManager.EmitSound(transform.position, BusSoundRange);

        Vector3 startPos = waterPlane.transform.position;
        Vector3 endPos = new Vector3(startPos.x, targetY, startPos.z);

        float elapsed = 0f;
        while(elapsed < drainDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / drainDuration;

            // 水面を下げる
            waterPlane.transform.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }

        waterPlane.transform.position = endPos;
        waterPlane.SetActive(false);

        if (hiddenItem != null) hiddenItem.SetActive(true);
    }
}
