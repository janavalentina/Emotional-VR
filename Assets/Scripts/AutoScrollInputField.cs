using System.ComponentModel;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AutoScrollInputField : MonoBehaviour
{
    public TMP_InputField inputField;
    public ScrollRect scrollRect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputField.onValueChanged.AddListener(OnValueChanged);
    }

    
    void OnValueChanged(string value)
    {
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f; // 0 = bottom, 1 = top
    } 
}
