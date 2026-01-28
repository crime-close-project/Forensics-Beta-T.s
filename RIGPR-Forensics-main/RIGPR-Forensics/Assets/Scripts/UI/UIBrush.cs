using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class UIBrush : Graphic
{
    [SerializeField] private Texture m_Texture;

    public Texture Texture
    {
        get 
        { 
            return m_Texture == null ? s_WhiteTexture : m_Texture; 
        }
        set
        {
            if (m_Texture == value) return;
            m_Texture = value;
            SetVerticesDirty();
            SetMaterialDirty();
        }
    }

    public override Texture mainTexture => Texture;

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Rect r = GetPixelAdjustedRect();

        Vector2 uv0 = new Vector2(0, 0);
        Vector2 uv1 = new Vector2(0, 1);
        Vector2 uv2 = new Vector2(1, 1);
        Vector2 uv3 = new Vector2(1, 0);

        // Bottom-Left
        vh.AddVert(new Vector3(r.x, r.y), color, uv0);

        // Top-Left
        vh.AddVert(new Vector3(r.x, r.y + r.height), color, uv1);

        // Top-Right
        vh.AddVert(new Vector3(r.x + r.width, r.y + r.height), color, uv2);

        // Bottom-Right
        vh.AddVert(new Vector3(r.x + r.width, r.y), color, uv3);

        vh.AddTriangle(0, 1, 2);
        vh.AddTriangle(2, 3, 0);
    }
}