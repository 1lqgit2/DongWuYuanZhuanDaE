using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class InputFieldToInt : MonoBehaviour
{
    public TMP_InputField inputField;

    private int intValue;

    private void Start()
    {
    
        inputField.onValueChanged.AddListener(OnInputValueChanged);
    }

    private void OnInputValueChanged(string value)
    {      
        bool success = int.TryParse(value, out intValue);        
        if (success)
        {
            ConstrainsProperty.Level = intValue;
        }
        else
        {
          
        }
    }
}
