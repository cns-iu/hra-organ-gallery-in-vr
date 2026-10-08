using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HRAOrganGallery
{
    public class ElevatorLevelManager : MonoBehaviour
    {
        // Enter Play Mode Options (domain reload disabled): statics survive between play sessions, so clear them here.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Instance = null;
        }

        public static ElevatorLevelManager Instance;

        public SOLevelList LevelList => _levelList;

        [SerializeField]
        private SOLevelList _levelList;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
        }

        public SOLevelIndex GetCurrentLevelSO()
        {
            return _levelList.levels
                .Where(l => SceneManager.GetActiveScene().name == l.levelName)
                .FirstOrDefault();
        }
    }
}
