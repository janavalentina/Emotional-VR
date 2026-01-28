using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ManualKeyboardInput : MonoBehaviour
{    
    private TMP_InputField inputField;

    void Start()
    {
        inputField = gameObject.GetComponent<TMP_InputField>();
    }

    private void OnEnable()
    {    
        Keyboard.current.onTextInput += OnTextInput;
    }

    private void OnDisable()
    {    
        Keyboard.current.onTextInput -= OnTextInput;
    }

    private void OnTextInput(char c)
    {
        if (!inputField.isFocused) return;    
        int pos = inputField.caretPosition;    
        inputField.text = inputField.text.Insert(pos, c.ToString());    
        inputField.caretPosition = pos + 1;
    }

    private void Update()
    {    
        if (!inputField.isFocused) return;    
        var kb = Keyboard.current;    
        int pos = inputField.caretPosition;    
        // BACKSPACE (löscht links vom Cursor)    
        if (kb.backspaceKey.wasPressedThisFrame && pos > 0)    
        {        
            inputField.text = inputField.text.Remove(pos - 1, 1);        
            inputField.caretPosition = pos - 1;    
        }    
        // DELETE (löscht rechts vom Cursor)    
        if (kb.deleteKey.wasPressedThisFrame && pos < inputField.text.Length)    
        {        
            inputField.text = inputField.text.Remove(pos, 1);        
            inputField.caretPosition = pos;    
        }    
        // ENTER (fügt neue Zeile ein)    
        if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)    
        {        
            inputField.text = inputField.text.Insert(pos, "\n");        
            inputField.caretPosition = pos + 1;    
        }    
        // CURSOR LINKS    
        if (kb.leftArrowKey.wasPressedThisFrame && pos > 0)    
        {        
            inputField.caretPosition = pos - 1;    
        }    
        // CURSOR RECHTS    
        if (kb.rightArrowKey.wasPressedThisFrame && pos < inputField.text.Length)    
        {        
            inputField.caretPosition = pos + 1;    
        }    
        // HOME (an den Anfang)    
        if (kb.homeKey.wasPressedThisFrame)    
        {        
            inputField.caretPosition = 0;    
        }   
        // END (ans Ende)    
        if (kb.endKey.wasPressedThisFrame)    
        {        
            inputField.caretPosition = inputField.text.Length;    
        }
    }
}