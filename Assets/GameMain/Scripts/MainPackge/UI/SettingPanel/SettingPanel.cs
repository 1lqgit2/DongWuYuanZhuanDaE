using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : MonoBehaviour
{
    public Button btnReview;
    public Button btnSettingDim;
    public Button btnLockScreen;
    public Button btnRestore;
    public Button btnClose;
    public RectTransform panelSetting;
    bool isOpenSetting = false;
    public GameObject lockScreen;
    float posOpenY = 740f;
    float posCloseY = -1500f;

    private void Awake()
    {
        btnSettingDim.onClick.AddListener(Click_Settings);
        btnLockScreen.onClick.AddListener(Click_Settings);
        btnClose.onClick.AddListener(Click_Settings);
        btnRestore.onClick.AddListener(Click_Restore);
        btnReview.onClick.AddListener(Click_Review);

    }

    public void Click_Settings()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);      
        if (!isOpenSetting)
        {
            btnSettingDim.gameObject.SetActive(true);
            btnSettingDim.image.DOFade(1f, 0.2f);


            isOpenSetting = true;
            panelSetting.DOAnchorPosY(posOpenY, 0.2f).SetEase(Ease.InOutCubic);
         
        }
        else
        {
            isOpenSetting = false;
            panelSetting.DOAnchorPosY(posCloseY, 0.2f).SetEase(Ease.OutCubic);          
            

            btnSettingDim.image.DOFade(0f, 0.2f).OnComplete(() => { btnSettingDim.gameObject.SetActive(false); });

        }

        lockScreen.SetActive(isOpenSetting);
        
    }



    public void Click_Restore()
    {
        SoundManager.Instance.PlayEffect(SoundList.sound_common_btn_in);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
    }

    public void Click_Review()
    {
        Application.OpenURL(Data.url_app);
        SoundManager.Instance.PlayEffect(SoundList.sound_common_btn_in);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
    }

}
