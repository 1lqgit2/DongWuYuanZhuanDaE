using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public float timeTracking;
    public float timeRemaining;
    public bool timerIsRunning = false;
    public TextMeshProUGUI timeText;
    private bool dropAlpha;
    public TMP_FontAsset standFont;
    public TMP_FontAsset freezeFont;
    public TMP_FontAsset extraTimeFont;
    public TMP_FontAsset timeOutFont;
    [SerializeField] TimeDataScriptable timeGamePlay;
    private bool isExtraTime;
    void Awake() 
    {
        timeRemaining = Random.Range(timeGamePlay.levelTime[ConstrainsProperty.Level - 1].timeMin, timeGamePlay.levelTime[ConstrainsProperty.Level - 1].timeMax);
        timeTracking = timeRemaining;
    }
    private void Start()
    {
        //timeText.alpha = 0;
        timerIsRunning = true;
        timeText = timeText.GetComponent<TextMeshProUGUI>();
    }
    void Update()
    {
        if (timerIsRunning && !GameManager.instance.clockPowerup)
        {
            if (timeRemaining > 0 && !isExtraTime)
            {
                timeRemaining -= Time.deltaTime;
                DisplayTime(timeRemaining);
            }
            else if(timeRemaining <= 0)
            {
                SoundManager.Instance.StopBGM();
                timeRemaining = 0;
                timerIsRunning = false;
                GameManager.instance.gameOver = true;
                ItemsRewardData.Instance.isReward = false;
               // LevelLosePanel.instance.PlayLoseVfx(true);
                LevelLosePanel.instance.ShowIsTimeUpGameover();
            }
            
        }
        else
        {
            timeRemaining -= 0;
            GameManager.instance.clockPowerupTimeRemaining -= Time.deltaTime;
            if (GameManager.instance.clockPowerupTimeRemaining <= 0 )
            {           
                SupportButtonsManager.instance.freezeFx.SetActive(false);
                GameManager.instance.clockPowerup = false;
                
            }
           
        }
        if(timeRemaining <= 59)
        {
            timeText.font = timeOutFont;
            FlasTimeText();
        }
        if (isExtraTime)
        {          
            timeRemaining ++;      //Time.deltaTime;
            DisplayTime(timeRemaining);
            FlasTimeText();          
        }
    }

    public void FlasTimeText()
    {
        if(timeText.alpha > 0 && dropAlpha)
        {
            timeText.alpha -= Time.deltaTime;
        }
        if(timeText.alpha <= 0)
        {
            dropAlpha = false;
        }
        if (!dropAlpha)
        {
            timeText.alpha += Time.deltaTime;
        }
        if(timeText.alpha >= 1)
        {
            dropAlpha = true;
        }
    }

    void DisplayTime(float timeToDisplay)
    {
        timeToDisplay += 1;
        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);
        timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void SetTextFreeze()
    {
        timeText.alpha = 1;
        StartCoroutine(DelayFreezeText());
    }
    public void SetTextExtraTime()
    {
        timeText.alpha = 1;
        StartCoroutine(DelayExtraText());
    }

    IEnumerator DelayFreezeText()
    {
        timeText.font = freezeFont;
        yield return new WaitForSecondsRealtime(15f);
        timeText.font = standFont;
    }

    IEnumerator DelayExtraText()
    {
        timeText.font = extraTimeFont;
        isExtraTime = true;
        yield return new WaitForSecondsRealtime(1f);
        isExtraTime = false;
        timeText.alpha = 1;
        timeText.font = standFont;
    }
}
