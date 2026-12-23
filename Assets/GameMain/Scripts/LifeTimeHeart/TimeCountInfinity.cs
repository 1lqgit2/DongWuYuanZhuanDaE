using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class TimeCountInfinity : MonoBehaviour
{
    public TextMeshProUGUI text_Time;
    public TextMeshProUGUI text_Time_Poup;
    static float TimeLeft;
    float TotalTimeForInfinityLife = 30f * 60;  //8 minutes for restore life 15f
    bool startTimer;
    DateTime templateTime;
    // Use this for initialization
    void Awake()
    {
        TotalTimeForInfinityLife = InitScript.Instance.TotalTimeForInfinityLifeHoursCurrent * 60 * 60 + InitScript.Instance.TotalTimeForInfinityLifeMinCurrent * 60 + InitScript.Instance.TotalTimeForInfinityLifeSec;
    }

    bool CheckPassedTime()
    {
  
        if (InitScript.DateOfExit == "" || InitScript.DateOfExit == default(DateTime).ToString())
            InitScript.DateOfExit = DateTime.Now.ToString();

        DateTime dateOfExit = DateTime.Parse(InitScript.DateOfExit);
        if (DateTime.Now.Subtract(dateOfExit).TotalSeconds > TotalTimeForInfinityLife )
        {
            ConstrainsProperty.TimeInfinity = 0;
            InitScript.RestInfinityLifeTimer = 0;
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
        if (InitScript.RestInfinityLifeTimer <= 0)
            ResetTimer();
        InitScript.RestInfinityLifeTimer -= tick;
        if (InitScript.RestInfinityLifeTimer <= 1)
        {
            ConstrainsProperty.TimeInfinity = 0;
            ResetTimer();
        }
        if (ConstrainsProperty.TimeInfinity == 0)
        {
            ResetTimer();
            startTimer = false;
        }
       
    }

    void ResetTimer()
    {
        InitScript.RestInfinityLifeTimer = TotalTimeForInfinityLife;
        PlayerPrefs.SetFloat("RestInfinityLifeTimer", TotalTimeForInfinityLife);
    }

    // Update is called once per frame
    void Update()
    {
        if (!startTimer && DateTime.Now.Subtract(DateTime.Now).Days == 0)
        {
            InitScript.DateOfRestLife = DateTime.Now;
            if (ConstrainsProperty.TimeInfinity == 1)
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
            if (ConstrainsProperty.TimeInfinity == 1)
            {
                if (InitScript.Instance.TotalTimeForInfinityLifeHours > 0)
                {
                    int hours = Mathf.FloorToInt(InitScript.RestInfinityLifeTimer / 3600);
                    int minutes = Mathf.FloorToInt((InitScript.RestInfinityLifeTimer - hours * 3600) / 60);
                    int seconds = Mathf.FloorToInt((InitScript.RestInfinityLifeTimer - hours * 3600) - minutes * 60);

                    text_Time.enabled = true;
                    text_Time.text = "" + string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds);
                    text_Time_Poup.text = "" + string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds);
                }
                else
                {
                    int minutes = Mathf.FloorToInt(InitScript.RestInfinityLifeTimer / 60F);
                    int seconds = Mathf.FloorToInt(InitScript.RestInfinityLifeTimer - minutes * 60);

                    text_Time.enabled = true;
                    text_Time.text = "" + string.Format("{0:00}:{1:00}", minutes, seconds);
                    text_Time_Poup.text = "" + string.Format("{0:00}:{1:00}", minutes, seconds);
                }
                InitScript.timeForReps = text_Time.text;
                //				//	text.text = "+1 in \n " + Mathf.FloorToInt( MainMenu.RestLifeTimer/60f) + ":" + Mathf.RoundToInt( (MainMenu.RestLifeTimer/60f - Mathf.FloorToInt( MainMenu.RestLifeTimer/60f))*60f);
            }
            else
            {
                ItemsGameMenu.Instance.ActiveLivesInfinity();
                this.gameObject.SetActive(false);
            }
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
        //print(InitScript.DateOfExit);

    }
}
