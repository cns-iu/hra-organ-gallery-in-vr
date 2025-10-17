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

        // Cache children with either MeshRenderer or SpriteRenderer
        foreach (Transform child in transform)
        {
            MeshRenderer[] meshRenderers = child.GetComponentsInChildren<MeshRenderer>(true);
            SpriteRenderer[] spriteRenderers = child.GetComponentsInChildren<SpriteRenderer>(true);

            if (meshRenderers.Length > 0 || spriteRenderers.Length > 0)
            {
                var pc = new ProximityChild(child, meshRenderers, spriteRenderers);
                children.Add(pc);

                // Hide at start
                pc.SetVisible(false);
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

                bool shouldBeVisible = sqrDist <= activationSqr;
                if (shouldBeVisible != child.IsVisible)
                    child.SetVisible(shouldBeVisible);

                currentIndex++;
            }

            if (currentIndex >= children.Count)
                currentIndex = 0; // loop back

            yield return new WaitForSeconds(checkInterval / (children.Count / (float)batchSize));
        }
    }

    private class ProximityChild
    {
        public Transform Transform { get; private set; }
        private MeshRenderer[] meshRenderers;
        private SpriteRenderer[] spriteRenderers;
        public bool IsVisible { get; private set; }

        public ProximityChild(Transform t, MeshRenderer[] meshRenderers, SpriteRenderer[] spriteRenderers)
        {
            Transform = t;
            this.meshRenderers = meshRenderers;
            this.spriteRenderers = spriteRenderers;
        }

        public void SetVisible(bool visible)
        {
            if (meshRenderers != null)
            {
                foreach (var r in meshRenderers)
                    if (r != null) r.enabled = visible;
            }

            if (spriteRenderers != null)
            {
                foreach (var r in spriteRenderers)
                    if (r != null) r.enabled = visible;
            }

            IsVisible = visible;
        }
    }
}
