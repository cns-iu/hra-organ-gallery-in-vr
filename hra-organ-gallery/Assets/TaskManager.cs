using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Transformers;

namespace HRAOrganGallery
{
    public class TaskManager : MonoBehaviour
    {
        [Header("Task Objects")]
        [SerializeField] private GameObject initialIncision;
        [SerializeField] private GameObject skinReflected;
        [SerializeField] private GameObject breastPlate;
        [SerializeField] private GameObject incision0;

        [Header("Buttons")]
        [SerializeField] private GameObject viewModelsButton;

        [Header("Interactables")]
        [SerializeField] private XRBaseInteractable incision1;
        [SerializeField] private XRBaseInteractable incision2;

        [Header("Directions")]
        [SerializeField] private GameObject yIncisionDirection;
        [SerializeField] private GameObject cavityDirection;
        [SerializeField] private GameObject parallelIncisionDirection;
        [SerializeField] private GameObject modelsSelectDirection;

        public static TaskManager Instance;

        private int currentTaskIndex = 0;

        private void Awake()
        {
            Instance = this;
        }

        private void OnSelected(SelectEnterEventArgs args)
        {
            incision0.SetActive(true);
            yIncisionDirection.SetActive(true);
        }


        private void Start()
        {
            // Listen for selections
            incision1.selectEntered.AddListener(OnBothSelected);
            incision2.selectEntered.AddListener(OnBothSelected);
            initialIncision.GetComponent<XRBaseInteractable>().selectEntered.AddListener(OnSelected);
            // Make organs not yet grabable.
            initialIncision.GetComponent<XRGrabInteractable>().trackPosition = false;
            initialIncision.GetComponent<XRGrabInteractable>().trackRotation = false;
            skinReflected.GetComponent<XRGrabInteractable>().trackPosition = false;
            skinReflected.GetComponent<XRGrabInteractable>().trackRotation = false;
            breastPlate.GetComponent<XRGrabInteractable>().trackPosition = false;
            breastPlate.GetComponent<XRGrabInteractable>().trackRotation = false;
            // Make organs not yet scalable
            breastPlate.GetComponent<XRGeneralGrabTransformer>().enabled = false;
            skinReflected.GetComponent<XRGeneralGrabTransformer>().enabled = false;
            initialIncision.GetComponent<XRGeneralGrabTransformer>().enabled = false;
            StartTask(currentTaskIndex);
        }

        public void TryCompleteTask(int index)
        {
            if (index != currentTaskIndex)
                return;

            currentTaskIndex++;
            StartTask(currentTaskIndex);
        }

        private void StartTask(int index)
        {
            switch (index)
            {
                case 0:
                    SetupTask0();
                    break;

                case 1:
                    SetupTask1();
                    break;

                case 2:
                    SetupTask2();
                    break;

                case 3:
                    SetupTask3();
                    break;    

                default:
                    Debug.Log("All tasks complete.");
                    break;
            }
        }

        private void SetupTask0()
        {
            Debug.Log("Starting Task 0");
        }

        private void SetupTask1() //Select chest to examine (2)
        {
            Debug.Log("Starting Task 1");
            cavityDirection.SetActive(false);
            initialIncision.SetActive(false);
            incision0.SetActive(false);
            skinReflected.SetActive(true);
            parallelIncisionDirection.SetActive(true);
            
        }

        private void SetupTask2() //Reflect back skin of thoracic cavity (3)
        {
            skinReflected.SetActive(false);
            breastPlate.SetActive(true);
            parallelIncisionDirection.SetActive(true);
            TryCompleteTask(2);
            Debug.Log("Starting Task 2");
        }

        // Removal of sternum. Inspect heart with pericardium
        private void SetupTask3()
        {
            initialIncision.GetComponent<XRBaseInteractable>().selectEntered.RemoveAllListeners();
            modelsSelectDirection.SetActive(true);
            parallelIncisionDirection.SetActive(false);
            viewModelsButton.SetActive(true);
            // Make organs grabable.
            initialIncision.GetComponent<XRGrabInteractable>().trackPosition = true;
            initialIncision.GetComponent<XRGrabInteractable>().trackRotation = true;
            skinReflected.GetComponent<XRGrabInteractable>().trackPosition = true;
            skinReflected.GetComponent<XRGrabInteractable>().trackRotation = true;
            breastPlate.GetComponent<XRGrabInteractable>().trackPosition = true;
            breastPlate.GetComponent<XRGrabInteractable>().trackRotation = true;
            // Make organs scalable
            breastPlate.GetComponent<XRGeneralGrabTransformer>().enabled = true;
            skinReflected.GetComponent<XRGeneralGrabTransformer>().enabled = true;
            initialIncision.GetComponent<XRGeneralGrabTransformer>().enabled = true;
        }

        private void OnBothSelected(SelectEnterEventArgs args)
        {
            if (currentTaskIndex != 1)
                return;

            if (incision1.isSelected || incision2.isSelected)
            {
                Debug.Log("Both incisions selected!");

                // Trigger your event here
                TryCompleteTask(1);
            }
        }
    }
}