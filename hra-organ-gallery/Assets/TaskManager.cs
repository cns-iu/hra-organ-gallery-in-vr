using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Transformers;
using System.Collections;
using System;

namespace HRAOrganGallery
{
    public class TaskManager : MonoBehaviour
    {
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Instance = null;
        }

        [Header("Task Objects: Accessories")]
        [SerializeField] private GameObject heartLength;
        //[SerializeField] private GameObject superiorLVLength;
        [SerializeField] private GameObject secondLVLength;
        [SerializeField] private GameObject secondRVLength;
        [SerializeField] private GameObject secondIVLength;
        [SerializeField] private GameObject heartWeight;
        [SerializeField] private GameObject incision0;
        [SerializeField] private GameObject heartIncisions;
        [SerializeField] private GameObject greatVessels;
        [SerializeField] private GameObject pericardialSack;
        [SerializeField] private XRSocketInteractor pericardiumSocket;
        [SerializeField] private XRSocketInteractor weightSocket;
        [SerializeField] private XRSocketInteractor tableSocket;
        [SerializeField] private XRSocketInteractor lvSecondSocket;
        [SerializeField] private XRSocketInteractor rvSecondSocket;
        [SerializeField] private XRSocketInteractor ivSecondSocket;
        [SerializeField] private Animator weightAnimator;
        [SerializeField] private AnimationClip weightClip;

        [Header("Task Objects: Instruments")]
        [SerializeField] private GameObject ruler;
        [SerializeField] private GameObject notebook; 
        [SerializeField] private GameObject weightHands;
        [SerializeField] private GameObject scalpel;
        [SerializeField] private GameObject tableShadow;
        [SerializeField] Transform xrCamera;

        [Header("Task Objects: Organs")]
        [SerializeField] private GameObject skinReflected;
        [SerializeField] private GameObject breastPlate;
        [SerializeField] private GameObject reflectedPericardium;
        [SerializeField] private GameObject chestHeartRemoved;
        [SerializeField] private GameObject externalHeart;
        [SerializeField] private GameObject initialIncision;
        [SerializeField] private GameObject internalHeart;
        [SerializeField] private GameObject incisionUpperChamber;
        [SerializeField] private GameObject secondCS;
        [SerializeField] private GameObject superiorCS;
        [SerializeField] private GameObject heartNoCS;
        [Header("Buttons")]
        [SerializeField] private GameObject viewModelsButton;
        //[SerializeField] private GameObject backButton;
        [SerializeField] private ResetOrgans resetOrganPositionsButton;

        [Header("Interactables")]
        [SerializeField] private XRBaseInteractable incision1;
        [SerializeField] private XRBaseInteractable incision2;
        //[SerializeField] private GameObject sacCollider;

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
        [SerializeField] private GameObject weighHeartDirection;
        [SerializeField] private GameObject recordWeightDirection;
        [SerializeField] private GameObject dragHeartDirection;
        [SerializeField] private GameObject revealHeartIncisionsDirection;
        [SerializeField] private GameObject inciseHeartDirection;
        [SerializeField] private GameObject measure2ndDirection;
        [SerializeField] private GameObject measure2ndRVDirection;
        [SerializeField] private GameObject measure2ndIVDirection;
        //[SerializeField] private GameObject measureSuperiorDirection;
        [SerializeField] private GameObject recordLVDirection;
        [SerializeField] private GameObject recordRVDirection;
        [SerializeField] private GameObject recordIVDirection;
        [SerializeField] private GameObject clickUpperChamberDirection;
        [SerializeField] private GameObject inciseUpperChamberDirection;
        [SerializeField] private GameObject viewNotebookDirection;
        [SerializeField] private GameObject screenshotHint;
        [Header("Booleans")]
        private bool rvMeasured;
        private bool ivMeasured;
        private bool lvMeasured;
        private bool exploreMode;
        private GameObject[] organs;
        private bool instrumentSelected;

        // Positions ruler and notebook
        private Vector3 rulerStartPos;
        private Quaternion rulerStartRot;
        private Vector3 rulerStartScale;

        private Vector3 notebookStartPos;
        private Quaternion notebookStartRot;
        private Vector3 notebookStartScale;
        
        public static TaskManager Instance;

        private int currentTaskIndex = -1;

        private void Awake()
        {
            Instance = this;
            ivMeasured = false;
            rvMeasured = false;
            exploreMode = false;
        }

        //Logic for selecting organs
        private void OnSelectedInitialIncision(SelectEnterEventArgs args)
        {
            if (exploreMode) return;
            TryCompleteTask(-1);
        }

