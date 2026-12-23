using UnityEngine;

using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Xml;
using UnityEngine.SceneManagement;
using System.Linq;

public class InitScript : MonoBehaviour
{
    public static InitScript Instance;
    public static bool FirstTime;
    public static int Lifes;
    public static int CapOfLife = 5;
    public static float RestLifeTimer;
    public static string DateOfExit;
    public static DateTime today;
    public static DateTime DateOfRestLife;
    public static string timeForReps;
    public float TotalTimeForRestLifeHours = 0;
    public float TotalTimeForRestLifeMin = 30;
    public float TotalTimeForRestLifeSec = 60;
    [Header("FOR TIME INFINITY LIVE")]
    public float TotalTimeForInfinityLifeHours = 0;
    public float TotalTimeForInfinityLifeMin = 30;
    public float TotalTimeForInfinityLifeSec = 60;
    public static float RestInfinityLifeTimer;
    [Header("FOR TIME SPIN")]
    public float TotalTimeForSpinHours = 0;
    public float TotalTimeForSpinMin = 30;
    public float TotalTimeForSpinSec = 60;
    public static float RestSpinTimer;
    public void Awake()
    {
        Instance = this;

#if UNITY_INAPPS

			gameObject.AddComponent<UnityInAppsIntegration>();
#endif
        RestLifeTimer = PlayerPrefs.GetFloat("RestLifeTimer");
        RestInfinityLifeTimer = PlayerPrefs.GetFloat("RestInfinityLifeTimer");
        RestSpinTimer = PlayerPrefs.GetFloat("RestSpinTimer");
        DateOfExit = PlayerPrefs.GetString("DateOfExit", "");
        Lifes = PlayerPrefs.GetInt("Lifes");

        if (PlayerPrefs.GetInt("Lauched") == 0)
        {    //First lauching
            FirstTime = true;
            Lifes = CapOfLife;
            PlayerPrefs.SetInt("Lifes", Lifes);
            PlayerPrefs.SetInt("Lauched", 1);
            PlayerPrefs.Save();
        }
        TotalTimeForInfinityLifeHours = PlayerPrefs.GetFloat("TotalTimeForInfinityLifeHours", TotalTimeForInfinityLifeHours);
        TotalTimeForInfinityLifeMin = PlayerPrefs.GetFloat("TotalTimeForInfinityLifeMin", TotalTimeForInfinityLifeMin);
    }

    void Start()
    {
        Application.targetFrameRate = 60;

    }

    public float TotalTimeForInfinityLifeHoursCurrent
    {
        get { return TotalTimeForInfinityLifeHours; }
        set { TotalTimeForInfinityLifeHours = value; }
    }
    public float TotalTimeForInfinityLifeMinCurrent
    {
        get { return TotalTimeForInfinityLifeMin; }
        set { TotalTimeForInfinityLifeMin = value; }
    }

    public void SetCurrentHours(float hoursCurrent)
    {
        TotalTimeForInfinityLifeHours += hoursCurrent;
        PlayerPrefs.SetFloat("TotalTimeForInfinityLifeHours", TotalTimeForInfinityLifeHours);
    }
    public void SetCurrentMin(float minCurrent)
    {
        TotalTimeForInfinityLifeMin += minCurrent;
        PlayerPrefs.SetFloat("TotalTimeForInfinityLifeMin", TotalTimeForInfinityLifeMin);
    }


    public void RestoreLifes()
    {
        Lifes = CapOfLife;
        PlayerPrefs.SetInt("Lifes", Lifes);
        PlayerPrefs.Save();
    }
    public void AddLife(int count)
    {
        Lifes += count;
        if (Lifes > CapOfLife)
            Lifes = CapOfLife;
        PlayerPrefs.SetInt("Lifes", Lifes);
        PlayerPrefs.Save();
    }

    public int GetLife()
    {
        if (Lifes > CapOfLife)
        {
            Lifes = CapOfLife;
            PlayerPrefs.SetInt("Lifes", Lifes);
            PlayerPrefs.Save();
        }
        return Lifes;
    }

    public void SpendLife(int count)
    {
        if (Lifes >= CapOfLife)
        {
            DateOfExit = DateTime.Now.ToString();
        }
        if (Lifes > 0)
        {
            Lifes -= count;
            PlayerPrefs.SetInt("Lifes", Lifes);
            PlayerPrefs.Save();
        }
        else
        {

        }
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            if (RestLifeTimer > 0)
            {
                PlayerPrefs.SetFloat("RestLifeTimer", RestLifeTimer);
            }
            if(RestInfinityLifeTimer > 0)
            {
                PlayerPrefs.SetFloat("RestInfinityLifeTimer", RestInfinityLifeTimer);
            }
            if(RestSpinTimer > 0)
            {
                PlayerPrefs.SetFloat("RestSpinTimer", RestSpinTimer);
            }
            PlayerPrefs.SetInt("Lifes", Lifes);
            PlayerPrefs.SetString("DateOfExit", DateTime.Now.ToString());
            PlayerPrefs.Save();
        }
    }




    void OnDisable()
    {
        PlayerPrefs.SetFloat("RestInfinityLifeTimer", RestInfinityLifeTimer);
        PlayerPrefs.SetFloat("RestLifeTimer", RestLifeTimer);
        PlayerPrefs.SetFloat("RestSpinTimer", RestSpinTimer);
        PlayerPrefs.SetInt("Lifes", Lifes);
        if (SceneManager.GetActiveScene() != SceneManager.GetSceneByName("game"))
            PlayerPrefs.SetString("DateOfExit", DateTime.Now.ToString());
        PlayerPrefs.Save();
    }
}

