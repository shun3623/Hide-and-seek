using UnityEngine;
using UnityEngine.UI;

public class GameOverManager : MonoBehaviour
{
    [Header("QÆ")]
    [SerializeField] private Button ReTitleButton;
    [SerializeField] private Button RetryButton;
    [SerializeField] private string titleSceneName;
    [SerializeField] private string gameSceneName;

    [Header("ƒtƒF[ƒhİ’è")]
    [SerializeField] private Color fadeColor = Color.black;
    [SerializeField] private float fadeDuration = 2.0f;

    private bool isTransitioning = false;  // ˜A‘Å–h~

    void Start()
    {
        // ƒJ[ƒ\ƒ‹‚Ì‰Â‹‰»
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (ReTitleButton != null)
            ReTitleButton.onClick.AddListener(ReturnTitle);

        if (RetryButton != null)
            RetryButton.onClick.AddListener(RetryGame);
    }

    private void OnDestroy()
    {
        // d•¡EQÆc‚è–h~
        if (ReTitleButton != null)
            ReTitleButton.onClick.RemoveListener(ReturnTitle);

        if (RetryButton != null)
            RetryButton.onClick.RemoveListener(RetryGame);
    }

    private void ReturnTitle()
    {
        if (isTransitioning) return;     // Šù‚É‘@ˆÛ’†‚È‚ç’e‚­
        isTransitioning = true;          // “ñdˆ—‚ğ–h~

        if (GameManager.Instance != null)
            GameManager.Instance.ResetGameState();

        string targetScene = string.IsNullOrEmpty(titleSceneName) ? "TitleScene" : titleSceneName;

        if (SceneFader.Instance != null)
            SceneFader.Instance.FadeToScene(targetScene, fadeColor, fadeDuration);
    }

    private void RetryGame()
    {
        if (isTransitioning) return;     // Šù‚É‘@ˆÛ’†‚È‚ç’e‚­
        isTransitioning = true;          // “ñdˆ—‚ğ–h~

        if (GameManager.Instance != null)
            GameManager.Instance.ResetGameState();

        string targetScene = string.IsNullOrEmpty(gameSceneName) ? "GameScene" : gameSceneName;

        if (SceneFader.Instance != null)
            SceneFader.Instance.FadeToScene(targetScene, fadeColor, fadeDuration);
    }
}
