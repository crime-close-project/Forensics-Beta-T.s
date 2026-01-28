using JetBrains.Annotations;
using TMPro;
using UnityEditor.Build;
using UnityEngine;

public class UIControl
{
    public Rect Bounds;

    protected string text = "";
    public string Text
    {
        get { return text; }
        set
        {
            if (text != value)
            {
                text = value;
                Redraw(); 
            }
        }
    }

    public Color colour = Color.white;
    public Color hoverColour = Color.white;
    public Texture texture;
    public Texture hoverTexture;
    public RectOffset padding;

    public float borderWidth;
    public Color borderColour = Color.black;

    public float alpha = 1f;

    protected TMP_FontAsset fontAsset;
    protected Color textColour = Color.black;
    protected float fontSize = 12f;
    protected FontStyles fontStyle = FontStyles.Normal;
    protected TextAlignmentOptions textAlign = TextAlignmentOptions.Center;

    protected GameObject gameObject;
    protected UIBrush brush;
    protected TextMeshProUGUI textComponent;

    public UIControl(float x, float y, float width, float height)
    {
        Bounds = new Rect(x, y, width, height);
    }

    public virtual void Initialize(GameObject parentObj)
    {
        gameObject = new GameObject("Control");
        gameObject.transform.SetParent(parentObj.transform, false); 
        
        brush = gameObject.AddComponent<UIBrush>();

        RectTransform rt = gameObject.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(Bounds.width, Bounds.height);
        rt.anchoredPosition = new Vector2(Bounds.x, Bounds.y);

        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(gameObject.transform, false);
        textComponent = textObj.AddComponent<TextMeshProUGUI>();
        textComponent.raycastTarget = false;

        Redraw();
    }

    public virtual void ApplyStyle(UIStyle style)
    {
        colour = style.BackgroundColour;
        hoverColour = style.HoverColour;
        texture = style.BackgroundImage;
        hoverTexture = style.HoverBackgroundImage;

        fontAsset = style.FontAsset;
        textColour = style.TextColour;
        fontSize = style.FontSize;
        fontStyle = style.FontStyle;
        textAlign = style.TextAlign;

        borderWidth = style.BorderWidth;
        borderColour = style.BorderColour;
        alpha = style.Alpha;

        if (textComponent != null && fontAsset != null)
        { 
            textComponent.font = fontAsset;
        }

        Redraw();
    }

    public virtual void Redraw()
    {
        if (gameObject == null) { return; }

        if (brush != null)
        {
            brush.color = colour;
            brush.Texture = texture;    
            brush.SetAllDirty();
        }

        if (textComponent != null)
        {
            textComponent.text = text;
            textComponent.color = textColour;
            textComponent.fontSize = fontSize;
            textComponent.fontStyle = fontStyle;
            textComponent.alignment = textAlign;

            RectTransform textRT = textComponent.rectTransform;
            textRT.localScale = Vector3.one;
            textRT.anchorMin = Vector2.zero;
            textRT.anchorMax = Vector2.one;
            textRT.anchoredPosition = Vector2.zero;
            textRT.sizeDelta = Vector2.zero;

            if (padding != null)
            {
                textRT.offsetMin = new Vector2(padding.left, padding.bottom);
                textRT.offsetMax = new Vector2(-padding.right, -padding.top);
            }
        }
    }

    public bool Contains(Vector2 screenPos)
    {
        if (gameObject == null) return false;

        RectTransform rt = gameObject.GetComponent<RectTransform>();
        return RectTransformUtility.RectangleContainsScreenPoint(rt, screenPos);
    }

    public virtual void Destroy()
    {
        if (this.gameObject != null )
        {
            Object.Destroy(this.gameObject);
        }
    }

    public virtual void OnClick() {}
    public virtual void OnHoverEnter() {}
    public virtual void OnHoverExit() {}
}
