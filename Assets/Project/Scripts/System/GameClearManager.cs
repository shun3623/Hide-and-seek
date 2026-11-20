using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameClearManager : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] private Button ReTitleButton;
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private string titleSceneName;

    [Header("フェード設定")]
    [SerializeField] private Color fadeColor = Color.white;
    [SerializeField] private float fadeDuration = 2.0f;

    private bool isTransitioning = false;

    void Start()
    {
        // カーソルの可視化
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (ReTitleButton != null)
            ReTitleButton.onClick.AddListener(ReturnTitle);

        // リザルトの回収金額を表示
        if(resultText != null)
        {
            if(GameManager.Instance != null)
            {
                resultText.text = $"回収金額 : {GameManager.Instance.CurrentMoney:N0}円";
            }
            else
            {
                resultText.text = "回収金額 : ---円";
            }
        }
    }

    private void OnDestroy()
    {
        if (ReTitleButton != null)
            ReTitleButton.onClick.RemoveListener(ReturnTitle);
    }

    private void ReturnTitle()
    {
        if (isTransitioning) return;
        isTransitioning = true;

        if (GameManager.Instance != null)
            GameManager.Instance.ResetGameState();

        string targetScene = string.IsNullOrEmpty(titleSceneName) ? "TitleScene" : titleSceneName;

        if (SceneFader.Instance != null)
            SceneFader.Instance.FadeToScene(targetScene, fadeColor, fadeDuration);
    }
}
