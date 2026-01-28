using UnityEngine;
using TMPro;

public class UIStyle 
{
    public TMP_FontAsset FontAsset;

    public Color BackgroundColour = Color.white;
    public Color HoverColour = Color.white;
    public Texture BackgroundImage;
    public Texture HoverBackgroundImage;

    public float BorderWidth = 0f;
    public Color BorderColour = Color.black;
    public float Alpha = 1.0f;

    public Color TextColour = Color.white;
    public float FontSize = 10f;
    public FontStyles FontStyle = FontStyles.Normal;
    public TextAlignmentOptions TextAlign = TextAlignmentOptions.Center;


    public RectOffset Padding = new RectOffset(10, 10, 10, 10);
}
