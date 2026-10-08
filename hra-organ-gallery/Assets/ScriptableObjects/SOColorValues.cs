using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[
        CreateAssetMenu(
            fileName = "SOColorValues",
            menuName = "ScriptableObjects/SOColorValues",
            order = 1)
    ]
public class SOColorValues : ScriptableObject
{
    [SerializeField] public List<HexColorPair> values = new List<HexColorPair>();

    /// <summary>
    /// Maps 0..1 onto values: 0 is the first color, 1 the last, values in between blend the two neighboring colors. Returns white if values is empty.
    /// </summary>
    public Color Evaluate(float normalized)
    {
        if (values.Count == 0) return Color.white;
        if (values.Count == 1) return values[0].color;

        float scaled = Mathf.Clamp01(normalized) * (values.Count - 1);
        int i = Mathf.Min((int)scaled, values.Count - 2);
        return Color.Lerp(values[i].color, values[i + 1].color, scaled - i);
    }
}

[Serializable]
public class HexColorPair
{
    public string hexValue;
    public Color color;

    public HexColorPair(string hex, Color col) => (hexValue, color) = (hex, col);
}
