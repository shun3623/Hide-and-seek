using System.Collections;
using UnityEngine;

public class BaseDrawer : MonoBehaviour, IInteractable
{
    [Header("引き出す方躯と距離")]
    [SerializeField] private Vector3 openOffset = new Vector3(0, 0, 0.4f);  // 開くときに動く量
    [SerializeField] private float duration = 0.6f;                         // 開閉にかかる時間

    private bool isOpen = false;
    private bool isAnimating = false;

    private Vector3 closedPosition;
    private Vector3 openPosition;

    void Start()
    {
        // 最初の位置を「閉まった位置」とする
        closedPosition = transform.localPosition;
        // 開いたときの位置を計算する
        openPosition = closedPosition + openOffset;
    }

    public string InteractMessage => isOpen ? "Close(F)" : "Open(F)";

    public void Interact()
    {
        if (isAnimating) return;
        StartCoroutine(ToggleDrawer());
    }
    
    private IEnumerator ToggleDrawer()
    {
        isAnimating = true;
        isOpen = !isOpen;

        Vector3 startPos = transform.localPosition;
        Vector3 targetPos = isOpen ? openPosition : closedPosition;

        float time = 0;
        while(time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            // 滑らかに位置を動かす
            transform.localPosition = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }

        transform.localPosition = targetPos;
        isAnimating = false;
    }
}
