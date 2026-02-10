using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds annotation tool toggles based on PlayerPrefs + cell summary data.
/// Active toggles fire events on ON and OFF.
/// Disabled toggles are visual-only.
/// </summary>
public class AnnotationToolsUIController : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private CellSummaryBridge cellSummaryBridge;

    [Header("Prefabs")]
    [SerializeField] private GameObject activeAnnotationTogglePrefab;
    [SerializeField] private GameObject disabledAnnotationTogglePrefab;

    public event Action<AnnotationToggleEvent> OnActiveToolToggled;

    private readonly List<RectSlot> _slots = new();

    // Canonical supported tools (internal IDs)
    private static readonly List<string> SupportedTools = new()
    {
        "azimuth",
        "celltypist",
        "popv",
        "sc-proteomics"
    };

    // Explicit display names (UI text)
    private static readonly Dictionary<string, string> ToolDisplayNames =
        new(StringComparer.OrdinalIgnoreCase)
        {
            { "azimuth", "Azimuth" },
            { "celltypist", "Cell Typist" },
            { "popv", "popV" },
            { "sc-proteomics", "Sc-proteomics" }
        };

    // ------------------------------------------------------

    private void Awake()
    {
        CacheAndRemovePlaceholderToggles();
        BuildUIFromPlayerPrefs();
    }

    // ------------------------------------------------------
    // Placeholder capture
    // ------------------------------------------------------

    private void CacheAndRemovePlaceholderToggles()
    {
        Toggle[] placeholders = GetComponentsInChildren<Toggle>(true);

        foreach (var toggle in placeholders)
        {
            RectTransform rt = toggle.GetComponent<RectTransform>();
            _slots.Add(new RectSlot(rt));
        }

        foreach (var toggle in placeholders)
        {
            Destroy(toggle.gameObject);
        }
    }

    // ------------------------------------------------------
    // UI Build
    // ------------------------------------------------------

    private void BuildUIFromPlayerPrefs()
    {
        if (cellSummaryBridge == null)
        {
            Debug.LogError("CellSummaryBridge not assigned.");
            return;
        }

        string organ = PlayerPrefs.GetString("Organ", "Heart");
        string sex   = PlayerPrefs.GetString("Sex", "Female");

        // 1. Count tools from data
        Dictionary<string, int> toolCounts =
            cellSummaryBridge.GetCellSummaries()
                .Where(e =>
                    string.Equals(e.Organ, organ, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(e.Sex, sex, StringComparison.OrdinalIgnoreCase))
                .GroupBy(e => e.Tool.Trim().ToLowerInvariant())
                .ToDictionary(g => g.Key, g => g.Count());

        // 2. Active tools (supported + present)
        List<string> activeTools = SupportedTools
            .Where(tool =>
                toolCounts.TryGetValue(tool, out int count) && count > 0)
            .ToList();

        // 3. Disabled tools (supported but NOT present)
        List<string> disabledTools = SupportedTools
            .Where(tool => !activeTools.Contains(tool))
            .ToList();

        // 4. Final ordered list (active first, then disabled)
        List<string> finalToolOrder = new();
        finalToolOrder.AddRange(activeTools);
        finalToolOrder.AddRange(disabledTools);

        // 5. Spawn in slot order
        int spawnCount = Mathf.Min(_slots.Count, finalToolOrder.Count);

        for (int i = 0; i < spawnCount; i++)
        {
            string tool = finalToolOrder[i];
            RectSlot slot = _slots[i];

            if (i < activeTools.Count)
            {
                SpawnActiveToggle(tool, slot, i);
            }
            else
            {
                SpawnDisabledToggle(tool, slot);
            }
        }
    }

    // ------------------------------------------------------
    // Toggle spawning
    // ------------------------------------------------------

    private void SpawnActiveToggle(string tool, RectSlot slot, int slotIndex)
    {
        GameObject go = Instantiate(activeAnnotationTogglePrefab, transform);

        ApplySlot(go.GetComponent<RectTransform>(), slot);
        SetLabel(go, tool);

        Toggle toggle = go.GetComponentInChildren<Toggle>(true);
        toggle.isOn = true;

        int instanceId = go.GetInstanceID();

        toggle.onValueChanged.AddListener(isOn =>
        {
            var evt = new AnnotationToggleEvent(
                tool,
                slotIndex,
                instanceId,
                isOn
            );

            // Fire event for BOTH ON and OFF
            OnActiveToolToggled?.Invoke(evt);

            // Log state change
            Debug.Log(
                isOn
                    ? $"[Annotation Toggle ON] Tool: {evt.Tool}"
                    : $"[Annotation Toggle OFF] Tool: {evt.Tool}"
            );
        });
    }

    private void SpawnDisabledToggle(string tool, RectSlot slot)
    {
        GameObject go = Instantiate(disabledAnnotationTogglePrefab, transform);

        ApplySlot(go.GetComponent<RectTransform>(), slot);
        SetLabel(go, tool);

        Toggle toggle = go.GetComponentInChildren<Toggle>(true);
        if (toggle != null)
            toggle.isOn = false;
    }

    // ------------------------------------------------------
    // Utilities
    // ------------------------------------------------------

    private static void ApplySlot(RectTransform rt, RectSlot slot)
    {
        rt.anchorMin        = slot.AnchorMin;
        rt.anchorMax        = slot.AnchorMax;
        rt.anchoredPosition = slot.AnchoredPosition;
        rt.sizeDelta        = slot.SizeDelta;
        rt.localScale       = slot.LocalScale;
        rt.localRotation    = slot.LocalRotation;
    }

    private static void SetLabel(GameObject root, string tool)
    {
        TMP_Text label = root.GetComponentInChildren<TMP_Text>(true);
        if (label == null)
            return;

        if (ToolDisplayNames.TryGetValue(tool, out string displayName))
        {
            label.text = displayName;
        }
        else
        {
            label.text = tool;
            Debug.LogWarning($"No display name mapping for tool: {tool}");
        }
    }

    // ------------------------------------------------------
    // Slot definition
    // ------------------------------------------------------

    private readonly struct RectSlot
    {
        public readonly Vector2 AnchorMin;
        public readonly Vector2 AnchorMax;
        public readonly Vector2 AnchoredPosition;
        public readonly Vector2 SizeDelta;
        public readonly Vector3 LocalScale;
        public readonly Quaternion LocalRotation;

        public RectSlot(RectTransform rt)
        {
            AnchorMin        = rt.anchorMin;
            AnchorMax        = rt.anchorMax;
            AnchoredPosition = rt.anchoredPosition;
            SizeDelta        = rt.sizeDelta;
            LocalScale       = rt.localScale;
            LocalRotation    = rt.localRotation;
        }
    }
}
