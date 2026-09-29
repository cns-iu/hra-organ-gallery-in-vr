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
}

[Serializable]
public class HexColorPair
{
    public string hexValue;
    public Color color;

    public HexColorPair(string hex, Color col) => (hexValue, color) = (hex, col);
}
