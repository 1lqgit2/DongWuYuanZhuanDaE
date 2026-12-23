using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using TandTBrothers.Utils;
using System;

public class CorfirmPanel : SingletonMono<CorfirmPanel>
{
    public GameObject contentShow;
    public TextMeshProUGUI textContent;
    public Button btnCorfirm;
    public Button btnCancel;
    public Action<bool> onCallBack; 

    private void Start()
    {
        btnCorfirm.onClick.AddListener(OnBtnCorfirm);
        btnCancel.onClick.AddListener(OnBtnCancel);
    }

    public void ShowCorfirm(string content, Action<bool> onCallBack)
    {
        this.onCallBack = onCallBack;
        contentShow.SetActive(true);
        textContent.text = content;
    }

    private void OnBtnCorfirm()
    {
        onCallBack.Invoke(true);
        Close();
    }

    private void OnBtnCancel()
    {
        onCallBack.Invoke(false);
        Close();
    }

    private void Close()
    {
        contentShow.SetActive(false);
    }
}
