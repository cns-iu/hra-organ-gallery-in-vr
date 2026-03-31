using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Transformers;

namespace HRAOrganGallery
{
    public class TaskManager : MonoBehaviour
    {
        [Header("Task Objects: Organs")]
        [SerializeField] private GameObject initialIncision;
        //[SerializeField] private GameObject greatVesselsIncision;
        [SerializeField] private GameObject incision0;

        [Header("Task Objects: Instruments")]
        [SerializeField] private GameObject ruler;
        [SerializeField] private GameObject notebook; 

        [Header("Task Objects: Accessories")]
        [SerializeField] private GameObject skinReflected;
        [SerializeField] private GameObject breastPlate;
        [SerializeField] private GameObject reflectedPericardium;
        [SerializeField] private GameObject chestHeartRemoved;
        [SerializeField] private GameObject externalHeart;

        [Header("Buttons")]
        [SerializeField] private GameObject viewModelsButton;

        [Header("Interactables")]
        [SerializeField] private XRBaseInteractable incision1;
        [SerializeField] private XRBaseInteractable incision2;

        [Header("Directions")]
        [SerializeField] private GameObject yIncisionDirection;
        [SerializeField] private GameObject cavityDirection;
        [SerializeField] private GameObject parallelIncisionDirection;
        [SerializeField] private GameObject breastPlateDirection;
        [SerializeField] private GameObject greatVesselsDirection;
        [SerializeField] private GameObject modelsSelectDirection;
        [SerializeField] private GameObject measureDirection;

        [SerializeField] private GameObject[] organs;

        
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
            TryCompleteTask(3);
        }

        private void OnSelectedBreastPlate(SelectEnterEventArgs args)
        {
            TryCompleteTask(2);
        }

        private void Start()
        {
            
            organs = new GameObject[]
            {
                skinReflected,
                breastPlate,
                reflectedPericardium,
                chestHeartRemoved,
                externalHeart
            };
            
            // Listen for selections
            incision1.selectEntered.AddListener(OnBothSelected);
            incision2.selectEntered.AddListener(OnBothSelected);
            initialIncision.GetComponent<XRBaseInteractable>().selectEntered.AddListener(OnSelectedInitialIncision);
            breastPlate.GetComponent<XRBaseInteractable>().selectEntered.AddListener(OnSelectedBreastPlate);
            reflectedPericardium.GetComponent<XRBaseInteractable>().selectEntered.AddListener(OnSelectedHeartInsideChest);
            //externalHeart.GetComponent<XRBaseInteractable>().selectEntered.AddListener(OnSelectedHeartAfterRuler);

            // Make organs not yet grabable or scalable.
            foreach (var organ in organs)
            {
                organ.GetComponent<XRGrabInteractable>().trackPosition = false;
                organ.GetComponent<XRGrabInteractable>().trackRotation = false;
                organ.GetComponent<XRGeneralGrabTransformer>().enabled = false;
            }
            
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
                    SetupTaskNeg1();
                    break;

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

                case 4:
                    SetupTask4();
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
        private void SetupTaskNeg1() { 
            Debug.Log("Starting Task -1");
        }

        //Select incision on the uncut torso (1)
        private void SetupTask0() { 
            Debug.Log("Starting Task 0");
            incision0.SetActive(true);
            yIncisionDirection.SetActive(true);
        }

        //Select chest to examine (2)
        private void SetupTask1() 
        {
            Debug.Log("Starting Task 1");
            cavityDirection.SetActive(false);
            initialIncision.SetActive(false);
            incision0.SetActive(false);
            skinReflected.SetActive(true);
            parallelIncisionDirection.SetActive(true);
        }

        //Reflect back skin of thoracic cavity (3)
        private void SetupTask2() 
        {
            Debug.Log("Starting Task 2");
            parallelIncisionDirection.SetActive(false);
            breastPlateDirection.SetActive(true);
            skinReflected.SetActive(false);
            breastPlate.SetActive(true);
        }

        //Inspect the great vessels (5)
        private void SetupTask3()
        {
            breastPlateDirection.SetActive(false);
            reflectedPericardium.SetActive(true);
            breastPlate.SetActive(false);
            greatVesselsDirection.SetActive(true);
        }

        //Remove heart (5)
        private void SetupTask4()
        {
            reflectedPericardium.SetActive(false);
            greatVesselsDirection.SetActive(false);
            chestHeartRemoved.SetActive(true);
            externalHeart.SetActive(true);
        }

        // View models 
        private void SetUpTask5()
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

       /* private void OnSelectedHeartAfterRuler(SelectEnterEventArgs args)
        {
            if (currentTaskIndex != 1)
                return;

            if (ruler.selectEntered && externalHeart.isSelected)
            {
                notebook.GetComponent<XRGeneralGrabTransformer>().enabled = true;
                Debug.Log("Heart can be measured."); 
                TryCompleteTask(4);
            }
        }*/
    }
}