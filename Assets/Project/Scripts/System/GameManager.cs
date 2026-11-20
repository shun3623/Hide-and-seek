using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int CurrentMoney { get; private set; } = 0;

    [Header("シーン遷移設定")]
    [SerializeField] private string clearSceneName;
    [SerializeField] private string failedSceneName;

    [Header("クリア条件・案内UI設定")]
    [SerializeField] private int clearMoneyThreshold;
    [SerializeField] private TextMeshProUGUI statusMessageText;
    [SerializeField] private float messageDuration = 2.5f;

    [Header("制限時間設定")]
    [SerializeField] private float TimeLimit = 180f;
    [SerializeField] private TextMeshProUGUI timerText;

    private float remainingTime;
    private bool isGameEnbled = false;      // ゲームオーバー・クリアの二重発火防止
    private Coroutine messageCoroutine;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void RegisterTimerText(TextMeshProUGUI text)
    {
        timerText = text;
        UpdateTimerUI();
    }

    public void RegisterStatusMessageText(TextMeshProUGUI text)
    {
        statusMessageText = text;
        if(statusMessageText != null)
        {
            statusMessageText.text = "";
        }
    }

    void Start()
    {
        remainingTime = TimeLimit;
        UpdateTimerUI();
    }

    void Update()
    {
        if (isGameEnbled) return;

        remainingTime -= Time.deltaTime;
        if(remainingTime <= 0f)
        {
            remainingTime = 0f;
            UpdateTimerUI();
            TriggerGameOver();
            return;
        }

        UpdateTimerUI();
    }

    private void UpdateTimerUI()
    {
        if (timerText == null) return;

        int totalSeconds = Mathf.CeilToInt(remainingTime);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        timerText.text = $"就業時間残り {minutes:00}:{seconds:00}";
    }

    public void AddMoney(int amount)
    {
        if (amount <= 0) return;

        CurrentMoney += amount;
        Debug.Log($"回収 +{amount}円 (合計: {CurrentMoney}円)");
    }

    // 脱出ドアを開いてもいいかを問い合わせる窓口
    public bool CanOpenExitDoor()
    {
        if (isGameEnbled) return false;

        if (CurrentMoney >= clearMoneyThreshold) return true;

        int shortage = clearMoneyThreshold - CurrentMoney;
        ShowStatusMessage($"もう少し稼ぐべきだ (あと{shortage}円 必要)");
        return false;
    }

    // 脱出ドアが開いた際に呼ばれるクリア処理
    public void TryClearGame()
    {
        if (isGameEnbled) return;

        if (CurrentMoney >= clearMoneyThreshold)
            TriggerGameClear();
    }

    public void TriggerGameClear()
    {
        if (isGameEnbled) return;
        isGameEnbled = true;

        string targetScene = string.IsNullOrEmpty(clearSceneName) ? "GameClearScene" : clearSceneName;

        if (SceneFader.Instance != null)
            SceneFader.Instance.FadeToScene(targetScene, Color.white, 2.0f);
    }

    public void TriggerGameOver()
    {
        if (isGameEnbled) return;
        isGameEnbled = true;

        string targetScene = string.IsNullOrEmpty(failedSceneName) ? "GameOverScene" : failedSceneName;

        if(SceneFader.Instance != null)
        {
            SceneFader.Instance.FadeToScene(targetScene, Color.red, 3.5f);
        }
    }

    // 画面の案内テキストにメッセージを表示し、一定時間後に消す処理
    private void ShowStatusMessage(string message)
    {
        if (statusMessageText == null) return;

        // 既に表示タイマーが動いていたら停止し、新しい表示時間でやり直す
        if (messageCoroutine != null)
            StopCoroutine(messageCoroutine);

        // 表示～非表示までのコルーチン開始
        messageCoroutine = StartCoroutine(ShowStatusMessageRoutine(message));
    }

    // メッセージを表示してから指定秒数 (messageDuration) 待って非表示にする
    private IEnumerator ShowStatusMessageRoutine(string message)
    {
        // テキストオブジェクトを有効化し、表示する文字列をセット
        statusMessageText.gameObject.SetActive(true);
        statusMessageText.text = message;

        // 指定した表示時間だけ待機
        yield return new WaitForSeconds(messageDuration);

        // 表示時間を過ぎたら文字を空にして非表示に戻す
        statusMessageText.text = "";
        statusMessageText.gameObject.SetActive(false);
    }

    // ゲームの初期化
    public void ResetGameState()
    {        
        remainingTime = TimeLimit;
        CurrentMoney = 0;
        isGameEnbled = false;
        messageCoroutine = null;
        UpdateTimerUI();
    }
}
