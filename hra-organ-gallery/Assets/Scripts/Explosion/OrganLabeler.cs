using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    /// <summary>
    /// Shows the anatomical structure (AS) name of the part under the controller ray while the organ is exploded.
    /// Attach next to OrganExploder. Names come from RuiReferenceData (tooltip of the scene node whose @id ends in
    /// the mesh name); meshes without an entry fall back to a cleaned mesh name.
    /// Parts only get hover colliders while exploded, so they never block interaction with the assembled organ.
    /// </summary>
    [RequireComponent(typeof(OrganExploder))]
    public class OrganLabeler : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private SORuiReferenceData _referenceData;

        [Header("Show")]
        [Tooltip("Labels appear once the explode value is above this")]
        [Range(0, 1)]
        [SerializeField] private float _explodeThreshold = .05f;
        [Tooltip("Gap between the top of a part and its label, in meters")]
        [SerializeField] private float _offset = .01f;

        [Header("Style (V1)")]
        [SerializeField] private TMP_FontAsset _font;
        [Tooltip("Optional rounded rectangle sprite (sliced). Leave empty for square corners.")]
        [SerializeField] private Sprite _background;
        [SerializeField] private Color _fillColor = new Color32(0xEF, 0xF2, 0xF5, 0xFF);
        [SerializeField] private Color _fontColor = Color.black;
        [Tooltip("Label size in meters. The label widens past Min Width for long names.")]
        [SerializeField] private float _minWidth = .13f;
        [SerializeField] private float _height = .03f;
        [SerializeField] private float _fontSize = .014f;
        [Tooltip("Space kept clear around the text on all four sides, in meters")]
        [SerializeField] private float _padding = .002f;

        //the canvas is laid out in pixels; this converts meters to canvas pixels
        private const float PIXELS_PER_METER = 4000f;

        //source prefixes in HRA mesh names, e.g. VH_F_, VH_M_, Allen_, Yao_
        private static readonly Regex SourcePrefix = new Regex(@"^(vh_[fm]_|allen_|yao_)", RegexOptions.IgnoreCase);

        /// <summary>
        /// One label: a world-space canvas with a background box and text
        /// </summary>
        private class LabelView
        {
            public GameObject Root;
            public RectTransform Box;
            public TextMeshProUGUI Text;
        }

        private OrganExploder _exploder;
        private readonly Dictionary<Transform, string> _names = new Dictionary<Transform, string>();
        private readonly List<MeshCollider> _colliders = new List<MeshCollider>();
        private readonly List<Transform> _hovered = new List<Transform>();
        private bool _isExploded;

        private LabelView _hoverLabel;

        private void Awake()
        {
            _exploder = GetComponent<OrganExploder>();
        }

        private void Start()
        {
            Dictionary<string, string> tooltips = BuildTooltipLookup();
            foreach (MeshFilter filter in GetComponentsInChildren<MeshFilter>(true))
            {
                if (filter.sharedMesh == null || filter.GetComponent<Renderer>() == null) continue;

                Transform part = filter.transform;
                _names[part] = tooltips.TryGetValue(part.name, out string tooltip) && !string.IsNullOrWhiteSpace(tooltip)
                    ? Capitalize(tooltip.Trim())
                    : Capitalize(CleanMeshName(part.name));

                AddHoverTarget(part, filter.sharedMesh);
            }

            _hoverLabel = CreateLabel($"{name} AS Label");
            SetExploded(false);
        }

        private void Update()
        {
            bool isExploded = _exploder.CanBeExploded && _exploder.ExplodeValue > _explodeThreshold;
            if (isExploded != _isExploded) SetExploded(isExploded);

            if (_hoverLabel.Root.activeSelf) PlaceLabel(_hoverLabel, _hovered[_hovered.Count - 1]);
        }

        private void OnDestroy()
        {
            if (_hoverLabel != null) Destroy(_hoverLabel.Root);
        }

        /// <summary>
        /// Maps mesh names to tooltips, e.g. VH_F_kidney_capsule_L -> kidney capsule.
        /// Scene node @ids end in #mesh name, e.g. .../kidney-female-left/v1.3#VH_F_kidney_capsule_L
        /// </summary>
        private Dictionary<string, string> BuildTooltipLookup()
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            if (_referenceData == null)
            {
                Debug.LogWarning($"{name}: no RuiReferenceData assigned on OrganLabeler, labels use mesh names.");
                return result;
            }

            foreach (RuiSceneNode node in _referenceData.simpleSceneNodes)
            {
                int hash = node.jsonLdId == null ? -1 : node.jsonLdId.LastIndexOf('#');
                if (hash < 0) continue;

                string meshName = node.jsonLdId.Substring(hash + 1);
                if (!result.ContainsKey(meshName)) result[meshName] = node.tooltip;
            }
            return result;
        }

        /// <summary>
        /// VH_F_minor_calyx_L_a -> minor calyx a
        /// </summary>
        private static string CleanMeshName(string meshName)
        {
            string result = OrganExplodeLayerLibrary.CleanStructureName(SourcePrefix.Replace(meshName, ""));
            return result.Replace('_', ' ').Trim();
        }

        private static string Capitalize(string text)
        {
            return string.IsNullOrEmpty(text) ? text : char.ToUpper(text[0]) + text.Substring(1);
        }

        private void AddHoverTarget(Transform part, Mesh mesh)
        {
            //the collider must exist before the interactable so the interactable picks it up
            MeshCollider meshCollider = part.gameObject.AddComponent<MeshCollider>();
            //skip mesh cleaning and vertex welding: on tiny organs (eye, lymph node) they strip away most triangles,
            //leaving holes the ray passes through. Options must be set before the mesh, which triggers cooking.
            meshCollider.cookingOptions = MeshColliderCookingOptions.CookForFasterSimulation | MeshColliderCookingOptions.UseFastMidphase;
            meshCollider.sharedMesh = mesh;
            _colliders.Add(meshCollider);

            XRSimpleInteractable interactable = part.gameObject.AddComponent<XRSimpleInteractable>();
            interactable.hoverEntered.AddListener(_ => OnHoverEnter(part));
            interactable.hoverExited.AddListener(_ => OnHoverExit(part));
        }

        private void SetExploded(bool isExploded)
        {
            _isExploded = isExploded;
            _colliders.ForEach(c => c.enabled = isExploded);

            if (!isExploded) _hovered.Clear();
            RefreshHoverLabel();
        }

        private void OnHoverEnter(Transform part)
        {
            _hovered.Remove(part);
            _hovered.Add(part);
            RefreshHoverLabel();
        }

        private void OnHoverExit(Transform part)
        {
            _hovered.Remove(part);
            RefreshHoverLabel();
        }

        /// <summary>
        /// Shows the most recently hovered part's name, or hides the label when nothing is hovered
        /// </summary>
        private void RefreshHoverLabel()
        {
            bool show = _isExploded && _hovered.Count > 0;
            _hoverLabel.Root.SetActive(show);
            if (show) SetLabelText(_hoverLabel, _names[_hovered[_hovered.Count - 1]]);
        }

        /// <summary>
        /// Sets the text and widens the box to fit long names, never narrower than the minimum width
        /// </summary>
        private void SetLabelText(LabelView label, string text)
        {
            label.Text.text = text;
            Vector2 textSize = label.Text.GetPreferredValues(text);
            float pad = 2f * _padding * PIXELS_PER_METER;
            float width = Mathf.Max(_minWidth * PIXELS_PER_METER, textSize.x + pad);
            float height = Mathf.Max(_height * PIXELS_PER_METER, textSize.y + pad);
            label.Box.sizeDelta = new Vector2(width, height);
        }

        /// <summary>
        /// Puts the label just above the part, facing the camera
        /// </summary>
        private void PlaceLabel(LabelView label, Transform part)
        {
            Bounds bounds = part.GetComponent<Renderer>().bounds;
            Vector3 position = bounds.center + Vector3.up * (bounds.extents.y + _offset + label.Box.sizeDelta.y / PIXELS_PER_METER * .5f);
            label.Root.transform.position = position;

            Camera cam = Camera.main;
            if (cam != null) label.Root.transform.rotation = Quaternion.LookRotation(position - cam.transform.position);
        }

        private LabelView CreateLabel(string objectName)
        {
            GameObject root = new GameObject(objectName, typeof(Canvas));
            root.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            root.transform.localScale = Vector3.one / PIXELS_PER_METER;
            root.SetActive(false);

            GameObject box = new GameObject("Background", typeof(RectTransform), typeof(Image));
            box.transform.SetParent(root.transform, false);
            Image image = box.GetComponent<Image>();
            image.color = _fillColor;
            image.raycastTarget = false;
            if (_background != null)
            {
                image.sprite = _background;
                image.type = Image.Type.Sliced;
            }

            GameObject text = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            text.transform.SetParent(box.transform, false);
            RectTransform textRect = text.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            //keep the text clear of the box edges on all four sides
            float inset = _padding * PIXELS_PER_METER;
            textRect.offsetMin = new Vector2(inset, inset);
            textRect.offsetMax = new Vector2(-inset, -inset);

            TextMeshProUGUI tmp = text.GetComponent<TextMeshProUGUI>();
            if (_font != null) tmp.font = _font;
            tmp.fontSize = _fontSize * PIXELS_PER_METER;
            tmp.color = _fontColor;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.enableWordWrapping = false;
            tmp.raycastTarget = false;

            return new LabelView { Root = root, Box = box.GetComponent<RectTransform>(), Text = tmp };
        }
    }
}
