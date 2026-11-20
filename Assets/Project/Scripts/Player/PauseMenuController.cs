using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenuController : MonoBehaviour
{
    [Header("UI切り替え参照")]
    [SerializeField] private GameObject HUD;
    [SerializeField] private GameObject itemMenuCanvas;

    [Header("参照")]
    [SerializeField] private CameraController CameraCtr;
    [SerializeField] private TextMeshProUGUI currentMoneyText;
    [SerializeField] private Button returnTitleButton;

    [Header("タイトル遷移設定")]
    [SerializeField] private string titleSceneName = "TitleScene";
    [SerializeField] private Color fadeColor = Color.black;
    [SerializeField] private float fadeDuration = 1.0f;

    private bool isOpen = false;
    private bool isTransitioning = false;

    private void Start()
    {
        if (itemMenuCanvas != null)
            itemMenuCanvas.SetActive(false);

        if (returnTitleButton != null)
            returnTitleButton.onClick.AddListener(ReturnTitle);
    }

    private void OnDestroy()
    {
        if (returnTitleButton != null)
            returnTitleButton.onClick.RemoveListener(ReturnTitle);

        if (Time.timeScale == 0)
            Time.timeScale = 1f;
    }
    public void OnPause(InputValue value)
    {
        if (isTransitioning) return;

        // キーが押された瞬間のみ実行
        if(value.isPressed)
        {
            if (isOpen)
                CloseMenu();
            else
                OpenMenu();
        }
    }

    private void OpenMenu()
    {
        isOpen = true;
        itemMenuCanvas.SetActive(true);

        // プレイ中のUIを一括非表示
        if (HUD != null) HUD.SetActive(false);

        UpdateMoneyText();

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // カメラ視点操作ロック
        CameraCtr.enabled = false;
    }

    private void CloseMenu()
    {
        isOpen = false;
        itemMenuCanvas.SetActive(false);

        // プレイ中のUIを一括再表示
        if (HUD != null) HUD.SetActive(true);

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        CameraCtr.enabled = true;
    }

    private void UpdateMoneyText()
    {
        if (currentMoneyText == null) return;

        if (GameManager.Instance != null)
            currentMoneyText.text = $"現在の回収金額:{GameManager.Instance.CurrentMoney:N0}円";
        else
            currentMoneyText.text = "現在の回収金額:0円";
    }

    private void ReturnTitle()
    {
        if (isTransitioning) return;
        isTransitioning = true;

        Time.timeScale = 1f;

        if (GameManager.Instance != null)
            GameManager.Instance.ResetGameState();

        string targetScene = string.IsNullOrEmpty(titleSceneName) ? "TitleScene" : titleSceneName;

        if (SceneFader.Instance != null)
            SceneFader.Instance.FadeToScene(targetScene, fadeColor, fadeDuration);
    }
}
