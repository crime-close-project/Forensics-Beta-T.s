using UnityEngine;

public class UIVisibility : MonoBehaviour
{
    
    [SerializeField] private Canvas uiCanvas;

   
    [SerializeField] public bool isUIVisible = false;

    public PlayerPickUp playerPickUp;
    private void OnValidate()
    {
        // Apply visibility 
        if (uiCanvas == null)
            uiCanvas = GetComponent<Canvas>() ?? GetComponentInChildren<Canvas>();
        ApplyVisibility();
    }

    private void Start()
    {

        if (uiCanvas == null)
            uiCanvas = FindObjectOfType<Canvas>();

        if (uiCanvas == null)
        {
            Debug.LogWarning("UIManager: uiCanvas is not assigned and no Canvas was found in the scene.");
            return;
        }


    }



    private void ApplyVisibility()
    {
        if (uiCanvas == null)
            return;

        uiCanvas.gameObject.SetActive(isUIVisible);
    }

    public void ToggleUI()
    {
        isUIVisible = !isUIVisible;
        ApplyVisibility();
    }

    public void ShowUI()
    {
        if (!isUIVisible)
        {
            isUIVisible = true;
            ApplyVisibility();
        }
    }

    public void HideUI()
    {
        if (isUIVisible)
        {
            isUIVisible = false;
            ApplyVisibility();
        }
    }

    public bool IsVisible => isUIVisible;
}
