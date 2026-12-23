using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class ToturialUi : MonoBehaviour
{
    public static ToturialUi instance;

    public GameObject header_Title;
    public GameObject botoom_Title;
    [Header("MOVE CAMERA")]
    public GameObject zoom_In;
    public GameObject zoom_Out;
    public GameObject move_hand;
    public GameObject move_Arrow;
    public GameObject background_Panel;
    public GameObject background_Base;
    private int idButton = 1;
    [Header("BUTTON SUPPORT")]
    public GameObject manget_Toturial;
    public GameObject undo_Toturial;
    public GameObject freeze_Toturial;
    public GameObject bolt_Toturial;
    [SerializeField] TextMeshProUGUI buttonText;
    private Dictionary<string, object> eventParams = new Dictionary<string, object>();
    private void Awake()
    {
        instance = this;
        if(ConstrainsProperty.Level == 2)
        {
            GameManager.instance.isPoup = true;
            DoPushEventTracking();
        }
        if (ConstrainsProperty.Level == 3 && ConstrainsProperty.Magnet == 0)
        {
            manget_Toturial.SetActive(true);
            DoPushEventTracking();
        }   
        if (ConstrainsProperty.Level == 5 && ConstrainsProperty.Undo == 0)
        {
            undo_Toturial.SetActive(true);
            DoPushEventTracking();
        }   
        if (ConstrainsProperty.Level == 7 && ConstrainsProperty.Freeze == 0)
        {
            freeze_Toturial.SetActive(true);
            DoPushEventTracking();
        }      
        if (ConstrainsProperty.Level == 9 && ConstrainsProperty.PowerBolt == 0)
        {
            bolt_Toturial.SetActive(true);
            DoPushEventTracking();
        }
       
    }

    private void DoPushEventTracking()
    {
        if (!ConstrainsProperty.IsCheckThisLevel)
        {
            eventParams.Clear();
            AnalyticHelper.LogEvent(StringUtility.tutorial_ + ConstrainsProperty.Level, eventParams);
            ConstrainsProperty.IsCheckThisLevel = true;
        }
    }

    private void Start()
    {
        if (ConstrainsProperty.Level == 3 && ConstrainsProperty.Magnet >= 1)
        {
            DisEnable();
        }
        if (ConstrainsProperty.Level == 5 && ConstrainsProperty.Undo >= 1)
        {
            DisEnable();
        }
        if (ConstrainsProperty.Level == 7 && ConstrainsProperty.Freeze >= 1)
        {
            DisEnable();
        }
        if (ConstrainsProperty.Level == 9 && ConstrainsProperty.PowerBolt >= 1)
        {
            DisEnable();
        }
    }

    public void CheckBanerToturial()
    {
        if(ConstrainsProperty.CountItems == 3)
        {
            botoom_Title.SetActive(false);
            header_Title.SetActive(true);
        }
        if (ConstrainsProperty.CountItems == 6)
        {           
            header_Title.SetActive(false);
        }
    }

    public void DisEnable()
    {
        this.gameObject.SetActive(false);
    }

    public void NextToturialCamera()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        if (idButton == 1)
        {
            zoom_In.SetActive(false);
            zoom_Out.SetActive(true);
        }
        if(idButton == 2)
        {
            zoom_Out.SetActive(false);
            move_Arrow.SetActive(true);
            move_hand.SetActive(true);
            buttonText.text = "完成";

        }
        if(idButton == 3)
        {
            move_Arrow.SetActive(false);
            move_hand.SetActive(false);
            background_Base.SetActive(false);
            background_Panel.SetActive(false);
            GameManager.instance.isPoup = false;
            this.gameObject.SetActive(false);
        }
        idButton++;
    }

}
