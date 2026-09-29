#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;

namespace HRAOrganGallery
{
    /// <summary>
    /// Editor-only workaround so the XR Device Simulator also appears when Enter Play Mode Options disable domain reload.
    /// XRI's <see cref="XRDeviceSimulatorLoader"/> instantiates the simulator prefab from a static constructor, which only runs
    /// once per domain, so without a domain reload the simulator is missing from the second play session on.
    /// This mirrors that loader, honoring the same XRI project settings (Project Settings > XR Plug-in Management > XR Interaction Toolkit).
    /// </summary>
    public static class XRDeviceSimulatorPlayModeLoader
    {
        const string k_SettingsResourceName = "XRDeviceSimulatorSettings";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void InstantiateSimulatorIfMissing()
        {
            if (XRDeviceSimulator.instance != null)
                return;

            // XRDeviceSimulatorSettings is internal to XRI, so read its serialized fields instead.
            var settings = Resources.Load<ScriptableObject>(k_SettingsResourceName);
            if (settings == null)
                return;

            var serializedSettings = new SerializedObject(settings);
            var instantiate = serializedSettings.FindProperty("m_AutomaticallyInstantiateSimulatorPrefab");
            var prefabProperty = serializedSettings.FindProperty("m_SimulatorPrefab");
            if (instantiate == null || !instantiate.boolValue || prefabProperty == null)
                return;

            var simulatorPrefab = prefabProperty.objectReferenceValue as GameObject;
            if (simulatorPrefab == null)
                return;

            var simulatorInstance = Object.Instantiate(simulatorPrefab);
            simulatorInstance.name = simulatorPrefab.name;
            Object.DontDestroyOnLoad(simulatorInstance);
        }
    }
}
#endif