        private void OnSelectedUpperHeart(SelectEnterEventArgs args)
        {
            if (exploreMode) return;
            incisionUpperChamber.SetActive(true);
            clickUpperChamberDirection.SetActive(false);
            inciseUpperChamberDirection.SetActive(true);
        }

        private void OnSelectedIncisionUpperHeart(SelectEnterEventArgs args)
        {
           if (exploreMode) return;
           inciseUpperChamberDirection.SetActive(false);

           incisionUpperChamber.SetActive(false);
           heartNoCS.SetActive(false);
           internalHeart.SetActive(true);
           TryCompleteTask(12);
        }

        private void OnSelectedIncision0(SelectEnterEventArgs args)
        {
            if (exploreMode) return;
            TryCompleteTask(0);
        }
        private void OnSelectedHeartInsideChest(SelectEnterEventArgs args)
        {
            if (exploreMode) return;
            TryCompleteTask(4);
        }

        private void OnPericardialSackSelected(SelectEnterEventArgs args)
        {
            if (exploreMode) return;
            TryCompleteTask(2);
        }

        /*private void OnBreastPlateSelected(SelectEnterEventArgs args)
        {
            StartCoroutine(CompleteTask2AfterDelay());
        }*/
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
            switch (currentTaskIndex)
            {
                case 4:
                    heartLength.SetActive(true);
                    recordLengthDirection.SetActive(false);
                    TryCompleteTask(4);
                    break;

                case 6:
                    heartWeight.SetActive(true);
                    recordWeightDirection.SetActive(false);
                    TryCompleteTask(6);
                    break;

                case 9:
                if(lvMeasured) {
                    secondLVLength.SetActive(true);
                    recordLVDirection.SetActive(false);
                    TryCompleteTask(9);
                }
                    return; 
                case 10:
                if (rvMeasured) {
                    secondRVLength.SetActive(true);
                    recordRVDirection.SetActive(false);
                    TryCompleteTask(10);
                }
                    return;

                case 11:
                if(ivMeasured) {
                    secondIVLength.SetActive(true);
                    recordIVDirection.SetActive(false);
                    heartNoCS.GetComponent<XRBaseInteractable>().selectEntered.AddListener(OnSelectedUpperHeart);
                    TryCompleteTask(11);
                }
                    return;

                case 13:
                    Transform cam = xrCamera;
                    Vector3 pos = cam.position + cam.forward * 0.5f;
                    pos.y = cam.position.y - 0.1f;
                    notebook.transform.position = pos;
                    Quaternion offset = Quaternion.Euler(90f, 180f, 0f);
                    notebook.transform.rotation = cam.rotation * offset;
                    return;
                default:
                    break;
            }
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
                //externalHeart,
                initialIncision,
                internalHeart,
                secondCS,
                superiorCS,
                heartNoCS
            };

            // Save initial ruler transform
            rulerStartPos = ruler.transform.position;
            rulerStartRot = ruler.transform.rotation;
            rulerStartScale = ruler.transform.localScale;

            // Save initial notebook transform
            notebookStartPos = notebook.transform.position;
            notebookStartRot = notebook.transform.rotation;
            notebookStartScale = notebook.transform.localScale;

            
            foreach (var organ in organs)
            {
                //if (organ != externalHeart) { // Need to be able to move externalHeart
                    organ.GetComponent<XRGrabInteractable>().trackPosition = exploreMode;
                    organ.GetComponent<XRGrabInteractable>().trackRotation = exploreMode;
                //}
                organ.GetComponent<XRGeneralGrabTransformer>().enabled = exploreMode;
            }
            
            // Listen for selections
            incision1.selectEntered.AddListener(OnBothSelected);
            //sacCollider.GetComponent<XRBaseInteractable>().selectEntered.AddListener(OnSackSelected);
            incision2.selectEntered.AddListener(OnBothSelected);
            initialIncision.GetComponent<XRBaseInteractable>().selectEntered.AddListener(OnSelectedInitialIncision);
            pericardialSack.GetComponent<XRSimpleInteractable>().selectEntered.AddListener(OnPericardialSackSelected);
            greatVessels.GetComponent<XRBaseInteractable>().selectEntered.AddListener(OnSelectedHeartInsideChest);
            pericardiumSocket.selectEntered.AddListener(OnPericardiumSocketSelected);
            weightSocket.selectEntered.AddListener(OnWeightSocketSelected);
            weightSocket.selectExited.AddListener(OnWeightSocketExited);
            tableSocket.selectEntered.AddListener(OnTableSocketSelected);
            //superiorSocket.selectEntered.AddListener(OnSelectedSuperiorSocket);
            lvSecondSocket.selectEntered.AddListener(OnSelectedLVSocket);
            notebook.GetComponent<XRBaseInteractable>().selectEntered.AddListener(Record);
            rvSecondSocket.selectEntered.AddListener(OnSelectedRVSocket);
            ivSecondSocket.selectEntered.AddListener(OnSelectedIVSocket);
            incisionUpperChamber.GetComponent<XRBaseInteractable>().selectEntered.AddListener(OnSelectedIncisionUpperHeart);
            //scalpel.GetComponent<XRBaseInteractable>().selectEntered.AddListener(scalpelPickedUp);
            //externalHeart.GetComponent<XRBaseInteractable>().selectEntered.AddListener(OnSelectedHeartAfterRuler);

            

            //Text can't be moveable
            StartTask(currentTaskIndex);
        }

        public void ToggleExploreMode()
        {
            exploreMode = !exploreMode;

            foreach (var organ in organs)
            {
                if (organ != externalHeart) { // Need to be able to move externalHeart
                    organ.GetComponent<XRGrabInteractable>().trackPosition = exploreMode;
                    organ.GetComponent<XRGrabInteractable>().trackRotation = exploreMode;
                }
                organ.GetComponent<XRGeneralGrabTransformer>().enabled = exploreMode;
            }

            if (exploreMode)
            {
                // Enter explore mode
                ResetDirections(); // hide instructions
            }
            else
            {
                // Exit explore mode
                resetOrganPositionsButton.ResetOrganPositions(); 
                StartTask(currentTaskIndex); // restore current step UI
            }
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
            if (exploreMode) return;

            ResetDirections();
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
                
                case 6:
                    SetUpTask6();
                    break;   

                case 7:
                    SetUpTask7();
                    break; 
                case 8:
                    SetUpTask8();
                    break; 
                case 9:
                    SetUpTask9();
                    break; 
                case 10:
                    SetUpTask10();
                    break;
                case 11:
                    SetUpTask11();
                    break;          
                case 12:
                    SetUpTask12();
                    break; 
                case 13:
                    SetUpTask13();
                    break;     
                default:
                    Debug.Log("All tasks complete.");
                    break;
            }
        }
        //Select uncut torso (1)
        private void SetUpTaskNeg1() { 
            Debug.Log("Starting Task -1");
            preYIncisionDirection.SetActive(true);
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
            //backButton.SetActive(true);
        }

        //Record their width
        private void SetUpTask4()
        {
            Debug.Log("Starting Task 4");
            measureDirection.SetActive(false);
            recordLengthDirection.SetActive(true);
        }


        //Remove heart and put into weight socket (5)
        private void SetUpTask5()
        {
            //Reset ruler
            /*ruler.transform.localPosition = new Vector3(-4.63000011f,0.177000001f,-7.94199991f);
            ruler.transform.localRotation = Quaternion.Euler(270f, 1.35394907f, 0f);
            ruler.transform.localScale = Vector3.one * 0.006473984f;*/

            Debug.Log("Starting Task 5");
            recordLengthDirection.SetActive(false);
            weighHeartDirection.SetActive(true);
            reflectedPericardium.SetActive(false);
            chestHeartRemoved.SetActive(true);
            externalHeart.SetActive(true);
        }

        //Record heart weight
        private void SetUpTask6()
        {
             Debug.Log("Starting Task 6");
             weighHeartDirection.SetActive(false);
             recordWeightDirection.SetActive(true);
        }
        
        private void SetUpTask7()
        {
            Debug.Log("Starting Task 7");
            recordWeightDirection.SetActive(false);
            dragHeartDirection.SetActive(true);
            tableShadow.SetActive(true);
            tableSocket.GetComponent<XRSocketInteractor>().enabled = true;
            
        }

        // View models 
        private void SetUpTask8()
        {
            Debug.Log("Starting Task 8");
            dragHeartDirection.SetActive(false);
            revealHeartIncisionsDirection.SetActive(true);
        }

        private void SetUpTask9()
        {
            Debug.Log("Starting Task 9");
            heartIncisions.SetActive(false);
            lvSecondSocket.enabled = true;
            externalHeart.SetActive(false);
            superiorCS.SetActive(true);
            secondCS.SetActive(true);
            heartNoCS.SetActive(true);
            inciseHeartDirection.SetActive(false);
            measure2ndDirection.SetActive(true);
        }
        private void SetUpTask10()
        {
            Debug.Log("Starting Task 10");
            lvSecondSocket.enabled = false;
            rvSecondSocket.enabled = true;
            measure2ndRVDirection.SetActive(true);
        }    
        private void SetUpTask11()
        {
            Debug.Log("Starting Task 11");
            rvSecondSocket.enabled = false;
            ivSecondSocket.enabled = true;
            measure2ndIVDirection.SetActive(true);
        } 

        //Make incision on upper chamber of heart.
        private void SetUpTask12()
        {
            Debug.Log("Starting Task 12");
            clickUpperChamberDirection.SetActive(true);

        }

        private void SetUpTask13()
        {
            Debug.Log("Starting Task 13");
            viewNotebookDirection.SetActive(true);
            screenshotHint.SetActive(true);
        }
        private void SetUpTask14()
        {
            Debug.Log("Starting Task 12");
            //backButton.SetActive(false);
            //initialIncision.GetComponent<XRBaseInteractable>().selectEntered.RemoveAllListeners();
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

        private void OnHeartSelected(SelectEnterEventArgs args)
        {
            if (exploreMode) return;

            if (currentTaskIndex != 8)
                return;

            if (args.interactorObject is not XRRayInteractor)
                return;

            Debug.Log("Heart was selected for incisions.");
            heartIncisions.SetActive(true);
            inciseHeartDirection.SetActive(true);
            revealHeartIncisionsDirection.SetActive(false);
            tableSocket.GetComponentInChildren<XRSocketInteractor>().enabled = false;
        }

        //Skip button
        public void SkipTask()
        {
            if (exploreMode) return;

            Debug.Log($"Skipping task {currentTaskIndex}");

            switch (currentTaskIndex)
            {
                case 3:
                    instrumentSelected = true;
                    break;

                case 4:
                    heartLength.SetActive(true);
                    break;

                case 9:
                    secondLVLength.SetActive(true);
                    break;

                case 6:
                    heartWeight.SetActive(true);
                    break;

                case 10:
                    secondRVLength.SetActive(true);
                    break;

                case 11:
                    secondIVLength.SetActive(true);
                    heartNoCS.GetComponent<XRBaseInteractable>().selectEntered.AddListener(OnSelectedUpperHeart);
                    break;

                case 12:
                    incisionUpperChamber.SetActive(false);
                    internalHeart.SetActive(true);
                    heartNoCS.SetActive(false);
                    break;
                case 13:
                    Transform cam = xrCamera;
                    Vector3 pos = cam.position + cam.forward * 0.5f;
                    pos.y = cam.position.y - 0.1f;
                    notebook.transform.position = pos;
                    Quaternion offset = Quaternion.Euler(90f, 180f, 0f);
                    notebook.transform.rotation = cam.rotation * offset;
                    break;
            }

            currentTaskIndex++;
            StartTask(currentTaskIndex);
        }

       //Reset all steps button

        //Examine organs
        private void OnBothSelected(SelectEnterEventArgs args)
        {
            if (exploreMode) return;

            if (currentTaskIndex != 1)
                return;

            if (incision1.isSelected && incision2.isSelected) 
            {
                Debug.Log("Both incisions selected!");
                TryCompleteTask(1);
            }
        }

        private void OnTableSocketSelected(SelectEnterEventArgs args)
        {
            if (exploreMode) return;
            
            if (args.interactableObject.transform.gameObject == externalHeart)
            {
                Debug.Log("Heart entered the table socket.");
                tableShadow.SetActive(false);
                externalHeart.GetComponent<XRBaseInteractable>().selectEntered.AddListener(OnHeartSelected);
                TryCompleteTask(7);
            }
        }

        private void OnPericardiumSocketSelected(SelectEnterEventArgs args)
        {
            if (exploreMode) return;

            if (args.interactableObject.transform.gameObject == ruler)
            {
                Debug.Log("Ruler entered the pericardium socket.");
                TryCompleteTask(3);
            }
        }

        private void OnSelectedLVSocket(SelectEnterEventArgs args)
        {
            if (exploreMode) return;

            if (args.interactableObject.transform.gameObject == ruler)
            {
                Debug.Log("LV socket measured.");
                measure2ndDirection.SetActive(false);
                recordLVDirection.SetActive(true);
                lvMeasured = true;
            }
        }

        private void OnSelectedRVSocket(SelectEnterEventArgs args)
        {
            if (exploreMode) return;

            if (args.interactableObject.transform.gameObject == ruler)
            {
                Debug.Log("RV socket measured.");
                measure2ndRVDirection.SetActive(false);
                recordRVDirection.SetActive(true);
                rvMeasured = true;
            }
        }

        private void OnSelectedIVSocket(SelectEnterEventArgs args)
        {   
            if (exploreMode) return;

            if (args.interactableObject.transform.gameObject == ruler)
            {
                Debug.Log("IV socket measured.");
                measure2ndIVDirection.SetActive(false);
                recordIVDirection.SetActive(true);
                ivMeasured = true;
            }
        }

        /*private void OnSelectedUpperIncision(SelectEnterEventArgs args)
        {
            Debug.Log("Upper incision clicked.");
            internalHeart.SetActive(true);
            inciseUpperChamberDirection.SetActive(false);
            viewNotebookDirection.SetActive(true);
        }*/



        /* private void OnSelectedSuperiorSocket(SelectEnterEventArgs args)
        {
            if (args.interactableObject.transform.gameObject == ruler)
            {
                Debug.Log("Superior CS measured.");
                measureSuperiorDirection.SetActive(false);
                recordLVDirection.SetActive(true);
            }
        } */

        private void OnWeightSocketSelected(SelectEnterEventArgs args)
        {
            if (exploreMode) return;

            if (args.interactableObject.transform.gameObject == externalHeart)
            {
                Debug.Log("Heart entered the weight socket.");
                weightAnimator.SetTrigger("Play");
                weightAnimator.SetTrigger("Stop");
                TryCompleteTask(5);
            }
        }

        private void OnWeightSocketExited(SelectExitEventArgs args)
        {
            if (exploreMode) return;

            Debug.Log("Heart removed from the weight socket.");
            weightAnimator.SetTrigger("Remove");
        }

        /*public void RestartCurrentTask()
        {
            //ResetAllObjects();
            StartTask(currentTaskIndex);
        }*/

        public void RestartCurrentTask()
        {
            if (exploreMode) return;

            resetOrganPositionsButton.ResetOrganPositions();
            ResetObjectPositions();
            //ResetDirections();

            StartTask(currentTaskIndex);
        }

        public void ResetEverything()
        {
            if (exploreMode) return;
            
            resetOrganPositionsButton.ResetOrganPositions();
            ResetObjectPositions();
            ResetDirections();
            //Reset organs
            foreach (var organ in organs)
            {
                organ.SetActive(false);
            }

            initialIncision.SetActive(true);
            incision0.SetActive(false);

            currentTaskIndex = -1;
            //Awake functions
            ivMeasured = false;
            rvMeasured = false;
            exploreMode = false;
            //Remove listeners
            ruler.GetComponent<XRBaseInteractable>().selectEntered.AddListener(OnSelectedInstrument);
            StartTask(currentTaskIndex);
        }

        private void ResetObjectPositions()
        {
            // Reset ruler
            ruler.transform.position = rulerStartPos;
            ruler.transform.rotation = rulerStartRot;
            ruler.transform.localScale = rulerStartScale;

            // Reset notebook
            notebook.transform.position = notebookStartPos;
            notebook.transform.rotation = notebookStartRot;
            notebook.transform.localScale = notebookStartScale;
        }

        private void ResetDirections()
        {
            preYIncisionDirection.SetActive(false);
            yIncisionDirection.SetActive(false);
            cavityDirection.SetActive(false);
            parallelIncisionDirection.SetActive(false);
            breastPlateDirection.SetActive(false);
            greatVesselsDirection.SetActive(false);
            modelsSelectDirection.SetActive(false);
            rulerDirection.SetActive(false);
            measureDirection.SetActive(false);
            recordLengthDirection.SetActive(false);
            weighHeartDirection.SetActive(false);
            recordWeightDirection.SetActive(false);
            dragHeartDirection.SetActive(false);
            revealHeartIncisionsDirection.SetActive(false);
            inciseHeartDirection.SetActive(false);
            measure2ndDirection.SetActive(false);
            measure2ndRVDirection.SetActive(false);
            measure2ndIVDirection.SetActive(false);
            recordLVDirection.SetActive(false);
            recordRVDirection.SetActive(false);
            recordIVDirection.SetActive(false);
            clickUpperChamberDirection.SetActive(false);
            inciseUpperChamberDirection.SetActive(false);
            viewNotebookDirection.SetActive(false);
        }
    }
}