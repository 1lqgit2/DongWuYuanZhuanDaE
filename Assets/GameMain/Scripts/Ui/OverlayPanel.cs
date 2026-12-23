using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class OverlayPanel : MonoBehaviour
{
    public static OverlayPanel instance;
    public Button btnCloseFailed;
    private void Awake()
    {
        instance = this;
        btnCloseFailed.onClick.AddListener(ClosePanel);
    }

    public void ClosePanel()
    {
        this.gameObject.SetActive(false);
    }
}
