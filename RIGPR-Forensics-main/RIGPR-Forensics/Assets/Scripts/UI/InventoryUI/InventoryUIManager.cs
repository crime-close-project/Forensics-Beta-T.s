using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using TMPro;

public class InventoryUIManager : MonoBehaviour
{
    public Canvas canvas;

    private List<UIControl> _controls = new List<UIControl>();
    private UIControl _hoveredControl;

    public TMP_FontAsset menuFont;
    public Texture2D buttonTexture;
    private UIStyle menuButtonStyle;

    public List<GameObject> Things;

    void Start()
    {
        menuButtonStyle = new UIStyle()
        {
            BackgroundColour = new Color(0.2f, 0.2f, 1f),
            HoverColour = new Color(0.2f, 0.2f, 0.7f),
            BackgroundImage = buttonTexture,

            FontAsset = menuFont,
            TextColour = Color.black,
            FontSize = 20,
            FontStyle = FontStyles.Bold,
            TextAlign = TextAlignmentOptions.Center,
        };

        UIButton btnLeft = new UIButton(-500, 0, 100, 100);
        btnLeft.Initialize(canvas.gameObject);
        btnLeft.ApplyStyle(menuButtonStyle);
        btnLeft.Text = "Left";
        btnLeft.ClickAction += LeftPress;
        btnLeft.Redraw();
        _controls.Add(btnLeft);

        UIButton btnRight = new UIButton(500, 0, 100, 100);
        btnRight.Initialize(canvas.gameObject);
        btnRight.ApplyStyle(menuButtonStyle);
        btnRight.Text = "Right";
        btnRight.ClickAction += RightPress;
        btnRight.Redraw();
        _controls.Add(btnRight);

        

        UIButton btnQuit = new UIButton(0, -200, 200, 60);
        btnQuit.Initialize(canvas.gameObject);
        btnQuit.ApplyStyle(menuButtonStyle);
        btnQuit.Text = "Quit";
        btnQuit.ClickAction += Thing;
        btnQuit.Redraw();
        _controls.Add(btnQuit);

        GenerateLabels();
    }

    void GenerateLabels()
    {
        ClearUI();

        UIButton btnLeft = new UIButton(-500, 0, 100, 100);
        btnLeft.Initialize(canvas.gameObject);
        btnLeft.ApplyStyle(menuButtonStyle);
        btnLeft.Text = "Left";
        btnLeft.ClickAction += LeftPress;
        btnLeft.Redraw();
        _controls.Add(btnLeft);

        UIButton btnRight = new UIButton(500, 0, 100, 100);
        btnRight.Initialize(canvas.gameObject);
        btnRight.ApplyStyle(menuButtonStyle);
        btnRight.Text = "Right";
        btnRight.ClickAction += RightPress;
        btnRight.Redraw();
        _controls.Add(btnRight);



        UIButton btnQuit = new UIButton(0, -200, 200, 60);
        btnQuit.Initialize(canvas.gameObject);
        btnQuit.ApplyStyle(menuButtonStyle);
        btnQuit.Text = "Quit";
        btnQuit.ClickAction += Thing;
        btnQuit.Redraw();
        _controls.Add(btnQuit);

        float number = Things.Count;
        float offsets = number / 2.0f;
        int repeats = Things.Count / 2;
        float flrepeats = repeats;

        if (offsets == flrepeats) //even number of elements
        {
            UILabel FirstLabel = new UILabel(40 * (repeats), 20 * (repeats), 100, 100);
            FirstLabel.Initialize(canvas.gameObject);
            FirstLabel.ApplyStyle(menuButtonStyle);
            FirstLabel.Text = Things[0].name;
            FirstLabel.Redraw();
            _controls.Add(FirstLabel);

            int j = 1;

            for (int i = (repeats-1); i >= 0; i--)
            {
                if (i != 0)
                {
                    UILabel ThisLabel = new UILabel(40 * i, 20 * i, 100, 100);
                    ThisLabel.Initialize(canvas.gameObject);
                    ThisLabel.ApplyStyle(menuButtonStyle);
                    ThisLabel.Text = Things[j].name;
                    ThisLabel.Redraw();
                    _controls.Add(ThisLabel);

                    UILabel ThatLabel = new UILabel(-40 * i, 20 * i, 100, 100);
                    ThatLabel.Initialize(canvas.gameObject);
                    ThatLabel.ApplyStyle(menuButtonStyle);
                    ThatLabel.Text = Things[Things.Count - j].name;
                    ThatLabel.Redraw();
                    _controls.Add(ThatLabel);
                }
                else
                {
                    UILabel ThisLabel = new UILabel(0, 0, 100, 100);
                    ThisLabel.Initialize(canvas.gameObject);
                    ThisLabel.ApplyStyle(menuButtonStyle);
                    ThisLabel.Text = Things[j].name;
                    ThisLabel.Redraw();
                    _controls.Add(ThisLabel);
                }
                j++;
            }
        }
        else //odd number of elements
        {
            for(int i = repeats; i >= 0; i--)
            {
                if (i != 0)
                {
                    UILabel ThisLabel = new UILabel(40 * i, 20 * i, 100, 100);
                    ThisLabel.Initialize(canvas.gameObject);
                    ThisLabel.ApplyStyle(menuButtonStyle);
                    ThisLabel.Text = "Test";
                    ThisLabel.Redraw();
                    _controls.Add(ThisLabel);

                    UILabel ThatLabel = new UILabel(-40 * i, 20 * i, 100, 100);
                    ThatLabel.Initialize(canvas.gameObject);
                    ThatLabel.ApplyStyle(menuButtonStyle);
                    ThatLabel.Text = "Test";
                    ThatLabel.Redraw();
                    _controls.Add(ThatLabel);
                }
                else
                {
                    UILabel ThisLabel = new UILabel(0, 0, 100, 100);
                    ThisLabel.Initialize(canvas.gameObject);
                    ThisLabel.ApplyStyle(menuButtonStyle);
                    ThisLabel.Text = "Test";
                    ThisLabel.Redraw();
                    _controls.Add(ThisLabel);
                }
            }

        }
    }
    void Thing()
    {
        Debug.Log("Button pressed");
    }

