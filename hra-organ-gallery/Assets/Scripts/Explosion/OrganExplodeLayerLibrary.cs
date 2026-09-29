using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace HRAOrganGallery
{
    /// <summary>
    /// Keywords for one explode layer. A mesh joins the layer if a keyword matches whole words in its name or in any parent's name.
    /// </summary>
    [Serializable]
    public class ExplodeLayerKeywords
    {
        public string Name;
        [Tooltip("Whole words from a structure name, without sex or side, e.g. kidney_capsule or renal_medulla")]
        public List<string> Keywords = new List<string>();
    }

    /// <summary>
    /// Explode layers for one organ, outermost first
    /// </summary>
    [Serializable]
    public class OrganExplodeLayers
    {
        [Tooltip("Organ name without source, sex, or side, e.g. kidney for 3d-vh-f-kidney-l")]
        public string OrganKey;
        public List<ExplodeLayerKeywords> Layers = new List<ExplodeLayerKeywords>();
    }

    /// <summary>
    /// Per-organ explode layers shared by every scene. Organs without an entry fall back to automatic layers.
    /// </summary>
    [CreateAssetMenu(fileName = "OrganExplodeLayers", menuName = "HRA/Organ Explode Layers")]
    public class OrganExplodeLayerLibrary : ScriptableObject
    {
        [SerializeField] private List<OrganExplodeLayers> _organs = new List<OrganExplodeLayers>();

        //3d-vh-f-kidney-l -> kidney
        private static readonly Regex ModelName = new Regex(@"^3d-[a-z]+-[fm]-(.+?)(-[lr])?$", RegexOptions.IgnoreCase);
        //VH_F_ / VH_M_ prefix and _L / _R side markers in structure names
        private static readonly Regex SexPrefix = new Regex(@"^[a-z]+_[fm]_", RegexOptions.IgnoreCase);
        private static readonly Regex SideMarker = new Regex(@"_[lr](?=_|$)", RegexOptions.IgnoreCase);

        public bool TryGetLayers(string organKey, out OrganExplodeLayers layers)
        {
            layers = _organs.Find(o => string.Equals(o.OrganKey?.Trim(), organKey, StringComparison.OrdinalIgnoreCase));
            return layers != null && layers.Layers.Count > 0;
        }

        /// <summary>
        /// Returns the organ key for an HRA model name, or null if the name is not an HRA model name
        /// </summary>
        public static string GetOrganKey(string modelName)
        {
            Match match = ModelName.Match(modelName.Trim());
            return match.Success ? match.Groups[1].Value.ToLower() : null;
        }

        /// <summary>
        /// True if the keyword appears as whole words in a cleaned structure name:
        /// patella matches patella but not patellar_surface; cortex_of_kidney matches outer_cortex_of_kidney
        /// </summary>
        public static bool MatchesKeyword(string cleanedName, string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return false;
            return ("_" + cleanedName + "_").Contains("_" + keyword.Trim().ToLower() + "_");
        }

        /// <summary>
        /// Lowercases a structure name and removes sex and side, e.g. VH_F_kidney_capsule_L -> kidney_capsule
        /// </summary>
        public static string CleanStructureName(string name)
        {
            string result = SexPrefix.Replace(name.Trim(), "");
            result = SideMarker.Replace(result, "");
            //a model root renamed after its file (e.g. 3d-vh-f-trachea) can itself be a mesh, so hyphens separate words too
            return result.Replace('-', '_').ToLower();
        }
    }
}
