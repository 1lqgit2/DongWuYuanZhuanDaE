using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class PausePanel : MonoBehaviour
{
    public Button btnResume;
    public Button btnHome;
    public Button btnSetting;
    public Button btnClose;
    public GameObject modelTest;
    public Button btnPlayTest;
    public Button btnNextLvl;
    private void Awake()
    {
        btnResume.onClick.AddListener(ButtonResume);
        btnHome.onClick.AddListener(ButtonGoHome);
        btnSetting.onClick.AddListener(ButtonGoSettings);
        btnClose.onClick.AddListener(ButtonClose);
        btnPlayTest.onClick.AddListener(PlayModelTest);
        btnNextLvl.onClick.AddListener(NextLvlTest);
        if (ConstrainsProperty.ModelTest == 1)
        {
            modelTest.SetActive(true);
        }
        else
        {
            modelTest.SetActive(false);
        }
    }

    public void PlayModelTest()
    {
        LevelManager.instance.ResetDataLevel();
        LevelLoader.Instance.LoadGamePlay(true);
    }

    public void NextLvlTest()
    {
        ConstrainsProperty.Level++;
        LevelManager.instance.ResetDataLevel();
        LevelLoader.Instance.LoadGamePlay(true);
    }

    public void ButtonGoHome()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        LevelLosePanel.instance.PanelQuitLevelActive();
    }
    public void ButtonResume()
    {
        GameManager.instance.isPoup = false;
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        InGameUiManager.instance.ResumeGame();
    }
    public void ButtonGoSettings()
    {        
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        MainUiManager.instance.ShowSetting();
    }

    public void ButtonClose()
    {
        GameManager.instance.isPoup = false;
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        InGameUiManager.gameIsPause = false;
        InGameUiManager.instance.timer.timerIsRunning = true;
        this.gameObject.SetActive(false);
    }

  
}
