using System.Collections;
using System.Collections.Generic;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Samples.SpatialKeyboard;
using UnityEngine;
using System;
using UnityEngine.Events;

namespace HRAOrganGallery
{
    public class AsBExpressionVisualizer : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private SOAsBMeanExpressions asBMeanExpressions;
        [SerializeField] private SORuiReferenceData ruiReferenceData;

        [SerializeField] private XRKeyboard xrKeyboard;

        private UnityAction<KeyboardTextEventArgs> onInput;   // using UnityEngine.Events;

        void OnEnable()
        {
            onInput += HandleKeyboardInput;
            xrKeyboard.onTextSubmitted.AddListener(onInput);
        }

        void OnDisable()
        {
            xrKeyboard.onTextSubmitted.RemoveListener(onInput);
        }

        public void HandleKeyboardInput(KeyboardBaseEventArgs args)
        {
            Debug.Log(args.keyboard.text);
        }
    }
}
