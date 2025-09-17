using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using System.Runtime.InteropServices;

namespace HRAOrganGallery
{


    public class TissueInstancerIndirect : MonoBehaviour
    {
        [Header("Rendering")]
        public Mesh quadMesh;
        public Material instancedMaterial; // Must use a shader supporting instancing indirect
        public int instanceCount = 500_000;
        public float spawnRadius = 10f;
        public float defaultSize = 0.1f;

        [Header("XR Root")]
        public Transform tissueRoot;

        // GPU buffers
        private ComputeBuffer argsBuffer;
        private ComputeBuffer instanceDataBuffer;

        // Struct to hold per-instance data on GPU
        struct InstanceData
        {
            public Vector3 position;
            public Vector3 scale;
            public Vector4 color;
        }

        private InstanceData[] instanceDataArray;

        void Start()
        {
            if (!quadMesh || !instancedMaterial || !tissueRoot)
            {
                Debug.LogError("Assign all references.");
                return;
            }

            // Initialize instance data array
            instanceDataArray = new InstanceData[instanceCount];
            for (int i = 0; i < instanceCount; i++)
            {
                instanceDataArray[i].position = Random.insideUnitSphere * spawnRadius;
                instanceDataArray[i].scale = Vector3.one * defaultSize;
                instanceDataArray[i].color = Vector4.one; // white
            }

            // Create GPU buffer for instance data
            instanceDataBuffer = new ComputeBuffer(instanceCount, sizeof(float) * (3 + 3 + 4)); // position + scale + color
            instanceDataBuffer.SetData(instanceDataArray);
            instancedMaterial.SetBuffer("_PerInstanceData", instanceDataBuffer);

            // Arguments buffer for DrawMeshInstancedIndirect
            uint[] args = new uint[5] { quadMesh.GetIndexCount(0), (uint)instanceCount, 0, 0, 0 };
            argsBuffer = new ComputeBuffer(1, args.Length * sizeof(uint), ComputeBufferType.IndirectArguments);
            argsBuffer.SetData(args);
        }

        void Update()
        {
            // Update root transform for all instances
            instancedMaterial.SetMatrix("_RootMatrix", tissueRoot.localToWorldMatrix);

            // Draw all instances in a single draw call
            Graphics.DrawMeshInstancedIndirect(quadMesh, 0, instancedMaterial,
                                               new Bounds(Vector3.zero, Vector3.one * 1000f), argsBuffer);
        }

        public void Highlight(int index, Color color)
        {
            if (index < 0 || index >= instanceCount) return;
            instanceDataArray[index].color = new Vector4(color.r, color.g, color.b, color.a);
            instanceDataBuffer.SetData(instanceDataArray, index, index, 1); // update single instance
        }

        public void ResetHighlight(int index)
        {
            if (index < 0 || index >= instanceCount) return;
            instanceDataArray[index].color = Vector4.one;
            instanceDataBuffer.SetData(instanceDataArray, index, index, 1);
        }

        private void OnDestroy()
        {
            if (instanceDataBuffer != null) instanceDataBuffer.Release();
            if (argsBuffer != null) argsBuffer.Release();
        }
    }



}
