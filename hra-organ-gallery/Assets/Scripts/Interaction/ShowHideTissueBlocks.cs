using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    public class ShowHideTissueBlocks : MonoBehaviour
    {
        private MeshRenderer meshRenderer;

        private void Awake()
        {
            meshRenderer = GetComponent<MeshRenderer>();
            ShowHideTissueBlocksManager.OnTissueBlockVisbilityChanged += SetMeshRenderer;
        }

        private void SetMeshRenderer(bool hide)
        {
            meshRenderer.enabled = !hide;
        }
    }
}
