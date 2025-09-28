using UnityEngine;
using UnityEngine.UI;

public class ArabicInputFieldFixer : MonoBehaviour
{
    public InputField inputField;          // Your legacy InputField
    public ArabicFixer arabicFixer;        // ArabicFixer attached to the overlay Text

    void Start()
    {
        // Hide the InputField's internal text to avoid double rendering
        if (inputField.textComponent != null)
            inputField.textComponent.enabled = false;

        // Listen for input changes
        inputField.onValueChanged.AddListener(OnInputChanged);
    }

    void OnInputChanged(string input)
    {
        // Update the ArabicFixer with the new raw input text
        arabicFixer.SetArabicText(input);
    }
}

