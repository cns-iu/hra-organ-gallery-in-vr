using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.SpatialKeyboard;

namespace HRAOrganGallery
{
    /// <summary>
    /// Listens to a spatial keyboard and raises OnGeneQuery with the submitted, trimmed text. Keeps visualizers independent of the input method.
    /// </summary>
    // Runs Awake before default-order scripts, so Instance is set when subscribers' OnEnable runs
    [DefaultExecutionOrder(-100)]
    public class GeneQueryInput : MonoBehaviour
    {
        [SerializeField] private XRKeyboard xrKeyboard;
        // The public static property that other scripts use to access this instance
        public static GeneQueryInput Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Instance = null;
        }

        private void Awake()
        {
            // Check if an instance already exists
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject); // Maintain rule of one
                return;
            }

            Instance = this;

            // Optional: Keep this object alive across scene loads
            // DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        /// <summary>
        /// Raised with the gene label or Ensembl ID the user submitted
        /// </summary>
        public event Action<string> OnGeneQuery;

        void OnEnable()
        {
            xrKeyboard.onTextSubmitted.AddListener(HandleTextSubmitted);
        }

        void OnDisable()
        {
            xrKeyboard.onTextSubmitted.RemoveListener(HandleTextSubmitted);
        }

        private void HandleTextSubmitted(KeyboardTextEventArgs args)
        {
            string query = args.keyboardText?.Trim();
            if (string.IsNullOrEmpty(query)) return;
            OnGeneQuery?.Invoke(query);
        }
    }
}
