using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public class LeaveHousePromtManager : MonoBehaviour
{
    public Canvas canvas;

    private List<UIControl> _controls = new List<UIControl>();
    private UIControl _hoveredControl;

    public TMP_FontAsset menuFont;
    public Texture2D buttonTexture;
    private UIStyle menuButtonStyle;

    public List<GameObject> Things;

    public UIManager ui;

    private bool PlayerHere = false;

    public CameraMovement player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
    }

    // Update is called once per frame
    void Update()
    {
        if ((PlayerHere) && (Input.GetKeyDown(KeyCode.Z)))
        {
            ClearUI();
            SceneManager.LoadScene(1);
        }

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

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player.enabled = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (!PlayerHere)
            {
                PlayerHere = true;

                //UIButton LeavePrompt = new UIButton(0, 0, 300, 50);
                //LeavePrompt.ApplyStyle(menuButtonStyle);
                //LeavePrompt.Initialize(canvas.gameObject);
                //LeavePrompt.Text = "Press Z to exit the flat";
                //LeavePrompt.Redraw();
                //_controls.Add(LeavePrompt);

                ClearUI();
                ui.currentState = UIManager.MenuState.ConfirmCSV;

                UILabel completeBox = new UILabel(0, 0, 500, 400);
                completeBox.Initialize(canvas.gameObject);
                completeBox.Text = "Please enter the next steps and actions you would take after leaving the scenaio.";
                completeBox.Redraw();
                _controls.Add(completeBox);

                UIButton saveAndQuitBtn = new UIButton(0, 60, 200, 50);
                saveAndQuitBtn.Initialize(canvas.gameObject);
                saveAndQuitBtn.ApplyStyle(menuButtonStyle);
                saveAndQuitBtn.Text = "Save and Quit";
                saveAndQuitBtn.ClickAction = () =>
                {
                    DataManager.instance.SaveScene();
                    ClearUI();
                    UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
                    ui.LoadMainMenu();
                };
                saveAndQuitBtn.Redraw();
                _controls.Add(saveAndQuitBtn);

                UIButton backButton = new UIButton(0, -60, 200, 50);
                backButton.Initialize(canvas.gameObject);
                backButton.ApplyStyle(menuButtonStyle);
                backButton.Text = "Back";
                backButton.ClickAction = () => 
                {
                    ui.currentState = UIManager.MenuState.GameActive;
                  ClearUI();
                  player.enabled = true;
                  Cursor.lockState = CursorLockMode.Locked;
                  Cursor.visible = false;
                };
                backButton.Redraw();
                _controls.Add(backButton);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player.enabled = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            if (PlayerHere)
            {
                PlayerHere = false;
                ClearUI();
            }
        }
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
}
