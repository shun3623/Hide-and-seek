using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class SceneUIRegistar : MonoBehaviour
{
    public enum TargetType
    {
        TimerText,
        StutusMessageText
    }

    [SerializeField] private TargetType targetType;

    private TextMeshProUGUI tmp;
    private void Awake()
    {
        tmp = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        if (GameManager.Instance == null) return;

        if (targetType == TargetType.TimerText)
            GameManager.Instance.RegisterTimerText(tmp);
        else if (targetType == TargetType.StutusMessageText)
            GameManager.Instance.RegisterStatusMessageText(tmp);
    }
}
