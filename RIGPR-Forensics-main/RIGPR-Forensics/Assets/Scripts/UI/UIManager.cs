using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using TMPro;
using System.Xml.Linq;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public Canvas canvas;
    private List<UIControl> _controls = new List<UIControl>();
    private UIControl _hoveredControl;

    public TMP_FontAsset menuFont;
    public Texture2D buttonTexture;
    private UIStyle menuButtonStyle;

    public enum MenuState { MainMenu, Options, SelectGame, Paused, GameActive, ConfirmCSV}
    public MenuState currentState;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            DontDestroyOnLoad(canvas.gameObject);
        }
        else
        { 
            Destroy(gameObject);
            return;
        }
    }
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

        LoadMainMenu();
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

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (currentState == MenuState.GameActive)
            {
                LoadPauseMenu();
            }
            else if (currentState == MenuState.Paused) 
            {
                ResumeGame();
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

    public void LoadMainMenu()
    {
        ClearUI();
        currentState = MenuState.MainMenu;

        UIButton GoToPlayScene = new UIButton(0,60, 200, 50);
        GoToPlayScene.ApplyStyle(menuButtonStyle);
        GoToPlayScene.Initialize(canvas.gameObject);
        GoToPlayScene.Text = "Go to play scene";
        GoToPlayScene.ClickAction = () => SwitchToPlayScene(true);
        GoToPlayScene.Redraw();
        _controls.Add(GoToPlayScene);

        UIButton GoToFlat = new UIButton(0, 120, 200, 50);
        GoToFlat.ApplyStyle(menuButtonStyle);
        GoToFlat.Initialize(canvas.gameObject);
        GoToFlat.Text = "Go to flat scene";
        GoToFlat.ClickAction = () => SwitchToFlatScene(true);
        GoToFlat.Redraw();
        _controls.Add(GoToFlat);

        UIButton newGameBtn = new UIButton(0, 0, 200, 50);
        newGameBtn.ApplyStyle(menuButtonStyle);
        newGameBtn.Initialize(canvas.gameObject);
        newGameBtn.Text = "New Game";
        newGameBtn.ClickAction = () => { LoadSaveSlots(true); };
        _controls.Add(newGameBtn);

        UIButton loadGameBtn = new UIButton(0, -60, 200, 50);
        loadGameBtn.ApplyStyle(menuButtonStyle);
        loadGameBtn.Initialize(canvas.gameObject);
        loadGameBtn.Text = "Load Game";
        loadGameBtn.ClickAction = () => {LoadSaveSlots(false); };
        _controls.Add(loadGameBtn);

        UIButton optionsBtn = new UIButton(0, -120, 200, 50);
        optionsBtn.ApplyStyle(menuButtonStyle);
        optionsBtn.Initialize(canvas.gameObject);
        optionsBtn.Text = "Options";
        optionsBtn.ClickAction = () => { LoadOptionsMenu(); };
        _controls.Add(optionsBtn);

        UIButton quitBtn = new UIButton(0, -180, 200, 50);
        quitBtn.ApplyStyle(menuButtonStyle);
        quitBtn.Initialize(canvas.gameObject);
        quitBtn.Text = "Quit Application";
        quitBtn.ClickAction = () => {Application.Quit(); };
        _controls.Add(quitBtn);
    }

    public void LoadOptionsMenu() 
    {
        ClearUI();
        currentState = MenuState.Options;

        UIButton backBtn = new UIButton(0, -200, 200, 50);
        backBtn.ApplyStyle(menuButtonStyle);
        backBtn.Initialize(canvas.gameObject);
        backBtn.Text = "Back";
        backBtn.ClickAction = () => { LoadMainMenu(); };
        _controls.Add(backBtn);
    }

    public void SwitchToFlatScene(bool isNewGame)
    {
        ClearUI();
        currentState = MenuState.SelectGame;

        Dictionary<string, SceneData> profiles = DataManager.instance.GetAllProfilesSceneData();

        int slotCount = 4;
        float startY = 50;
        float spacing = 70;

        for (int i = 0; i <= slotCount; i++)
        {
            string profileId = "Profile" + i;
            SceneData data = null;
            profiles.TryGetValue(profileId, out data);

            float yPos = startY - ((i - 1)) * spacing;
            UIButton slotBtn = new UIButton(0, yPos, 200, 50);
            slotBtn.ApplyStyle(menuButtonStyle);
            slotBtn.Initialize(canvas.gameObject);

            if (data == null)
            {
                slotBtn.Text = $"Slot {i}: Empty";
                slotBtn.colour = Color.grey;
            }
            else
            {
                slotBtn.Text = $"Slot {i}: Data Found";
            }

            if (isNewGame)
            {
                slotBtn.ClickAction = () =>
                {
                    DataManager.instance.ChangeSelectedProfileId(profileId);
                    DataManager.instance.NewScene();
                    currentState = MenuState.GameActive;
                    UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("InsideScene");
                    ClearUI();
                };
            }
            else
            {
                if (data != null)
                {
                    slotBtn.ClickAction = () =>
                    {
                        DataManager.instance.ChangeSelectedProfileId(profileId);
                        currentState = MenuState.GameActive;
                        UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("InsideScene");
                        ClearUI();
                    };
                }
            }
            _controls.Add(slotBtn);
        }
        UIButton backBtn = new UIButton(0, -200, 200, 50);
        backBtn.ApplyStyle(menuButtonStyle);
        backBtn.Initialize(canvas.gameObject);
        backBtn.Text = "Back";
        backBtn.ClickAction = () => { LoadMainMenu(); };
        _controls.Add(backBtn);
    }

    public void SwitchToPlayScene(bool isNewGame)
    {
        ClearUI();
        currentState = MenuState.SelectGame;

        Dictionary<string, SceneData> profiles = DataManager.instance.GetAllProfilesSceneData();

        int slotCount = 4;
        float startY = 50;
        float spacing = 70;

        for (int i = 0; i <= slotCount; i++)
        {
            string profileId = "Profile" + i;
            SceneData data = null;
            profiles.TryGetValue(profileId, out data);

            float yPos = startY - ((i - 1)) * spacing;
            UIButton slotBtn = new UIButton(0, yPos, 200, 50);
            slotBtn.ApplyStyle(menuButtonStyle);
            slotBtn.Initialize(canvas.gameObject);

            if (data == null)
            {
                slotBtn.Text = $"Slot {i}: Empty";
                slotBtn.colour = Color.grey;
            }
            else
            {
                slotBtn.Text = $"Slot {i}: Data Found";
            }

            if (isNewGame)
            {
                slotBtn.ClickAction = () =>
                {
                    DataManager.instance.ChangeSelectedProfileId(profileId);
                    DataManager.instance.NewScene();
                    currentState = MenuState.GameActive;
                    UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("OutdoorEnvironmentScene");
                    ClearUI();
                };
            }
            else
            {
                if (data != null)
                {
                    slotBtn.ClickAction = () =>
                    {
                        DataManager.instance.ChangeSelectedProfileId(profileId);
                        currentState = MenuState.GameActive;
                        UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("OutdoorEnvironmentScene");
                        ClearUI();
                    };
                }
            }
            _controls.Add(slotBtn);
        }
        UIButton backBtn = new UIButton(0, -200, 200, 50);
        backBtn.ApplyStyle(menuButtonStyle);
        backBtn.Initialize(canvas.gameObject);
        backBtn.Text = "Back";
        backBtn.ClickAction = () => { LoadMainMenu(); };
        _controls.Add(backBtn);
    }

    public void LoadSaveSlots(bool isNewGame) 
    {
        ClearUI();
        currentState = MenuState.SelectGame;

        Dictionary<string, SceneData> profiles = DataManager.instance.GetAllProfilesSceneData();

        int slotCount = 4;
        float startY = 50;
        float spacing = 70;

        for (int i = 0; i <= slotCount; i++) 
        {
            string profileId = "Profile" + i;
            SceneData data = null;
            profiles.TryGetValue(profileId, out data);

            float yPos = startY - ((i-1)) * spacing;
            UIButton slotBtn = new UIButton(0, yPos, 200, 50);
            slotBtn.ApplyStyle(menuButtonStyle);
            slotBtn.Initialize(canvas.gameObject);

            if (data == null)
            {
                slotBtn.Text = $"Slot {i}: Empty";
                slotBtn.colour = Color.grey;
            }
            else
            {
                slotBtn.Text = $"Slot {i}: Data Found";
            }

            if (isNewGame)
            {
                slotBtn.ClickAction = () =>
                {
                    DataManager.instance.ChangeSelectedProfileId(profileId);
                    DataManager.instance.NewScene();
                    currentState = MenuState.GameActive;
                    UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("OutdoorEnvironmentScene");
                    ClearUI();
                };
            }
            else
            {
                if (data != null)
                {
                    slotBtn.ClickAction = () =>
                    {
                        DataManager.instance.ChangeSelectedProfileId(profileId);
                        currentState = MenuState.GameActive;
                        UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("OutdoorEnvironmentScene");
                        ClearUI() ;
                    };
                }
            }
            _controls.Add(slotBtn);
        }
        UIButton backBtn = new UIButton(0, -200, 200, 50);
        backBtn.ApplyStyle(menuButtonStyle);
        backBtn.Initialize(canvas.gameObject);
        backBtn.Text = "Back";
        backBtn.ClickAction = () => {LoadMainMenu(); };
        _controls.Add(backBtn);
    }

    public void LoadPauseMenu() 
    {
        ClearUI();
        currentState = MenuState.Paused;

        UIButton returnBtn = new UIButton(0, 60, 200, 50);
        returnBtn.Initialize(canvas.gameObject);
        returnBtn.ApplyStyle(menuButtonStyle);
        returnBtn.Text = "Return";
        returnBtn.ClickAction = () => { ClearUI(); };
        _controls.Add(returnBtn);

        UIButton saveBtn = new UIButton(0, 0, 200, 50);
        saveBtn.Initialize(canvas.gameObject);
        saveBtn.ApplyStyle(menuButtonStyle);
        saveBtn.Text = "Save";
        saveBtn.ClickAction = () => { DataManager.instance.SaveScene(); };
        _controls.Add(saveBtn);

        UIButton saveAndQuitBtn = new UIButton(0, -60, 200, 50);
        saveAndQuitBtn.Initialize(canvas.gameObject);
        saveAndQuitBtn.ApplyStyle(menuButtonStyle);
        saveAndQuitBtn.Text = "Save and Quit";
        saveAndQuitBtn.ClickAction = () =>
        {
            DataManager.instance.SaveScene();
            ClearUI();
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
            LoadMainMenu();
        };
        _controls.Add(saveAndQuitBtn);
    }

    public void ResumeGame() 
    { 
        ClearUI(); 
        currentState = MenuState.GameActive;
    }

}

