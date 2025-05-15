using Assets.Scripts.Data;
using Assets.Scripts.Shared;
using HRAOrganGallery.Assets.Scripts.Scene;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using System;
using Unity.VisualScripting;
using UnityEngine.Assertions.Must;

namespace HRAOrganGallery
{
    public class OrganCaller : MonoBehaviour
    {
        //singleton implementation
        public static OrganCaller Instance;

        //event once organ is picked and placed
        public static event Action<OrganData> OnOrganPicked;

        //a series of properties to expose private variables to the keyboard buttons
        public Sex RequestedSex { get { return _requestedSex; } private set { } }
        public Laterality RequestedLaterality { get { return _requestedLaterality; } private set { } }
        public string RequestedOrgan { get { return _requestedOrgan; } private set { } }

        public List<string> FemaleOnlyOrgans { get { return _femaleOnly; } private set { } }
        public List<string> MaleOnlyOrgans { get { return _maleOnly; } private set { } }
        public List<string> TwoSidedOrgans { get { return _twoSidedOrgans; } private set { } }

        [Header("3D Objects")]
        [SerializeField] private GameObject pre_TissueBlock;

        [SerializeField] public Transform CurrentOrgan { get; set; }
        [field: SerializeField] public List<Transform> TissueBlocks { get; set; }

        [SerializeField] private Transform _platform;
        [SerializeField] private Transform _defaultLocation;
        [SerializeField] private List<GameObject> _organsLowRes;
        [SerializeField] private float _organOpacity;
        [SerializeField] private Transform _parentOrgansHighRes;
        [SerializeField] private Transform _grabber;
        [SerializeField] private Vector3 _grabberDefaultPosition;
        [SerializeField] private Quaternion _grabberDefaultRotation;
        [SerializeField] private Vector3 _grabberDefaultScale;
        [SerializeField] private float _grabberResetTime = 2f;

        [Header("Data")]
        [SerializeField] private List<SONodeArrayFromAPI> ListHighResOrganNodeArrayAssets;
        [SerializeField] private SONodeArrayFromAPI highResOrganAsset;
        [SerializeField] private NodeArray _highResOrganNodeArray;
        [SerializeField] private string _requestedOrgan = null;
        [SerializeField] private Sex _requestedSex = Sex.Male;
        [SerializeField] private Laterality _requestedLaterality = Laterality.Left;
        [SerializeField] private List<string> _possibleOrgans;
        [field: SerializeField] public int NumberOfTissueBlocksInSelected { get; private set; }

        [Header("Sex-exclusive Organs")]
        [SerializeField] private List<string> _femaleOnly;
        [SerializeField] private List<string> _maleOnly;

        [Header("Two-sided Organs")]
        [SerializeField] private List<string> _twoSidedOrgans;


        private void Awake()
        {
            //implement singleton instance
            if (Instance != null && Instance != this)
            {
                Destroy(this);
            }
            else
            {
                Instance = this;
            }

            //get default position and rotation for grab ring
            GetGrabRingDefault();

            //initialize TissueBlocks property
            TissueBlocks = new List<Transform>();

            //subscribe to all keyboard buttons
            OrganCallButton.OnClick += (possibleOrgans) =>
            {
                _possibleOrgans = possibleOrgans; PickOrgan();
            };

            SexCallButton.OnClick += (sex) =>
            {
                _requestedSex = sex;
                //EnableDisableButtons(sex.ToString().ToLower()); 
                PickOrgan();
            };

            LaterialityCallButton.OnClick += (laterality) =>
            {
                _requestedLaterality = laterality; PickOrgan();
            };

            //reset organ when reset button is clicked
            AfterInteractResetOrgan.OnOrganResetClicked += () =>
            {
                //SetGrabRingDefault(); 
                //StartCoroutine(SmoothResetGrabber());
            };

            //get low res organs from SceneSetup
            _organsLowRes = SceneSetup.Instance.OrgansLowRes;
        }

        private string DetermineByLateriality(List<string> iris)
        {
            if (iris.Count == 0) return iris[0];
            else
            {
                if (_requestedLaterality == Laterality.Left)
                {
                    return iris[0];
                }
                else
                {
                    return iris[1];
                }
            }
        }

        //currently unused
        private void EnableDisableButtons(string currentSex)
        {
            //loop through low res organs and enable only the ones whose sex is selected
            for (int i = 0; i < _organsLowRes.Count; i++)
            {
                GameObject _currentOrgan = _organsLowRes[i];
                OrganData data = _currentOrgan.GetComponent<OrganData>();
                _currentOrgan.gameObject.SetActive(data.Sex.ToLower() == currentSex);
            }
        }

        void RemoveCurrentOrgan()
        {
            if (CurrentOrgan != null)
            {
                CurrentOrgan.transform.position = CurrentOrgan.GetComponent<OrganData>().DefaultPosition;
                CurrentOrgan.transform.parent = _parentOrgansHighRes;
                //enable the organ
                CurrentOrgan.gameObject.SetActive(false);
            }
        }


        private IEnumerator SmoothResetGrabber()
        {
            Vector3 grabberStartPosition = _grabber.position;
            Quaternion grabberStartRotation = _grabber.rotation;
            Vector3 grabberStartScale = _grabber.localScale;

            float elapsedTime = 0f;

            while (elapsedTime < _grabberResetTime)
            {
                float t = elapsedTime / _grabberResetTime;
                _grabber.position = Vector3.Slerp(grabberStartPosition, _grabberDefaultPosition, t);
                _grabber.rotation = Quaternion.Slerp(grabberStartRotation, _grabberDefaultRotation, t);
                _grabber.localScale = Vector3.Slerp(grabberStartScale, _grabberDefaultScale, t);

                elapsedTime += Time.deltaTime;
                yield return null;
            }
        }

