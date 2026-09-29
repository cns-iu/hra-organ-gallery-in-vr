using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using TMPro;

namespace HRAOrganGallery
{
    public class OnHoverSendMessage : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            OnLegendButtonHoverEnter = null;
            OnLegendButtonHoverExit = null;
        }

        public static event Action<string> OnLegendButtonHoverEnter;
        public static event Action<string> OnLegendButtonHoverExit;

        public void OnPointerEnter(PointerEventData eventData)
        {
            OnLegendButtonHoverEnter?.Invoke(GetComponentInChildren<TMP_Text>().text);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            OnLegendButtonHoverExit?.Invoke(GetComponentInChildren<TMP_Text>().text);
        }
    }
}
