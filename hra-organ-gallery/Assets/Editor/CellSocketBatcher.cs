#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using System.Linq;

namespace HRAOrganGallery
{
    public static class CellSocketBatcher
    {
        private const float CellColliderScale       = 0.35f;  // fraction of visual size (0.25–0.45 are common)
        private const float CellColliderMinRadius   = 0.03f;  // absolute minimum (meters)
        private const float CellColliderMaxRadius   = 0.12f;  // absolute maximum (meters)
        private const bool  CellColliderIsTrigger   = false;   
        private const float DefaultSocketColliderRadius = 0.3f;

        [MenuItem("Tools/7. Cells/1. Setup Cells & Sockets (batch)")]
        public static void SetupCellsAndSockets()
        {
            var root = Selection.activeGameObject;
            if (root == null)
            {
                EditorUtility.DisplayDialog("Cell setup",
                    "Select the 'cell_segmentation_manual' GameObject in the Hierarchy and run again.",
                    "OK");
                return;
            }

            var cells = root.GetComponentsInChildren<Transform>(true)
                .Select(t => t.gameObject)
                .Where(go => go.name.StartsWith("cell_", System.StringComparison.OrdinalIgnoreCase))
                .ToArray();

            if (cells.Length == 0)
            {
                EditorUtility.DisplayDialog("Cell setup",
                    $"No children matching 'cell_*' found under '{root.name}'.",
                    "OK");
                return;
            }

            // Create/find CellSockets as a sibling of the selected root
            Transform socketsParent;
            if (root.transform.parent != null)
            {
                socketsParent = root.transform.parent.Find("CellSockets");
                if (socketsParent == null)
                {
                    var socketsGO = new GameObject("CellSockets");
                    Undo.RegisterCreatedObjectUndo(socketsGO, "Create CellSockets container");
                    socketsParent = socketsGO.transform;
                    // ✅ Correct Undo call (3rd arg is a string)
                    Undo.SetTransformParent(socketsParent, root.transform.parent, "Parent CellSockets");
                }
            }
            else
            {
                var socketsGO = GameObject.Find("CellSockets");
                if (socketsGO == null)
                {
                    socketsGO = new GameObject("CellSockets");
                    Undo.RegisterCreatedObjectUndo(socketsGO, "Create CellSockets container");
                }

                socketsParent = socketsGO.transform;
                if (socketsParent.parent != null)
                {
                    Undo.SetTransformParent(socketsParent, null, "Unparent CellSockets to scene root");
                }
            }

            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();

            int processed = 0;
            foreach (var cell in cells)
                processed += ProcessCell(cell, socketsParent.gameObject);

            Undo.CollapseUndoOperations(undoGroup);
            EditorUtility.DisplayDialog("Cell setup complete",
                $"Processed {processed} cells under '{root.name}'.",
                "Nice!");
        }

        private static void ConfigureCellSphereCollider(GameObject cell, SphereCollider col)
        {
            var boundsOpt = CalcWorldRenderBounds(cell);
            Vector3 centerLocal = Vector3.zero;
            float radius = 0.06f; // reasonable fallback

            if (boundsOpt.HasValue)
            {
                var b = boundsOpt.Value;

                // Use the visual center
                centerLocal = cell.transform.InverseTransformPoint(b.center);

                // Start from size: pick the largest extent, then scale down
                float maxExtent = Mathf.Max(b.extents.x, Mathf.Max(b.extents.y, b.extents.z));
                radius = maxExtent * CellColliderScale;
            }

            // Clamp so huge cells don’t dominate, and tiny cells remain grabbable
            radius = Mathf.Clamp(radius, CellColliderMinRadius, CellColliderMaxRadius);

            col.center = centerLocal;
            col.radius = radius;
            col.isTrigger = CellColliderIsTrigger;
        }

        private static int ProcessCell(GameObject cell, GameObject socketContainer)
        {
            int didWork = 0;
            string id = DeriveId(cell.name); // "cell_114" -> "cell114"

            // --- CELL ---
            var cellId = cell.GetComponent<CellId>();
            if (cellId == null) { cellId = Undo.AddComponent<CellId>(cell); didWork++; }
            cellId.Set(id);

            var rb = cell.GetComponent<Rigidbody>();
            if (rb == null) { rb = Undo.AddComponent<Rigidbody>(cell); didWork++; }
            rb.useGravity = false;
            rb.isKinematic = true;

            // SphereCollider on the cell
            var cellSphere = cell.GetComponent<SphereCollider>();
            if (cellSphere == null)
            {
                cellSphere = Undo.AddComponent<SphereCollider>(cell);
                didWork++;
            }
            ConfigureCellSphereCollider(cell, cellSphere);


            var grab = cell.GetComponent<XRGrabInteractable>();
            if (grab == null) { grab = Undo.AddComponent<XRGrabInteractable>(cell); didWork++; }
            grab.useDynamicAttach = true;
            grab.throwOnDetach = false;

            // --- SOCKET ---
            var socketTr = socketContainer.transform.Cast<Transform>().FirstOrDefault(t => t.name == id);
            var socketGO = socketTr ? socketTr.gameObject : null;
            if (socketGO == null)
            {
                socketGO = new GameObject(id);
                Undo.RegisterCreatedObjectUndo(socketGO, $"Create socket {id}");
                didWork++;
            }

            // Pose first
            socketGO.transform.SetPositionAndRotation(cell.transform.position, cell.transform.rotation);
            socketGO.transform.localScale = Vector3.one;

            // Parent with proper Undo name
            if (socketGO.transform.parent != socketContainer.transform)
            {
                Undo.SetTransformParent(socketGO.transform, socketContainer.transform, $"Parent {id} under CellSockets");
            }

            var socketId = socketGO.GetComponent<CellId>();
            if (socketId == null) { socketId = Undo.AddComponent<CellId>(socketGO); didWork++; }
            socketId.Set(id);

            var socketSphere = socketGO.GetComponent<SphereCollider>();
            if (socketSphere == null) { socketSphere = Undo.AddComponent<SphereCollider>(socketGO); didWork++; }
            socketSphere.isTrigger = true;
            socketSphere.radius = DefaultSocketColliderRadius;

            var plain = socketGO.GetComponent<XRSocketInteractor>();
            var locked = socketGO.GetComponent<CellLockedSocketInteractor>();
            if (locked == null)
            {
                if (plain != null) Undo.DestroyObjectImmediate(plain);
                locked = Undo.AddComponent<CellLockedSocketInteractor>(socketGO);
                didWork++;
            }

            // Optional attach point:
            // var attach = cell.transform.Find("Attach");
            // if (attach != null) locked.attachTransform = attach;

            return didWork > 0 ? 1 : 0;
        }

        private static string DeriveId(string cellName)
        {
            if (cellName.StartsWith("cell_", System.StringComparison.OrdinalIgnoreCase))
                return cellName.Replace("cell_", "cell");
            return new string(cellName.Where(char.IsLetterOrDigit).ToArray());
        }

        private static Bounds? CalcWorldRenderBounds(GameObject go)
        {
            var rens = go.GetComponentsInChildren<Renderer>(true);
            if (rens == null || rens.Length == 0) return null;
            var b = rens[0].bounds;
            for (int i = 1; i < rens.Length; i++) b.Encapsulate(rens[i].bounds);
            return b;
        }
    }
}
#endif
