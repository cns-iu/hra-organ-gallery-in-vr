using UnityEngine;
using UnityEditor;
using System.IO;
using HRAOrganGallery;

public static class CreateCellTypeColorMapFromText
{
    private const string OutputPath = "Assets/ScriptableObjects/Multiscale ColorSchemes/multiscale_CellTypeColors.asset";

    // Paste your TXT content here
    private const string RawText =
@"CellType,HexColor
epithelial cell,#70A5A8
mesenchymal cell,#CD8490
immune cell,#8DC599
endothelial cell,#F9CE8D
neural cell,#7495AE
other,#898AB4";

    [MenuItem("Tools/Create SOCellTypeColorMap From Embedded Text")]
    public static void CreateAsset()
    {
        var map = ScriptableObject.CreateInstance<SOCellTypeColorMap>();
        map.values.Clear();

        var lines = RawText.Split('\n');

        for (int i = 1; i < lines.Length; i++) // skip header
        {
            var line = lines[i].Trim();
            if (string.IsNullOrWhiteSpace(line))
                continue;

            var parts = line.Split(',');
            if (parts.Length != 2)
                continue;

            string cellType = parts[0].Trim();
            string hex = parts[1].Trim();

            if (ColorUtility.TryParseHtmlString(hex, out Color color))
            {
                map.values.Add(new CellTypeColorPair(cellType, color));
            }
            else
            {
                Debug.LogWarning($"Invalid hex color: {hex}");
            }
        }

        // Ensure folder exists
        var directory = Path.GetDirectoryName(OutputPath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        AssetDatabase.CreateAsset(map, OutputPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("SOCellTypeColorMap created at: " + OutputPath);
    }
}