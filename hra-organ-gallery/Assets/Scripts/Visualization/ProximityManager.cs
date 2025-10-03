using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ProximityManager : MonoBehaviour
{
    [Tooltip("Distance at which children become visible.")]
    public float activationDistance = 1f;

    [Tooltip("How often to check proximity (seconds).")]
    public float checkInterval = 0.65f;

    [Tooltip("How many children to check per interval step (batching).")]
    public int batchSize = 500;

    private Transform player;
    private List<ProximityChild> children = new List<ProximityChild>();

    private int currentIndex = 0;

    void Start()
    {
        player = Camera.main != null ? Camera.main.transform : null;
        if (player == null)
        {
            Debug.LogError("No Main Camera found! Tag your camera 'MainCamera'.");
            return;
        }

        // Cache children
        foreach (Transform child in transform)
        {
            MeshRenderer[] renderers = child.GetComponentsInChildren<MeshRenderer>(true);
            if (renderers.Length > 0)
            {
                var pc = new ProximityChild(child, renderers);
                children.Add(pc);

                // hide at start
                foreach (var r in renderers) r.enabled = false;
            }
        }

        // Start interval checker
        StartCoroutine(CheckProximityLoop());
    }

    private IEnumerator CheckProximityLoop()
    {
        float activationSqr = activationDistance * activationDistance;

        while (true)
        {
            int count = Mathf.Min(batchSize, children.Count - currentIndex);

            for (int i = 0; i < count; i++)
            {
                var child = children[currentIndex];
                float sqrDist = (player.position - child.Transform.position).sqrMagnitude;

                if (sqrDist <= activationSqr && !child.IsVisible)
                {
                    child.SetVisible(true);
                }
                else if (sqrDist > activationSqr && child.IsVisible)
                {
                    child.SetVisible(false);
                }

                currentIndex++;
            }

            if (currentIndex >= children.Count)
                currentIndex = 0; // loop back

            yield return new WaitForSeconds(checkInterval / (children.Count / (float)batchSize));
        }
    }
}
