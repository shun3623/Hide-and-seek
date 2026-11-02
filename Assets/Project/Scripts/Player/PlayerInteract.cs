using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    [Header("RaycastSetting")]
    [SerializeField] private float interactRange = 3f;
    [SerializeField] private Transform cameraTransform;

    [Header("UISetting")]
    [SerializeField] private TextMeshProUGUI interactText;

    // 今見ているインタラクト対象を保持しておく変数
    private IInteractable currentInteractable;

    void Update()
    {
        // 毎フレームリセット
        currentInteractable = null;
        interactText.text = "";

        // 毎フレームレイを飛ばして、インタラクト可能なものを見ているかチェック
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0));
        if(Physics.Raycast(ray, out RaycastHit hit, interactRange, ~0, QueryTriggerInteraction.Ignore))
        {
            // 自分自身やプレイヤーのコライダーは無視する
            if (hit.collider.gameObject == gameObject) return;

            // 共通の親クラス「IInteractable」がついているかチェックする
            IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();
            if(interactable != null)
            {
                currentInteractable = interactable;

                // 各オブジェクトから文字を見らって表示
                interactText.text = interactable.InteractMessage;
            }
        }

        if(currentInteractable != null && Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            currentInteractable.Interact();
        }
    }

    // InputSystemの「Input」アクション(Fキー)が押されたら実行
    //void OnInteract(InputValue value)
    //{
    //    // 何かを見ている状態なら、そのInteractを実行する
    //    if(currentInteractable != null)
    //    {
    //        currentInteractable.Interact();
    //    }
    //}
}
