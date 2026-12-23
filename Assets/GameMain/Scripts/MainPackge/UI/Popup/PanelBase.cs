using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class PanelBase : MonoBehaviour
{

    [HideInInspector] public bool isOpen = false;
    public CanvasGroup canvasGroup;

    /// <summary>
    /// Initialize all UI.
    /// </summary>
    public virtual void UIReset()
    {
        canvasGroup.DOFade(0f, 0f);
        canvasGroup.transform.DOScale(0.95f, 0f);
    }

    /// <summary>
    /// Data settings
    /// </summary>
    public virtual void SetData()
    {
    }


    /// <summary>
    /// Open panel
    /// </summary>
    public virtual void Open()
    {
        if (isOpen) return;
        isOpen = true;
        gameObject.SetActive(true);
       // SoundManager.Instance.PlayEffect(SoundList.sound_common_btn_in);
       // Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
       // CommonUI.Instance.HideBtnSetting();      
        CommonUI.Instance.ShowHidePanel(false, canvasGroup);
    }

    /// <summary>
    /// Back
    /// </summary>
    public virtual void Back()
    {
    }


    /// <summary>
    /// Close panel
    /// </summary>
    public virtual void Close()
    {

        if (!isOpen) return;
        isOpen = false;
        gameObject.SetActive(false);
        SoundManager.Instance.PlayEffect(SoundList.sound_common_btn_close);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
       // CommonUI.Instance.ShowBtnSetting();
        //if (brick.breaker.PlayManager.Instance != null)
        //{
        //    brick.breaker.SoundManager.Instance.PlayEffect(brick.breaker.SoundList.sound_common_btn_close);
        //    brick.breaker.PlayManager.Instance.panelBase = null;
        //    (brick.breaker.PlayManager.Instance.currentBase as brick.breaker.CtrHome).SetHomeUI(true, canvasGroup);
        //}
        CommonUI.Instance.ShowHidePanel(true, canvasGroup);
    }

#if UNITY_ANDROID
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("CloseBackey");
            Close();
        }
    }
#endif
}

