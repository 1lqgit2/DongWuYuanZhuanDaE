using UnityEngine;
using System.Collections;
using System;
using UnityEngine.UI;
//using InitScriptName;
using TMPro;
public class LifeAddCounter : MonoBehaviour
{
    public TextMeshProUGUI text_Time;
    public TextMeshProUGUI text_Life;
    public TextMeshProUGUI text_Time_Poup;
    public TextMeshProUGUI text_Life_Poup;
    static float TimeLeft;
    float TotalTimeForRestLife = 30f * 60;  //8 minutes for restore life 15f
    bool startTimer;
    DateTime templateTime;
    // Use this for initialization
    void Awake()
    {
        TotalTimeForRestLife = InitScript.Instance.TotalTimeForRestLifeHours * 60 * 60 + InitScript.Instance.TotalTimeForRestLifeMin * 60 + InitScript.Instance.TotalTimeForRestLifeSec;
    }

    bool CheckPassedTime()
    {
        if (InitScript.DateOfExit == "" || InitScript.DateOfExit == default(DateTime).ToString())
            InitScript.DateOfExit = DateTime.Now.ToString();

        DateTime dateOfExit = DateTime.Parse(InitScript.DateOfExit);
        if (DateTime.Now.Subtract(dateOfExit).TotalSeconds > TotalTimeForRestLife * (InitScript.CapOfLife - InitScript.Lifes))
        {
            InitScript.Instance.RestoreLifes();
            InitScript.RestLifeTimer = 0;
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
        if (InitScript.RestLifeTimer <= 0)
            ResetTimer();
        InitScript.RestLifeTimer -= tick;
        if (InitScript.RestLifeTimer <= 1 && InitScript.Lifes < InitScript.CapOfLife)
        {
            InitScript.Instance.AddLife(1);
            ResetTimer();
        }
        if (InitScript.Lifes >= InitScript.CapOfLife)
        {
            ResetTimer();
            startTimer = false;
        }
        //		}
    }

    void ResetTimer()
    {
        InitScript.RestLifeTimer = TotalTimeForRestLife;
        PlayerPrefs.SetFloat("RestLifeTimer", TotalTimeForRestLife);
    }

    // Update is called once per frame
    void Update()
    {
        text_Life.text = "" + InitScript.Instance.GetLife();
        text_Life_Poup.text = "" + InitScript.Instance.GetLife();
        if (!startTimer && DateTime.Now.Subtract(DateTime.Now).Days == 0)
        {
            InitScript.DateOfRestLife = DateTime.Now;
            if (InitScript.Lifes < InitScript.CapOfLife)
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
            if (InitScript.Lifes < InitScript.CapOfLife)
            {
                if (InitScript.Instance.TotalTimeForRestLifeHours > 0)
                {
                    int hours = Mathf.FloorToInt(InitScript.RestLifeTimer / 3600);
                    int minutes = Mathf.FloorToInt((InitScript.RestLifeTimer - hours * 3600) / 60);
                    int seconds = Mathf.FloorToInt((InitScript.RestLifeTimer - hours * 3600) - minutes * 60);

                    text_Time.enabled = true;
                    text_Time.text = "" + string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds);
                    text_Time_Poup.text = "" + string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds);
                }
                else
                {
                    int minutes = Mathf.FloorToInt(InitScript.RestLifeTimer / 60F);
                    int seconds = Mathf.FloorToInt(InitScript.RestLifeTimer - minutes * 60);

                    text_Time.enabled = true;
                    text_Time.text = "" + string.Format("{0:00}:{1:00}", minutes, seconds);
                    text_Time_Poup.text = "" + string.Format("{0:00}:{1:00}", minutes, seconds);
                }
                InitScript.timeForReps = text_Time.text;
               
            }
            else
            {
                text_Time.text = "已满";
                text_Time_Poup.text = "已满";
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
      
    }
}