    public void ClearUI()
    {
        foreach (var control in _controls)
        {
            control.Destroy();
        }
        _controls.Clear();
        _hoveredControl = null;
    }
    void MoveToSecond()
    {
        GameObject hold = Things[Things.Count - 1];
        if ((hold != null) && (Things.Count > 0))
        {
            Things.Remove(hold);
            Things.Add(hold);
        }
    }
    void MoveToBottom()
    {
        GameObject hold = Things[0];
        if ((hold != null) && (Things.Count > 0)) {
            float number = Things.Count - 1;
            for (int i = 0; i < number; i++)
            {
                Things[i] = Things[i + 1];
            }
            Things[Things.Count - 1] = hold;
        }
    }

    void RightPress()
    {
        MoveToBottom();
        GeneratePositions();
        GenerateLabels();
    }

    void LeftPress() //hey future programmer this bit is actually quite inefficient I couldn't figure out lists. Basically do the MoveToBottom function in reverse and make it work and this'll be better
    {
        for (int i = 0; i < (Things.Count - 1); i++)
        {
            MoveToBottom();
        }
        GeneratePositions();
        GenerateLabels();
    }

    void GeneratePositions()
    {
        float number = Things.Count;
        float interval = (2 * Mathf.PI)/ number;
        for (int i = 0; i <= number; i++)
        {
            GameObject current = Things[i];
            current.transform.position = new Vector3(-5 * Mathf.Sin((i * interval)), 0,-5 * Mathf.Cos((i * interval)));
        }
    }

    void Update()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        bool clicked = Mouse.current.leftButton.wasPressedThisFrame;

        UIControl hit = null;

        for (int i = _controls.Count - 1; i >= 0; i--)
        {
            if (_controls[i].Contains(mousePos))
            {
                hit = _controls[i];
                break;
            }
        }

        if (hit != _hoveredControl)
        {
            _hoveredControl?.OnHoverExit();
            _hoveredControl = hit;
            _hoveredControl?.OnHoverEnter();
        }

        if (clicked && _hoveredControl != null)
        {
            _hoveredControl.OnClick();
        }
    }
}
