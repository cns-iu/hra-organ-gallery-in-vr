using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Data;
using UnityEngine;
using Assets.Scripts.Shared;

namespace HRAOrganGallery
{
    public class VisualizationManager : MonoBehaviour
    {
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            OnHRApopExistsForPickedOrgan = null;
        }

        public static event Action<bool> OnHRApopExistsForPickedOrgan;

        [SerializeField] private SOHraApiAsCellSummaries SOASCellSummaries;
        [SerializeField] private List<string> hrapopDataPackage = new List<string> { };

        private void OnEnable()
        {
            OrganCaller.OnOrganPicked += HandleOrganPicked;
        }

        private void OnDestroy()
        {
            OrganCaller.OnOrganPicked -= HandleOrganPicked;
        }

        private void HandleOrganPicked(OrganData data)
        {
            OnHRApopExistsForPickedOrgan?.Invoke(CheckIfHRApopExists(data));
        }

        private bool CheckIfHRApopExists(OrganData data)
        {
            bool exists = false;

            foreach (var summary in SOASCellSummaries.rows)
            {
                if (summary.organ_id == data.RepresentationOf && summary.sex == data.Sex)
                {
                    exists = true;
                    PlayerPrefs.SetString("organ_id", summary.organ_id);
                    PlayerPrefs.SetString("reference_organ", data.ReferenceOrgan);
                    PlayerPrefs.SetString("sex", data.Sex);
                    PlayerPrefs.SetString("organ_label", data.Tooltip);
                    break;
                }
            }

            return exists;
        }

    }

}

public class HRApopDataPackage
{
    public string organ_id;
    public string organ_label;
    public string reference_organ;
}
