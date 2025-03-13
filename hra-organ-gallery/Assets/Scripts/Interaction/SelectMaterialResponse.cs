using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    public class SelectMaterialResponse : MonoBehaviour, ISelect
    {
        private SetButtonState colorHandler;

        public void OnSelectEnter()
        {
            Debug.Log("selected");
            colorHandler.State = ButtonState.Pressed;
        }

        public void OnSelectExit()
        {
            Debug.Log("exited");
            colorHandler.State = ButtonState.Ready;
        }

        private void Awake() {
            colorHandler = GetComponent<SetButtonState>();
        }
    }
}
