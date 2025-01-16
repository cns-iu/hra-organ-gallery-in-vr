using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace HRAOrganGallery
{
    public class LayerProbeSetter : MonoBehaviour
    {
        [SerializeField] private XRRayInteractor interactor;

        private void Awake()
        {
            //get interactor

            //subscribe to select event
            interactor.selectEntered.AddListener((SelectEnterEventArgs args) =>
            {

            });
        }
    }
}
