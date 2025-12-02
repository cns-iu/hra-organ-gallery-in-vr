using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SimpleHoverPreview : MonoBehaviour
{
    public GameObject cubeProxyPrefab; // assign HoverCube.prefab
    private GameObject proxyInstance;

    void Start()
    {
        XRGrabInteractable grab = GetComponent<XRGrabInteractable>();
        if (!grab) return;

        // Build proxy cube scaled to object bounds
        Bounds bounds = CalculateBounds();

        proxyInstance = Instantiate(cubeProxyPrefab);
        proxyInstance.transform.localScale = bounds.size;
        proxyInstance.SetActive(false);

        // Register custom preview model
        grab.hoverEntered.AddListener((args) =>
        {
            var socket = args.interactorObject as XRSocketInteractor;
            if (socket != null)
                proxyInstance.SetActive(true);
        });

        grab.hoverExited.AddListener((args) =>
        {
            proxyInstance.SetActive(false);
        });
    }

    private Bounds CalculateBounds()
    {
        var renderers = GetComponentsInChildren<Renderer>();
        Bounds b = new Bounds(transform.position, Vector3.zero);
        foreach (Renderer r in renderers)
            b.Encapsulate(r.bounds);

        return b;
    }
}
