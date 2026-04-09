using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Transformers;

namespace HRAOrganGallery
{
    public class TaskManager : MonoBehaviour
    {
        [Header("Task Objects: Accessories")]
        [SerializeField] private GameObject heartLength;
        [SerializeField] private GameObject incision0;
        [SerializeField] private GameObject greatVessels;
        [SerializeField] private XRSocketInteractor pericardiumSocket;

        [Header("Task Objects: Instruments")]
        [SerializeField] private GameObject ruler;
        [SerializeField] private GameObject notebook; 

        [Header("Task Objects: Organs")]
        [SerializeField] private GameObject skinReflected;
        [SerializeField] private GameObject breastPlate;
        [SerializeField] private GameObject reflectedPericardium;
        [SerializeField] private GameObject chestHeartRemoved;
        [SerializeField] private GameObject externalHeart;
        [SerializeField] private GameObject initialIncision;

        [Header("Buttons")]
        [SerializeField] private GameObject viewModelsButton;

        [Header("Interactables")]
        [SerializeField] private XRBaseInteractable incision1;
        [SerializeField] private XRBaseInteractable incision2;

        [Header("Directions")]
        [SerializeField] private GameObject preYIncisionDirection;
        [SerializeField] private GameObject yIncisionDirection;
        [SerializeField] private GameObject cavityDirection;
        [SerializeField] private GameObject parallelIncisionDirection;
        [SerializeField] private GameObject breastPlateDirection;
        [SerializeField] private GameObject greatVesselsDirection;
        [SerializeField] private GameObject modelsSelectDirection;
        [SerializeField] private GameObject rulerDirection;
        [SerializeField] private GameObject measureDirection;
        [SerializeField] private GameObject recordLengthDirection;



        private GameObject[] organs;
        private bool instrumentSelected;

        
        public static TaskManager Instance;

        private int currentTaskIndex = -1;

        private void Awake()
        {
            Instance = this;
        }

        //Logic for selecting organs
        private void OnSelectedInitialIncision(SelectEnterEventArgs args)
        {
            TryCompleteTask(-1);
        }
        private void OnSelectedIncision0(SelectEnterEventArgs args)
        {
            TryCompleteTask(0);
        }
        private void OnSelectedHeartInsideChest(SelectEnterEventArgs args)
        {
            TryCompleteTask(4);
        }

        private void OnSelectedBreastPlate(SelectEnterEventArgs args)
        {
            TryCompleteTask(2);
        }

        private void OnSelectedInstrument(SelectEnterEventArgs args)
        {
            if (currentTaskIndex == 3)
            {   instrumentSelected = true;
                rulerDirection.SetActive(false);
                measureDirection.SetActive(true);
            }
            
        }

        private void Record(SelectEnterEventArgs args)
        {
            heartLength.SetActive(true);
            recordLengthDirection.SetActive(false);
            TryCompleteTask(4);
        }


        private void Start()
        {

            //ruler.GetComponent<Outline>().enabled = false;
            
            organs = new GameObject[]
            {
                skinReflected,
                breastPlate,
                reflectedPericardium,
                chestHeartRemoved,
                externalHeart,
                initialIncision
            };
            
            // Listen for selections
            incision1.selectEntered.AddListener(OnBothSelected);
            incision2.selectEntered.AddListener(OnBothSelected);
            initialIncision.GetComponent<XRBaseInteractable>().selectEntered.AddListener(OnSelectedInitialIncision);
            breastPlate.GetComponent<XRBaseInteractable>().selectEntered.AddListener(OnSelectedBreastPlate);
            greatVessels.GetComponent<XRBaseInteractable>().selectEntered.AddListener(OnSelectedHeartInsideChest);
            pericardiumSocket.selectEntered.AddListener(OnPericardiumSocketSelected);
            
            //externalHeart.GetComponent<XRBaseInteractable>().selectEntered.AddListener(OnSelectedHeartAfterRuler);

            // Make organs not yet grabable or scalable.
            foreach (var organ in organs)
            {
                organ.GetComponent<XRGrabInteractable>().trackPosition = false;
                organ.GetComponent<XRGrabInteractable>().trackRotation = false;
                organ.GetComponent<XRGeneralGrabTransformer>().enabled = false;
            }

            //Text can't be moveable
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
                case -1:
                    SetUpTaskNeg1();
                    break;

                case 0:
                    SetUpTask0();
                    break;

                case 1:
                    SetUpTask1();
                    break;

                case 2:
                    SetUpTask2();
                    break;

                case 3:
                    SetUpTask3();
                    break;  

                case 4:
                    SetUpTask4();
                    break;    

                case 5:
                    SetUpTask5();
                    break;   
                
                default:
                    Debug.Log("All tasks complete.");
                    break;
            }
        }
        //Select uncut torso (1)
        private void SetUpTaskNeg1() { 
            Debug.Log("Starting Task -1");
        }

