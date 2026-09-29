using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HRAOrganGallery
{
    public class BarManager : MonoBehaviour
    {
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Instance = null;
        }

        [SerializeField]
        public GameObject organCylinder;
        [SerializeField]
        public GameObject scaleBar;
        [SerializeField]
        public Transform duplicateScaleBarPos;
        [SerializeField]
        public Transform duplicateScaleBarParent;
        [SerializeField]
        public GameObject scaleBarPrefab;
        public static BarManager Instance;

        // Start is called before the first frame update
        void Start()
        {
        
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
            }
            else
            {
                Instance = this;
            }
        }

        // Update is called once per frame
        void Update()
        {
            
        }
    }
}
