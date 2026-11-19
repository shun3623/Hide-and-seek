using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneFader : MonoBehaviour
{
    // シングルトン
    public static SceneFader Instance { get; private set; }

    [Header("UI参照")]
    [SerializeField] private CanvasGroup fadeCanvasGroup;
    [SerializeField] private Image fadeImage;

    [Header("デフォルト設定")]
    [SerializeField] private float defaultFadeInDuration = 0.5f;
    
    
    private Coroutine currentFadeCoroutine; // 二重再生を防ぐために実行中のコルーチンを保持

    private void Awake()
    {
        // 既に別の SceneFader が存在していれば、重複を防ぐため破棄する
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        // シーンの読込みが完了したときに OnSceneLoded を呼ぶ
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        // オブジェクト無効化・破棄時にイベント登録を解除
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // シーンが切り替わった直後に自動で呼ばれる
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // シーン遷移後にフェードインして画面を見える状態に戻る
        if (fadeCanvasGroup != null)
            StartFadeCoroutine(FadeInRoutine(defaultFadeInDuration));
    }

    // 呼び出し側(タイトル・ゲームオーバー・クリア)からはこの関数のみ呼ぶ
    public void FadeToScene(string sceneName, Color fadeColor, float duration)
    {
        if (string.IsNullOrEmpty(sceneName)) return;

        // フェード用UIがみっせていの場合にフェード無しで即座にシーン遷移
        if(fadeImage == null || fadeCanvasGroup == null)
        {
            SceneManager.LoadScene(sceneName);
            return;
        }

        // フェードアウトコルーチンを開始
        StartFadeCoroutine(FadeOutAndLoadRoutine(sceneName, fadeColor, duration));
    }

    // すでに動いているフェードがあれば止めて、新しいフェードを始める共通処理
    private void StartFadeCoroutine(IEnumerator routine)
    {
        if (currentFadeCoroutine != null) StopCoroutine(currentFadeCoroutine);

        currentFadeCoroutine = StartCoroutine(routine);
    }

    // 画面をフェードアウトしてから指定シーンを読み込む処理
    private IEnumerator FadeOutAndLoadRoutine(string sceneName, Color fadeColor, float duration)
    {
        fadeImage.color = fadeColor;
        fadeCanvasGroup.blocksRaycasts = true;

        float timer = 0f;
        while(timer < duration)
        {
            if(fadeImage == null || fadeCanvasGroup == null)
            {
                SceneManager.LoadScene(sceneName);
                yield break;
            }

            // Time.timeScale が 0 やスローになっていても確実に進むように unscaledDeltaTime を使用
            timer += Time.unscaledDeltaTime;
            fadeCanvasGroup.alpha = Mathf.Clamp01(timer / duration);
            yield return null;
        }

        // 完全に画面を覆いきってシーン切り替え
        fadeCanvasGroup.alpha = 1f;
        SceneManager.LoadScene(sceneName);
    }

    // 遷移後のシーンで画面をフェードインして見えるようにする処理
    private IEnumerator FadeInRoutine(float duration)
    {
        float startAlpha = fadeCanvasGroup.alpha;
        float timer = 0f;

        while(timer < duration)
        {
            if (fadeCanvasGroup == null) yield break;

            timer += Time.unscaledDeltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, timer / duration);
            yield return null;
        }

        // 完全に透明にし、操作ブロックも解除
        fadeCanvasGroup.alpha = 0f;
        fadeCanvasGroup.blocksRaycasts = false;
    }
}
