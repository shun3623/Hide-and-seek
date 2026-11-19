using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int CurrentMoney { get; private set; } = 0;

    [Header("ƒV[ƒ“‘JˆÚİ’è")]
    [SerializeField] private string clearSceneName;
    [SerializeField] private string failedSceneName;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void AddMoney(int amount)
    {
        if (amount <= 0) return;

        CurrentMoney += amount;
        Debug.Log($"‰ñû +{amount}‰~ (‡Œv: {CurrentMoney}‰~)");
    }

    public void TriggerGameOver()
    {
        string targetScene = string.IsNullOrEmpty(failedSceneName) ? "GameOverScene" : failedSceneName;

        if(SceneFader.Instance != null)
        {
            SceneFader.Instance.FadeToScene(targetScene, Color.red, 3.0f);
        }
    }
}
