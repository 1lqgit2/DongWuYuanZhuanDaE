using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
public class HomeMenuManager : MonoBehaviour
{
    public static HomeMenuManager instance;

    public Button btnPlay;
    public SettingPanel settingPanelNew;
    public Button btnSetting;
    private void Awake()
    {
        btnPlay.onClick.AddListener(PlayButton);
        btnSetting.onClick.AddListener(ShowSetting);
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ShowSetting()
    {
        settingPanelNew.Click_Settings();
    }
    public void PlayButton()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        Time.timeScale = 1;
    }
    //  SoundManager.Instance.PlayEffect(SoundList.sound_block_blockchoose_sfx);
    //Vibrator.Vibrate(DataManager.Instance.dataMapScriptable.vibrateTimeBtnADR, DataManager.Instance.dataMapScriptable.vibrateTimeBtnIOS);
    // SoundManager.Instance.PlayBGM(SoundList.sound_block_bg_music_sfx);
    //CoinManager.Instance.Coins >= ballSkinData.cost
}
