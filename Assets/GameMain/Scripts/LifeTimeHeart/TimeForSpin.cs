using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class TimeForSpin : MonoBehaviour
{
    public TextMeshProUGUI text_Time;
    public TextMeshProUGUI text_TimeBtnHome;
    public TextMeshProUGUI text_TimeBtnIn;
   // static float TimeLeft;
    float TotalTimeForSpinTime = 30f * 60;  //8 minutes for restore life 15f
    bool startTimer;
   // DateTime templateTime;
    // Use this for initialization
    void Awake()
    {
        TotalTimeForSpinTime = InitScript.Instance.TotalTimeForSpinHours * 60 * 60 + InitScript.Instance.TotalTimeForSpinMin * 60 + InitScript.Instance.TotalTimeForSpinSec;
    }

    bool CheckPassedTime()
    {

        if (InitScript.DateOfExit == "" || InitScript.DateOfExit == default(DateTime).ToString())
            InitScript.DateOfExit = DateTime.Now.ToString();
        DateTime dateOfExit = DateTime.Parse(InitScript.DateOfExit);
        if (DateTime.Now.Subtract(dateOfExit).TotalSeconds > TotalTimeForSpinTime)
        {
            ConstrainsProperty.CurrentSpin = 1;
            InitScript.RestSpinTimer = 0;
            return false;    ///we dont need lifes
		}
        else
        {
            TimeCount((float)DateTime.Now.Subtract(dateOfExit).TotalSeconds);
            return true;     ///we need lifes
		}
    }

    void TimeCount(float tick)
    {
        if (InitScript.RestSpinTimer <= 0)
            ResetTimer();
        InitScript.RestSpinTimer -= tick;
        if (InitScript.RestSpinTimer <= 1)
        {
            ConstrainsProperty.CurrentSpin = 1;
            ResetTimer();
        }
        if (ConstrainsProperty.CurrentSpin == 1)
        {
            ResetTimer();
            startTimer = false;
        }

    }

    void ResetTimer()
    {
        InitScript.RestSpinTimer = TotalTimeForSpinTime;
        PlayerPrefs.SetFloat("RestSpinTimer", TotalTimeForSpinTime);
    }

    // Update is called once per frame
    void Update()
    {
        if (!startTimer && DateTime.Now.Subtract(DateTime.Now).Days == 0)
        {
            InitScript.DateOfRestLife = DateTime.Now;
            if (ConstrainsProperty.CurrentSpin == 0)
            {
                if (CheckPassedTime())
                {
                    startTimer = true;
                }
            }
        }


        if (startTimer)
            TimeCount(Time.deltaTime);

        if (gameObject.activeSelf)
        {
            if (ConstrainsProperty.CurrentSpin == 0)
            {
                if (InitScript.Instance.TotalTimeForSpinHours > 0)
                {
                    int hours = Mathf.FloorToInt(InitScript.RestSpinTimer / 3600);
                    int minutes = Mathf.FloorToInt((InitScript.RestSpinTimer - hours * 3600) / 60);
                    int seconds = Mathf.FloorToInt((InitScript.RestSpinTimer - hours * 3600) - minutes * 60);
                    //  text_Time.enabled = true;
                    if (text_Time.gameObject.activeInHierarchy)
                    {
                        text_Time.text = "" + string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds);
                    }
                    if (text_TimeBtnHome.gameObject.activeInHierarchy)
                    {
                        text_TimeBtnHome.text = "" + string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds);
                    }
                    if (text_TimeBtnIn.gameObject.activeInHierarchy)
                    {
                        text_TimeBtnIn.text = "" + string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds);
                    }
                   
                }
                else
                {
                    int minutes = Mathf.FloorToInt(InitScript.RestSpinTimer / 60F);
                    int seconds = Mathf.FloorToInt(InitScript.RestSpinTimer - minutes * 60);
                    // text_Time.enabled = true;
                    if (text_Time.gameObject.activeInHierarchy)
                    {
                        text_Time.text = "" + string.Format("{0:00}:{1:00}", minutes, seconds);
                    }
                    if (text_TimeBtnHome.gameObject.activeInHierarchy)
                    {
                        text_TimeBtnHome.text = "" + string.Format("{0:00}:{1:00}", minutes, seconds);
                    }
                    if (text_TimeBtnIn.gameObject.activeInHierarchy)
                    {
                        text_TimeBtnIn.text = "" + string.Format("{0:00}:{1:00}", minutes, seconds);
                    }
                }
                InitScript.timeForReps = text_Time.text;
                
            }
          //  else
          //  {
            //    ItemsGameMenu.Instance.ActiveLivesInfinity();
           //     this.gameObject.SetActive(false);
           // }
        }
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            InitScript.DateOfExit = DateTime.Now.ToString();
        }
        else
        {
            startTimer = false;
        }
    }

    void OnEnable()
    {
        startTimer = false;
    }

    private void OnDisable()
    {
        InitScript.DateOfExit = DateTime.Now.ToString();
    }

    void OnApplicationQuit()  //1.4  
    {
        InitScript.DateOfExit = DateTime.Now.ToString();
     
    }
}
