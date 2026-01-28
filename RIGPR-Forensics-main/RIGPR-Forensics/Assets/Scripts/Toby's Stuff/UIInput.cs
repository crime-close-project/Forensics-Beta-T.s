using UnityEngine;
using TMPro;

public class UIInput : MonoBehaviour
{
    [Header("References")]
    public UIVisibility UiVisibility;        // Reference to your UI manager
          
    public TMP_InputField inputField;  // Your TextMeshPro input field

    [Header("Settings")]
    public string playerInput;         // Variable to store what the player typed

    void Start()
    {
        if (inputField == null)
        {
            Debug.LogError("TMP_InputField is not assigned!");
            return;
        }

        // Make sure input field is initially non-interactable
        inputField.interactable = false;

        // Subscribe to the end edit event
        inputField.onEndEdit.AddListener(OnInputEnd);
    }

    void Update()
    {
        // Enable typing only if the UI is visible
        inputField.interactable = UiVisibility.IsVisible;

        // Optional: automatically focus the input field when UI becomes visible
        if (UiVisibility.IsVisible && !inputField.isFocused)
        {
            inputField.Select();   // select the field
            inputField.ActivateInputField(); // open keyboard / focus
        }
    }

    // Called when the player finishes typing (presses Enter or deselects field)
    private void OnInputEnd(string text)
    {
        if (!UiVisibility.IsVisible) return; // ignore if UI is hidden

        playerInput = text; // save typed text
        Debug.Log("Player typed: " + playerInput);

        // Optional: clear input field after submission
        inputField.text = "";
    }
}

