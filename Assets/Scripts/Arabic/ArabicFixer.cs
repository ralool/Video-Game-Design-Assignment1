using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ArabicFixer : MonoBehaviour
{
    public string fixedText;
    public bool ShowTashkeel;
    public bool UseHinduNumbers;

    private Text textComponent;

    private string OldText; // For refresh on text change
    private int OldFontSize; // For refresh on font size change
    private RectTransform rectTransform;  // For refresh on resize
    private Vector2 OldDeltaSize; // For refresh on resize
    private bool OldEnabled = false; // For refresh on enabled change
    private List<RectTransform> OldRectTransformParents = new List<RectTransform>(); // For refresh on parent resizing
    private Vector2 OldScreenRect = new Vector2(Screen.width, Screen.height); // For refresh on screen resizing

    private bool isInitialized;

    void Awake()
    {
        GetRectTransformParents(OldRectTransformParents);
        textComponent = GetComponent<Text>();
    }

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        fixedText = textComponent.text;
        isInitialized = true;
        FixTextForUI();
    }

    void GetRectTransformParents(List<RectTransform> rectTransforms)
    {
        rectTransforms.Clear();
        for (Transform parent = transform.parent; parent != null; parent = parent.parent)
        {
            RectTransform rect = parent.GetComponent<RectTransform>();
            if (rect != null)
                rectTransforms.Add(rect);
        }
    }

    bool CheckRectTransformParentsIfChanged()
    {
        bool hasChanged = false;
        foreach (var rect in OldRectTransformParents)
        {
            hasChanged |= rect.hasChanged;
            rect.hasChanged = false;
        }
        return hasChanged;
    }

    void Update()
    {
        if (!isInitialized)
            return;

        if (OldText == fixedText &&
            OldFontSize == textComponent.fontSize &&
            OldDeltaSize == rectTransform.sizeDelta &&
            OldEnabled == textComponent.enabled &&
            OldScreenRect.x == Screen.width &&
            OldScreenRect.y == Screen.height &&
            !CheckRectTransformParentsIfChanged())
            return;

        FixTextForUI();

        OldText = fixedText;
        OldFontSize = textComponent.fontSize;
        OldDeltaSize = rectTransform.sizeDelta;
        OldEnabled = textComponent.enabled;
        OldScreenRect = new Vector2(Screen.width, Screen.height);
    }

    public void FixTextForUI()
    {
        if (!string.IsNullOrEmpty(fixedText))
        {
            string rtlText = ArabicSupport.Fix(fixedText, ShowTashkeel, UseHinduNumbers);
            rtlText = rtlText.Replace("\r", "");

            string finalText = "";
            string[] rtlParagraphs = rtlText.Split('\n');
            textComponent.text = "";

            foreach (string paragraph in rtlParagraphs)
            {
                string[] words = paragraph.Split(' ');
                System.Array.Reverse(words);
                textComponent.text = string.Join(" ", words);
                Canvas.ForceUpdateCanvases();

                for (int i = 0; i < textComponent.cachedTextGenerator.lines.Count; i++)
                {
                    int start = textComponent.cachedTextGenerator.lines[i].startCharIdx;
                    int end = (i == textComponent.cachedTextGenerator.lines.Count - 1) ?
                        textComponent.text.Length :
                        textComponent.cachedTextGenerator.lines[i + 1].startCharIdx;

                    string line = textComponent.text.Substring(start, end - start);
                    string[] lineWords = line.Split(' ');
                    System.Array.Reverse(lineWords);
                    finalText += string.Join(" ", lineWords).Trim() + "\n";
                }
            }

            textComponent.text = finalText.TrimEnd('\n');
        }
    }

    /// <summary>
    /// Call this method externally to update the text dynamically.
    /// </summary>
    /// <param name="newText">New Arabic text</param>
    public void SetArabicText(string newText)
    {
        fixedText = newText;
        FixTextForUI();
    }
}
