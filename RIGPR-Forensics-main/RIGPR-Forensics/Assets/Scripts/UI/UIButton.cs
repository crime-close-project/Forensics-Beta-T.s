using UnityEngine;
using TMPro;

public class UIButton: UIControl
{
    public System.Action ClickAction;

    private Color _colour;
    private Color _hoverColour;
    private Texture _texture;
    private Texture _hoverTexture;

    public UIButton(float x, float y, float width, float height) : base(x, y, width, height) 
    { 
    }

    public override void ApplyStyle(UIStyle style)
    {
        base.ApplyStyle(style);

        _colour = style.BackgroundColour;
        _hoverColour = style.HoverColour;
        _texture = style.BackgroundImage;
        _hoverTexture = style.HoverBackgroundImage;

        Redraw();
    }

    public override void OnClick()
    {
        base.OnClick();
        ClickAction?.Invoke();
    }

    public override void OnHoverEnter()
    {
        base.OnHoverEnter();

        if(brush != null)
        {
            colour = _hoverColour;
            if(_hoverTexture != null) 
            {
                texture = _hoverTexture;
                Redraw();
            }
        }
    }

    public override void OnHoverExit()
    {
        base.OnHoverExit();

        colour = _colour;
        texture = _texture;
        Redraw();
    }
}