        //Select incision on the uncut torso (1)
        private void SetUpTask0() { 
            preYIncisionDirection.SetActive(false);
            Debug.Log("Starting Task 0");
            incision0.SetActive(true);
            yIncisionDirection.SetActive(true);
        }

        //Select chest to examine (2)
        private void SetUpTask1() 
        {
            Debug.Log("Starting Task 1");
            cavityDirection.SetActive(false);
            initialIncision.SetActive(false);
            incision0.SetActive(false);
            skinReflected.SetActive(true);
            parallelIncisionDirection.SetActive(true);
        }

        //Reflect back skin of thoracic cavity (3)
        private void SetUpTask2() 
        {
            Debug.Log("Starting Task 2");
            parallelIncisionDirection.SetActive(false);
            breastPlateDirection.SetActive(true);
            skinReflected.SetActive(false);
            breastPlate.SetActive(true);
            ruler.GetComponent<XRBaseInteractable>().selectEntered.AddListener(OnSelectedInstrument);
        }

        //Inspect and measure the great vessels (5)
        private void SetUpTask3()
        {
            Debug.Log("Starting Task 3");
            breastPlateDirection.SetActive(false);
            reflectedPericardium.SetActive(true);
            breastPlate.SetActive(false);
            rulerDirection.SetActive(true);
            
        }

        //Record their width
        private void SetUpTask4()
        {
            Debug.Log("Starting Task 4");
            measureDirection.SetActive(false);
            recordLengthDirection.SetActive(true);
            notebook.GetComponent<XRBaseInteractable>().selectEntered.AddListener(Record); 
        }


        //Remove heart and put into weight socket (5)
        private void SetUpTask5()
        {
            Debug.Log("Starting Task 4");
            reflectedPericardium.SetActive(false);
            chestHeartRemoved.SetActive(true);
            externalHeart.SetActive(true);
        }

        // View models 
        private void SetUpTask6()
        {
            initialIncision.GetComponent<XRBaseInteractable>().selectEntered.RemoveAllListeners();
            modelsSelectDirection.SetActive(true);
            viewModelsButton.SetActive(true);

            // Make organs grabable and scalable
            foreach (var organ in organs)
            {
                organ.GetComponent<XRGrabInteractable>().trackPosition = true;
                organ.GetComponent<XRGrabInteractable>().trackRotation = true;
                organ.GetComponent<XRGeneralGrabTransformer>().enabled = true;
            }
        }

        private void OnBothSelected(SelectEnterEventArgs args)
        {
            if (currentTaskIndex != 1)
                return;

            if (incision1.isSelected || incision2.isSelected)
            {
                Debug.Log("Both incisions selected!");
                TryCompleteTask(1);
            }
        }

        private void OnPericardiumSocketSelected(SelectEnterEventArgs args)
        {
            if (args.interactableObject.transform.gameObject == ruler)
            {
                Debug.Log("Ruler entered the pericardium socket.");
                TryCompleteTask(3);
            }
        }
    }
}