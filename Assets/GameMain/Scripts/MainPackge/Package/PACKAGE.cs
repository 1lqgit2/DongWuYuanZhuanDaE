using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PACKAGE : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
    }
    // Start is called before the first frame update
    void Start()
    {
        DoOnMainThread.Instance.Initial();
        //Initial Firebase
        FirebaseManager.Instance.Init();
        //IAPController.instance.InitializePurchasing();
        //Screen.sleepTimeout = SleepTimeout.NeverSleep;
        if (Screen.currentResolution.refreshRate > 60)
        {
            Application.targetFrameRate = Screen.currentResolution.refreshRate;
        }
        else
        {
            Application.targetFrameRate = 60;
        }
    }

}