        private void GetGrabRingDefault()
        {
            _grabberDefaultPosition = _grabber.position;
            _grabberDefaultRotation = _grabber.rotation;
            _grabberDefaultScale = _grabber.localScale;
        }

        private void SetGrabRingDefault()
        {
            _grabber.position = _grabberDefaultPosition;
            _grabber.rotation = _grabberDefaultRotation;
            _grabber.localScale = _grabberDefaultScale;
        }

        public bool IsMatchingNode(SONodeArrayFromAPI array, string organ, string sex)
        {
            if (array == null || array.nodes == null || array.nodes.Length == 0)
            {
                Debug.LogWarning("SONodeArrayFromAPI or nodes list is null or empty.");
                return false;
            }

            string nodeOrgan = array.nodes[0].representation_of?.Trim().ToLower();
            string nodeSex = array.nodes[0].sex?.Trim().ToLower();
            string targetOrgan = organ?.Trim().ToLower();
            string targetSex = sex?.Trim().ToLower();

            bool result = nodeOrgan == targetOrgan && nodeSex == targetSex;

            return result;
        }


        private void PickOrgan()
        {
            //remove the current organ and unchild it from the ring
            RemoveCurrentOrgan();

            //reset ring
            SetGrabRingDefault();

            //determine the new one based on user input
            _requestedOrgan = DetermineByLateriality(_possibleOrgans);
            if (_femaleOnly.Contains(_requestedOrgan)) { _requestedSex = Sex.Female; }
            if (_maleOnly.Contains(_requestedOrgan)) { _requestedSex = Sex.Male; }

            //preparing the API call
            // _highResOrganNodeArray = await HighResOrganLoader.Instance.ShareData(_requestedOrgan, _requestedSex.ToString().ToLower());

            // find the right local asset from the list of local assets
            highResOrganAsset = ListHighResOrganNodeArrayAssets.Where(
                a =>
                    {
                        if (a == null || a.nodes == null || a.nodes.Length == 0)
                        {
                            Debug.LogWarning("SONodeArrayFromAPI or nodes list is null or empty.");
                            return false;
                        }

                        string nodeOrgan = a.nodes[0].representation_of?.Trim().ToLower();
                        string nodeSex = a.nodes[0].sex?.Trim().ToLower();
                        string targetOrgan = _requestedOrgan?.Trim().ToLower();
                        string targetSex = _requestedSex.ToString()?.Trim().ToLower();

                        return nodeOrgan == targetOrgan && nodeSex == targetSex;
                    }
                ).First();

            //use local asset instead
            _highResOrganNodeArray.nodes = highResOrganAsset.nodes;

            //set flags
            bool isOrgan, isSex = false;


            foreach (var organ in SceneSetup.Instance.OrgansHighRes)
            {
                foreach (var node in _highResOrganNodeArray.nodes)
                {

                    isOrgan = organ.GetComponent<OrganData>().RepresentationOf == node.representation_of;
                    isSex = organ.GetComponent<OrganData>().Sex.ToLower() == _requestedSex.ToString().ToLower();

                    //fetch the right organ
                    if (isOrgan && isSex)
                    {

                        //enable the organ
                        organ.gameObject.SetActive(true);

                        //uncomment if set here
                        Utils.SetOrganOpacity(organ, _organOpacity);

                        CreateTissueBlocks(_highResOrganNodeArray, organ.transform);

                        organ.transform.position = _platform.position;

                        CurrentOrgan = organ.transform;

                        //child organ to ring
                        CurrentOrgan.transform.parent = _grabber;
                    }
                }
            }

            //set _numTissueBlocks
            NumberOfTissueBlocksInSelected = _highResOrganNodeArray.nodes.Length - 1;

            //raise event
            OnOrganPicked.Invoke(CurrentOrgan.GetComponent<OrganData>());
        }

        private void CreateTissueBlocks(NodeArray nodeArray, Transform organ)
        {
            //clear TissueBlocks
            TissueBlocks.Clear();

            for (int i = 0; i < nodeArray.nodes.Length; i++)
            {
                Node current = nodeArray.nodes[i];
                if (!string.IsNullOrEmpty(current.tooltip)) continue; //guard clause to not create a tissue block for the reference organ

                Matrix4x4 reflected = Utils.ReflectZ() * MatrixExtensions.BuildMatrix(current.transformMatrix);
                GameObject block = Instantiate(
                    pre_TissueBlock,
                    reflected.GetPosition(),
                    reflected.rotation
           );

                block.transform.localScale = reflected.lossyScale * 2f;

                //apply transformMatrix from scene asset
                Matrix4x4 adjusted = Utils.ReflectZ() * MatrixExtensions.BuildMatrix(SceneSetup.Instance.sceneAsset.nodes.ToList().Where(
                        n => n.entityId == current.entityId
                    ).First().transformMatrix);

                block.transform.SetPositionAndRotation(adjusted.GetPosition(), adjusted.rotation);

                block.AddComponent<TissueBlockData>().Init(nodeArray.nodes[i], nodeArray.nodes[0].reference_organ); //add ref organ name also
                block.transform.parent = organ;
                TissueBlocks.Add(block.transform);
            }
        }
    }
}
