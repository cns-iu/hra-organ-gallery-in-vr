using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace HRAOrganGallery
{
    [ExecuteAlways]
    public class HeatmapLegend : MonoBehaviour
    {
        [Header("Scene References")]
        public HeatmapController controller;   // assign in Inspector
        public RawImage gradientImage;         // the gradient bar only

        [Header("Display Settings")]
        public int textureWidth = 256;
        public int textureHeight = 1;
        public float fadeDuration = 0.3f;

        [Header("UI Control")]
        public CanvasGroup canvasGroup;

        private Texture2D gradientTexture;
        private Coroutine fadeRoutine;

        private void Awake()
        {
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();

            // start hidden
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
            }
        }

        public void ShowLegend()
        {
            if (controller == null || controller.colorRamp == null)
                return;

            DrawGradient();

            if (canvasGroup != null)
                FadeCanvasGroup(canvasGroup, 1f);
        }

        public void HideLegend()
        {
            if (canvasGroup != null)
                FadeCanvasGroup(canvasGroup, 0f);
        }

        private void FadeCanvasGroup(CanvasGroup cg, float target)
        {
            if (fadeRoutine != null)
                StopCoroutine(fadeRoutine);
            fadeRoutine = StartCoroutine(FadeRoutine(cg, target));
        }

        private IEnumerator FadeRoutine(CanvasGroup cg, float target)
        {
            float start = cg.alpha;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / fadeDuration;
                cg.alpha = Mathf.Lerp(start, target, t);
                yield return null;
            }
            cg.alpha = target;

            bool visible = target > 0.01f;
            cg.interactable = visible;
            cg.blocksRaycasts = visible;
        }

        private void DrawGradient()
        {
            if (gradientImage == null)
                return;

            if (gradientTexture == null)
            {
                gradientTexture = new Texture2D(textureWidth, textureHeight, TextureFormat.RGBA32, false);
                gradientTexture.wrapMode = TextureWrapMode.Clamp;
            }

            for (int x = 0; x < textureWidth; x++)
            {
                float t = x / (float)(textureWidth - 1);
                Color c = controller.colorRamp.Evaluate(t);
                for (int y = 0; y < textureHeight; y++)
                    gradientTexture.SetPixel(x, y, c);
            }
            gradientTexture.Apply();

            gradientImage.texture = gradientTexture;
        }
    }
}
