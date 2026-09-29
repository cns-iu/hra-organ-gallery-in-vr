using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HRAOrganGallery
{
    /// <summary>
    /// The meshes that explode together in one layer (shown in the Inspector for debugging)
    /// </summary>
    [Serializable]
    public class ExplodeLayer
    {
        public string Name;
        public List<Transform> Parts = new List<Transform>();
    }

    public enum ExplodeLayerSource { None, Library, Containment }

    /// <summary>
    /// Explodes an organ into its anatomical structures (AS), one layer at a time from the outside in.
    /// Attach to the root of an organ model. Adapted from the earlier ExplodingViewManager.
    /// Layers come from the OrganExplodeLayerLibrary entry for this organ; organs without an entry
    /// fall back to layering by which meshes enclose which.
    /// HRA GLB nodes all have identity transforms (vertices are in body space), so part centers
    /// come from mesh bounds rather than transform positions.
    /// </summary>
    public class OrganExploder : MonoBehaviour
    {
        [Header("Explode")]
        [Range(0, 1)]
        [SerializeField] private float _explodeValue;
        [Tooltip("How far the innermost layer travels at full explosion, as a fraction of the organ's size (the middle side of its bounding box). Each layer further out travels one more step of this distance.")]
        [SerializeField] private float _explodeFraction = .4f;
        [field: SerializeField] public bool CanBeExploded { get; set; } = true;

        [Header("Layers")]
        [SerializeField] private OrganExplodeLayerLibrary _layerLibrary;
        [Tooltip("Leave empty to read the organ key from the model name, e.g. 3d-vh-f-kidney-l -> kidney")]
        [SerializeField] private string _organKeyOverride;

        [Header("Rendering")]
        [SerializeField] private bool _disableShadows = true;

        [Header("Debug (read only)")]
        [SerializeField] private string _organKey;
        [SerializeField] private ExplodeLayerSource _layerSource;
        [SerializeField] private List<ExplodeLayer> _layers = new List<ExplodeLayer>();
        [SerializeField] private Vector3 _centroid;
        [Tooltip("Distance of one explode step in the organ's local units: Explode Fraction x the middle side of the organ's bounding box")]
        [SerializeField] private float _explodeStep;

        private class Part
        {
            public Transform Transform;
            public Bounds LocalBounds;
            public int Depth;
            public int Layer;
            //both in organ-local space; positions are set in organ space so meshes with mesh children
            //(e.g. femur) and their children can each move to their own target
            public Vector3 StartPosition;
            public Vector3 Offset;
        }

        private readonly List<Part> _parts = new List<Part>();
        private float _appliedValue = -1f;

        public float ExplodeValue
        {
            get { return _explodeValue; }
            set { _explodeValue = Mathf.Clamp01(value); }
        }

        public IReadOnlyList<ExplodeLayer> Layers { get { return _layers; } }

        //Start rather than Awake so the library can be assigned after AddComponent at runtime
        private void Start()
        {
            CollectParts();
            if (_parts.Count < 2)
            {
                CanBeExploded = false;
                return;
            }

            if (_disableShadows) SimplifyLighting();
            _organKey = string.IsNullOrWhiteSpace(_organKeyOverride) ? FindOrganKey() : _organKeyOverride.Trim().ToLower();

            if (_layerLibrary != null && _organKey != null && _layerLibrary.TryGetLayers(_organKey, out OrganExplodeLayers entry))
            {
                AssignLayersFromLibrary(entry);
                _layerSource = ExplodeLayerSource.Library;
            }
            else
            {
                AssignLayersByContainment();
                _layerSource = ExplodeLayerSource.Containment;
            }

            BuildDebugLayers();
            ComputeOffsets();
        }

        private void Update()
        {
            if (Mathf.Approximately(_appliedValue, _explodeValue)) return;
            SetPositionsByExplodeValue();
        }

        private void OnValidate()
        {
            _explodeValue = Mathf.Clamp01(_explodeValue);
            _appliedValue = -1f;
        }

        private void CollectParts()
        {
            _parts.Clear();

            //every mesh counts, not only leaves: some HRA nodes (e.g. femur, retina, trachea) have a mesh and mesh children
            foreach (MeshFilter filter in GetComponentsInChildren<MeshFilter>(true))
            {
                if (filter.sharedMesh == null || filter.GetComponent<Renderer>() == null) continue;

                _parts.Add(new Part
                {
                    Transform = filter.transform,
                    Depth = GetDepth(filter.transform),
                    LocalBounds = GetOrganLocalBounds(filter.transform, filter.sharedMesh.bounds)
                });
            }

            //parents are positioned before their children
            _parts.Sort((a, b) => a.Depth.CompareTo(b.Depth));
        }

        private int GetDepth(Transform t)
        {
            int depth = 0;
            for (; t != transform && t != null; t = t.parent) depth++;
            return depth;
        }

        /// <summary>
        /// Mesh bounds in this organ's local space, so results do not depend on where the organ is placed
        /// </summary>
        private Bounds GetOrganLocalBounds(Transform mesh, Bounds meshBounds)
        {
            Vector3 min = meshBounds.min;
            Vector3 max = meshBounds.max;
            Bounds result = new Bounds(transform.InverseTransformPoint(mesh.TransformPoint(min)), Vector3.zero);
            for (int i = 1; i < 8; i++)
            {
                Vector3 corner = new Vector3((i & 1) == 0 ? min.x : max.x, (i & 2) == 0 ? min.y : max.y, (i & 4) == 0 ? min.z : max.z);
                result.Encapsulate(transform.InverseTransformPoint(mesh.TransformPoint(corner)));
            }
            return result;
        }

        private void SimplifyLighting()
        {
            foreach (Part part in _parts)
            {
                Renderer r = part.Transform.GetComponent<Renderer>();
                r.receiveShadows = false;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }

        /// <summary>
        /// Reads the organ key from the first HRA model name on this object or below it
        /// </summary>
        private string FindOrganKey()
        {
            foreach (Transform t in GetComponentsInChildren<Transform>(true))
            {
                string key = OrganExplodeLayerLibrary.GetOrganKey(t.name);
                if (key != null) return key;
            }
            return null;
        }

        /// <summary>
        /// Each mesh joins the first layer with a keyword matching its own or any parent's name.
        /// Unmatched meshes go into an extra innermost layer.
        /// </summary>
        private void AssignLayersFromLibrary(OrganExplodeLayers entry)
        {
            //names shared by every mesh (e.g. VH_F_left_kidney) would match everything, so stop below them
            Transform commonAncestor = FindCommonAncestor();

            List<string> unmatched = new List<string>();
            foreach (Part part in _parts)
            {
                //a mesh's own name always counts, even when it is the common ancestor (e.g. trachea)
                List<string> names = new List<string> { OrganExplodeLayerLibrary.CleanStructureName(part.Transform.name) };
                for (Transform t = part.Transform.parent; t != null && t != commonAncestor && part.Transform != commonAncestor; t = t.parent)
                {
                    names.Add(OrganExplodeLayerLibrary.CleanStructureName(t.name));
                }

                part.Layer = entry.Layers.FindIndex(layer => layer.Keywords.Any(keyword =>
                    names.Any(n => OrganExplodeLayerLibrary.MatchesKeyword(n, keyword))));

                if (part.Layer < 0)
                {
                    part.Layer = entry.Layers.Count;
                    unmatched.Add(part.Transform.name);
                }
            }

            if (unmatched.Count > 0)
            {
                Debug.LogWarning($"{name}: {unmatched.Count} meshes match no layer keyword for '{entry.OrganKey}' and explode last: {string.Join(", ", unmatched)}");
            }
        }

        private Transform FindCommonAncestor()
        {
            for (Transform t = _parts[0].Transform; t != null; t = t.parent)
            {
                if (_parts.All(p => p.Transform.IsChildOf(t))) return t;
            }
            return transform;
        }

        /// <summary>
        /// Fallback: peels shells off layer by layer. A shell is a mesh whose bounds hold at least half of the
        /// remaining meshes' centers. When no shells are left, everything remaining forms the last layer,
        /// so organs whose parts sit side by side (e.g. lung) explode in one layer.
        /// </summary>
        private void AssignLayersByContainment()
        {
            List<Part> remaining = new List<Part>(_parts);
            int layer = 0;

            while (remaining.Count > 1)
            {
                List<Part> shells = remaining.FindAll(shell =>
                    remaining.Count(p => p != shell && shell.LocalBounds.Contains(p.LocalBounds.center)) >= (remaining.Count - 1) * .5f);

                if (shells.Count == 0 || shells.Count == remaining.Count) break;

                shells.ForEach(s => s.Layer = layer);
                remaining.RemoveAll(shells.Contains);
                layer++;
            }

            remaining.ForEach(p => p.Layer = layer);
        }

        private void BuildDebugLayers()
        {
            //drop empty layers, e.g. layer numbers 0, 2, 3 become 0, 1, 2
            List<int> used = _parts.Select(p => p.Layer).Distinct().OrderBy(l => l).ToList();
            _parts.ForEach(p => p.Layer = used.IndexOf(p.Layer));

            _layers = new List<ExplodeLayer>();
            for (int i = 0; i < used.Count; i++)
            {
                _layers.Add(new ExplodeLayer
                {
                    Name = $"Layer {i + 1}",
                    Parts = _parts.Where(p => p.Layer == i).Select(p => p.Transform).ToList()
                });
            }
        }

        /// <summary>
        /// Computes each part's start position and explode offset in organ-local space,
        /// so the explosion stays correct when the organ is moved, rotated, or scaled.
        /// </summary>
        private void ComputeOffsets()
        {
            Bounds centers = new Bounds(_parts[0].LocalBounds.center, Vector3.zero);
            _parts.ForEach(p => centers.Encapsulate(p.LocalBounds.center));
            _centroid = centers.center;

            //the middle side ignores how long (spinal cord) or flat an organ is, so the step fits its bulk
            Bounds organBounds = _parts[0].LocalBounds;
            _parts.ForEach(p => organBounds.Encapsulate(p.LocalBounds));
            float[] sides = { organBounds.size.x, organBounds.size.y, organBounds.size.z };
            Array.Sort(sides);
            _explodeStep = _explodeFraction * sides[1];

            foreach (Part part in _parts)
            {
                //outer layers travel further so stacked shells separate from the layers inside them
                float distance = _explodeStep * (_layers.Count - part.Layer);
                Vector3 direction = Vector3.Normalize(part.LocalBounds.center - _centroid);

                part.StartPosition = transform.InverseTransformPoint(part.Transform.position);
                part.Offset = direction * distance;
            }
        }

        /// <summary>
        /// Each layer explodes over its own slice of the explode value, outermost first
        /// </summary>
        private float GetLayerProgress(int layer)
        {
            return Mathf.Clamp01(_explodeValue * _layers.Count - layer);
        }

        private void SetPositionsByExplodeValue()
        {
            if (_layers.Count == 0) return;

            foreach (Part part in _parts)
            {
                float progress = GetLayerProgress(part.Layer);
                part.Transform.position = transform.TransformPoint(part.StartPosition + part.Offset * progress);
            }
            _appliedValue = _explodeValue;
        }
    }
}
