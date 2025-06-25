using UnityEngine;
using TMPro;

[ExecuteAlways]                        // ← makes Update() run in Edit Mode
[RequireComponent(typeof(TMP_Text))]
public class ConcaveCylindricalWarp : MonoBehaviour
{
    [Tooltip("Radius of the imaginary cylinder")]
    public float radius = 5f;
    [Tooltip("Total wrap angle in degrees")]
    public float totalAngle = 90f;

    TMP_Text m_Text;

    void Awake()
    {
        m_Text = GetComponent<TMP_Text>();
    }

    // This now runs both in Editor and at runtime:
    void Update()
    {
        WarpText();
    }

    void WarpText()
    {
        if (m_Text == null) return;
        m_Text.ForceMeshUpdate();

        var textInfo  = m_Text.textInfo;
        var bMin      = m_Text.bounds.min;
        var bMax      = m_Text.bounds.max;
        var center    = (bMin + bMax) * 0.5f;
        float halfW   = (bMax.x - bMin.x) * 0.5f;
        float angFact = totalAngle * 0.5f * Mathf.Deg2Rad;

        for (int m = 0; m < textInfo.meshInfo.Length; m++)
        {
            var verts = textInfo.meshInfo[m].vertices;
            for (int i = 0; i < textInfo.characterCount; i++)
            {
                var ci = textInfo.characterInfo[i];
                if (!ci.isVisible || ci.materialReferenceIndex != m) continue;

                int vi = ci.vertexIndex;
                for (int j = 0; j < 4; j++)
                {
                    Vector3 orig = verts[vi + j];
                    float x0   = orig.x - center.x;
                    float rat  = x0 / halfW;               
                    float ang  = rat * angFact;           
                    float newX = Mathf.Sin(ang) * radius;
                    float newZ = Mathf.Cos(ang) * radius - radius;
                    verts[vi + j] = new Vector3(newX + center.x, orig.y, newZ);
                }
            }
            textInfo.meshInfo[m].mesh.vertices = verts;
            m_Text.UpdateGeometry(textInfo.meshInfo[m].mesh, m);
        }
    }
}