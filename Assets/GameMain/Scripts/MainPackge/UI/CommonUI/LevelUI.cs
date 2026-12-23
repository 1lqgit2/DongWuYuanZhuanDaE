using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class LevelUI : MonoBehaviour
{
    #region - Exp

    public bool sliderAnim = false;
    public TextMeshProUGUI levelupText;
    public Slider slideExpBar;
    public TextMeshProUGUI textLv;
    public bool isExpAnimation = false;


    private void Awake()
    {
        levelupText.DOFade(0f, 0f);
        slideExpBar.value = Data.PlayerExp / Data.PlayerMaxExp;
        textLv.text = Data.PlayerLevel.ToString();
    }

    public void Show(float addexp = 10)
    {
        gameObject.SetActive(true);
        GetExp(addexp);
    }

    public void Hide()
    {
        levelupText.DOKill();
        levelupText.gameObject.SetActive(false);
        gameObject.SetActive(false);
    }

    public void GetExp(float addexp = 10)
    {
        Debug.Log("addexp : " + addexp);
        //Start experience bar animation
        if (sliderAnim) return;
        sliderAnim = true;


        //Acquisition Experience + Player Experience
        float resultExp = Data.PlayerExp + addexp;

        //if (!World.SoundEffectMute) {
        //    gageAudio.Play();
        //}

        if (resultExp >= Data.PlayerMaxExp)
        {
            //Player Experience + Acquisition Experience> If it is greater than the total player experience
            float rExp = resultExp - Data.PlayerMaxExp;

            slideExpBar.DOValue(1f, 0.5f).SetEase(Ease.Linear).OnComplete(() =>
            {
                sliderAnim = false;

                //LevelUp
                LevelUp();
                //SoundManager.Instance.PlayEffect(Sound.sound_result_sfx_levelup);

                //Regain the remaining experience

                if (rExp == 0)
                {
                    //Debug.Log("There is no experience after leveling up, so proceed to the next");
                    isExpAnimation = false;
                }
                else
                {
                    GetExp(rExp);
                }

                //gageAudio.Stop();

            });
            return;
        }
        else if (resultExp < Data.PlayerMaxExp)
        {
            //Player Experience + Acquisition Experience <If less than the total experience of the player

            slideExpBar.DOValue((float)resultExp / (float)Data.PlayerMaxExp, 0.5f).SetEase(Ease.Linear)
                .OnComplete(() =>
                {
                    sliderAnim = false;
                    isExpAnimation = false;
                });
            Data.PlayerExp = Data.PlayerExp + addexp;
        }
    }

    private void LevelUp()
    {
        //Mission.AccountLevelCount += 1;

       // SoundManager.Instance.PlayEffect(SoundList.sound_result_sfx_levelup);
       // Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        if (!levelupText.gameObject.activeSelf)
        {
            levelupText.gameObject.SetActive(true);
            levelupText.DOFade(1f, 0.25f).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo);
            //levelupFx.SetActive(true);
        }

        Data.PlayerLevel++;
        Data.PlayerExp = 0;

        //Apply UI level up
        slideExpBar.value = 0;
        textLv.text = Data.PlayerLevel.ToString();
    }

    #endregion
}
