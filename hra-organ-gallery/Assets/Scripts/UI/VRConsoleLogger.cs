using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text;

public class VRConsoleLogger : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI logText;
    [SerializeField] private ScrollRect scrollRect;

    [Header("Layout Tuning")]
    [Tooltip("Extra height added below text to guarantee scroll space")]
    [SerializeField] private float extraScrollPadding = 150f;

    [Tooltip("Minimum height added per log batch")]
    [SerializeField] private float minimumScrollHeight = 300f;

    [Header("Log Settings")]
    [SerializeField] private int maxLines = 500;

    private RectTransform content;
    private RectTransform viewport;
    private readonly StringBuilder logBuilder = new StringBuilder();

    void Awake()
    {
        content = scrollRect.content;
        viewport = scrollRect.viewport;
    }

    void OnEnable()
    {
        Application.logMessageReceived += HandleLog;
    }

    void OnDisable()
    {
        Application.logMessageReceived -= HandleLog;
    }

    private void HandleLog(string message, string stackTrace, LogType type)
    {
        bool wasAtBottom = scrollRect.verticalNormalizedPosition <= 0.02f;

        string color = type switch
        {
            LogType.Warning   => "yellow",
            LogType.Error     => "red",
            LogType.Exception => "red",
            _                 => "white"
        };

        logBuilder.AppendLine($"<color={color}>[{type}] {message}</color>");

        if (type == LogType.Exception && !string.IsNullOrEmpty(stackTrace))
            logBuilder.AppendLine(stackTrace);

        TrimLogs();

        // 1. Assign text
        logText.text = logBuilder.ToString();

        // 2. Force TMP geometry update
        logText.ForceMeshUpdate(true);

        // 3. Calculate preferred height
        float width = viewport.rect.width;
        float textHeight = logText.GetPreferredValues(width, Mathf.Infinity).y;

        // 4. Add intentional scroll space
        float targetHeight = textHeight + extraScrollPadding;

        // Guarantee minimum scroll space
        if (targetHeight < viewport.rect.height + minimumScrollHeight)
            targetHeight = viewport.rect.height + minimumScrollHeight;

        // 5. Apply height
        content.sizeDelta = new Vector2(content.sizeDelta.x, targetHeight);

        // 6. Force ScrollRect refresh
        Canvas.ForceUpdateCanvases();

        // 7. Auto-scroll if user was at bottom
        if (wasAtBottom)
            scrollRect.verticalNormalizedPosition = 0f;
    }

    private void TrimLogs()
    {
        int lineCount = 0;
        for (int i = 0; i < logBuilder.Length; i++)
            if (logBuilder[i] == '\n')
                lineCount++;

        if (lineCount <= maxLines)
            return;

        int removeCount = lineCount - maxLines;
        int index = 0;

        for (int i = 0; i < removeCount; i++)
        {
            index = logBuilder.ToString().IndexOf('\n', index) + 1;
            if (index <= 0)
                break;
        }

        if (index > 0)
            logBuilder.Remove(0, index);
    }
}
