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
    public class TissueBlockData : MonoBehaviour, IApiSettable
    {
        [field: SerializeField]
        public string JsonLdId { get; set; }

        [field: SerializeField]
        public string EntityId { get; set; }

        [field: SerializeField]
        public string[] CcfAnnotations { get; set; }

        [field: SerializeField]
        public string ReferenceOrgan;

        public void Init(Node node)
        {
            JsonLdId = node.jsonLdId.Replace("\"", "");
            EntityId = node.entityId;
            CcfAnnotations = node.ccf_annotations;
            ReferenceOrgan = Utils.CleanReferenceOrganName(GetReferenceOrgan(JsonLdId, SceneSetup.Instance.RuiLocationMapping));
        }

        private string GetReferenceOrgan(string jsonId, RuiLocationOrganMapping mapping)
        {
            //use https://apps.humanatlas.io/api/#get-/v1/extraction-site to look up placement target, then use a look-up
            try
            {
                //the colon was renamed to large intestine! Hence the missing matches?

                var result = "";
                return result.ToString();
            }
            catch
            {
                Debug.Log("NO MATCH FOUND");
                return "NO MATCH FOUND";

            }

        }



        //private string GetSex() { }

    }


}