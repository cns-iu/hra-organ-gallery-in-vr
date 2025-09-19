using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    using UnityEngine;

    public class TissueInstancer : MonoBehaviour
    {
        [Header("Rendering")]
        [SerializeField] private Mesh quadMesh;
        [SerializeField] private Material instancedMat; // Must have GPU Instancing enabled

        [Header("XR Root (grab this)")]
        [SerializeField] private Transform tissueRoot;

        [Header("Settings")]
        [SerializeField] private int instanceCount = 500_000;
        [SerializeField] private float spawnRadius = 10f;
        [SerializeField] private float defaultQuadSize = 0.1f;

        // Internal arrays
        private Matrix4x4[] localMatrices;   // per-quad local TRS
        private Matrix4x4[] worldMatrices;   // cached world matrices
        private Matrix4x4[] batchMatrices;   // temporary batch for DrawMeshInstanced
        private Vector4[] colors;            // per-quad color
        private Vector4[] colorChunk;        // reusable color array per batch
        private MaterialPropertyBlock mpb;

        private const int batchSize = 1023;

        private Matrix4x4 lastRootMatrix;

        void Awake()
        {
            if (!quadMesh) Debug.LogError("quadMesh not assigned");
            if (!instancedMat) Debug.LogError("instancedMat not assigned (enable GPU Instancing)");
            if (!tissueRoot) Debug.LogError("tissueRoot not assigned");
        }

        void Start()
        {
            localMatrices = new Matrix4x4[instanceCount];
            worldMatrices = new Matrix4x4[instanceCount];
            batchMatrices = new Matrix4x4[batchSize];
            colors = new Vector4[instanceCount];
            colorChunk = new Vector4[batchSize];
            mpb = new MaterialPropertyBlock();

            // Initialize quads
            for (int i = 0; i < instanceCount; i++)
            {
                Vector3 pos = Random.insideUnitSphere * spawnRadius;
                Quaternion rot = Quaternion.identity;
                Vector3 scale = Vector3.one * defaultQuadSize;
                localMatrices[i] = Matrix4x4.TRS(pos, rot, scale);
                colors[i] = Vector4.one; // white
            }

            // Precompute initial world matrices
            lastRootMatrix = tissueRoot.localToWorldMatrix;
            MultiplyAllLocalByRoot(lastRootMatrix, worldMatrices);
        }

        void Update()
        {
            // Update world matrices only if the tissueRoot moved
            Matrix4x4 currentRoot = tissueRoot.localToWorldMatrix;
            if (!MatrixEquals(currentRoot, lastRootMatrix))
            {
                MultiplyAllLocalByRoot(currentRoot, worldMatrices);
                lastRootMatrix = currentRoot;
            }

            // Draw in batches
            for (int i = 0; i < instanceCount; i += batchSize)
            {
                int count = Mathf.Min(batchSize, instanceCount - i);

                // Copy matrices to batch array
                for (int j = 0; j < count; j++)
                    batchMatrices[j] = worldMatrices[i + j];

                // Copy colors to reusable buffer
                for (int j = 0; j < count; j++)
                    colorChunk[j] = colors[i + j];

                mpb.SetVectorArray("_Color", colorChunk);
                Graphics.DrawMeshInstanced(quadMesh, 0, instancedMat, batchMatrices, count, mpb);
            }
        }

        // Highlight individual quad
        public void Highlight(int index, Color color)
        {
            if (index < 0 || index >= instanceCount) return;
            colors[index] = new Vector4(color.r, color.g, color.b, color.a);
        }

        public void ResetHighlight(int index)
        {
            if (index < 0 || index >= instanceCount) return;
            colors[index] = Vector4.one;
        }

        // Update a single quad's local transform
        public void SetInstanceLocalTransform(int index, Vector3 localPos, Quaternion localRot, Vector3 localScale)
        {
            if (index < 0 || index >= instanceCount) return;
            localMatrices[index] = Matrix4x4.TRS(localPos, localRot, localScale);
            worldMatrices[index] = lastRootMatrix * localMatrices[index];
        }

        // Multiply all local matrices by root to get world matrices
        private void MultiplyAllLocalByRoot(Matrix4x4 root, Matrix4x4[] outWorld)
        {
            for (int i = 0; i < localMatrices.Length; i++)
                outWorld[i] = root * localMatrices[i];
        }

        // Compare matrices (exact, works for detecting root changes)
        private bool MatrixEquals(Matrix4x4 a, Matrix4x4 b)
        {
            return a == b;
        }
    }


}
