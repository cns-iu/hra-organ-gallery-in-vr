using HRAOrganGallery;
using HRAOrganGallery.Assets.Scripts.Scene;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Assets.Scripts.Shared;
using HRAOrganGallery.Assets.Scripts;

namespace Assets.Scripts.Data
{
    public class TissueBlockData : MonoBehaviour
    {
        [field: SerializeField]
        public string JsonLdId { get; set; }

        [field: SerializeField]
        public string EntityId { get; set; }

        [field: SerializeField]
        public string[] CcfAnnotations { get; set; }

        [field: SerializeField]
        public string ReferenceOrgan;

        public void Init(Node node, string refOrgan = "")
        {
            JsonLdId = node.jsonLdId.Replace("\"", "");
            EntityId = node.entityId;
            CcfAnnotations = node.ccf_annotations;
            ReferenceOrgan = refOrgan;
        }
	}
}