using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HRAOrganGallery
{
    public class ElevatorLevelManager : MonoBehaviour
    {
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
