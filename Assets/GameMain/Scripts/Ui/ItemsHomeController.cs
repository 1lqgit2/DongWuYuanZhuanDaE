using UnityEngine;
using System.Collections;
using System;
using UnityEngine.UI;
using TMPro;

public class ItemsHomeController : MonoBehaviour
{
 
   // public Button btnShowGemsCurentcy;
    public Button btnShowCoinCurentcy;
    public Button btnShowReLives;
    public Button btnSetting;
    public GameObject iconAddLives;
    public RefillHearth refillHearth;
    public GameObject poupHertText;
    public Image heartIconPoup;
    public Sprite heartInfinity;
    public Sprite heart;
    private void Awake()
    {
       // btnShowGemsCurentcy.onClick.AddListener(ShowShopCurentcy);
        btnShowCoinCurentcy.onClick.AddListener(ShowShopCurentcy);
        btnShowReLives.onClick.AddListener(ShowReFillLives);
        btnSetting.onClick.AddListener(ShowSetting);
    }
    // Start is called before the first frame update
    void Start()
    {

        if (InitScript.Lifes < InitScript.CapOfLife)
        {
            iconAddLives.SetActive(true);
        }
    }
    private void Update()
    {
        SetPoupHeartInfinity();
    }
    public void SetPoupHeartInfinity()
    {
        if(ConstrainsProperty.TimeInfinity == 1)
        {
            poupHertText.SetActive(false);
            heartIconPoup.sprite = heartInfinity;
        }
        else
        {
            poupHertText.SetActive(true);
            heartIconPoup.sprite = heart;
        }
        if (InitScript.Lifes < InitScript.CapOfLife)
        {
            iconAddLives.SetActive(true);
        }
        else
        {
            iconAddLives.SetActive(false);
        }
    }

    public void ShowReFillLives()
    {
        if (InitScript.Lifes < InitScript.CapOfLife)
        {
            SoundManager.Instance.PlayEffect(SoundList.main_button);
            Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
            refillHearth.gameObject.SetActive(true);
        }
    }

    public void ShowShopCurentcy()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        CommonUI.Instance.OpenShop();
    }
    public void ShowSetting()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        MainUiManager.instance.ShowSetting();
    }

    public void ShowBtnSetting()
    {
        btnSetting.gameObject.SetActive(true);
    }

    public void HideBtnSetting()
    {
        btnSetting.gameObject.SetActive(false);
    }
}
