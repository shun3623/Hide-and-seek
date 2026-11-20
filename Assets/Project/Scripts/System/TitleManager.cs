using UnityEngine;
using UnityEngine.UI;

public class TitleManager : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] private Button StartButton;
    [SerializeField] private Button QuitButton;
    [SerializeField] private string gameSceneName;

    [Header("フェード設定")]
    [SerializeField] private Color fadeColor = Color.black;
    [SerializeField] private float fadeDuration = 2.0f;

    private bool isTransitioning = false;    // 連打防止フラグ

    void Start()
    {
        // タイトル画面ではカーソルを使える状態にする
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (StartButton != null)
            StartButton.onClick.AddListener(StartGame);

        if (QuitButton != null)
            QuitButton.onClick.AddListener(QuitGame);
    }

    private void OnDestroy()
    {
        // オブジェクト破棄時にリスナーを解除して重複・参照残りを防ぐ
        if (StartButton != null)
            StartButton.onClick.RemoveListener(StartGame);

        if (QuitButton != null)
            QuitButton.onClick.RemoveListener(QuitGame);
    }

    private void StartGame()
    {
        isTransitioning = true;  // 二重処理を防止

        string targetScene = string.IsNullOrEmpty(gameSceneName) ? "GameScene" : gameSceneName;

        if (SceneFader.Instance != null)
            SceneFader.Instance.FadeToScene(targetScene, fadeColor, fadeDuration);
    }

    private void QuitGame()
    {
        if (isTransitioning) return;
        isTransitioning = true;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
