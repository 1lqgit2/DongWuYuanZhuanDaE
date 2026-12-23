using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
public class ConstrainsProperty
{
    public static string KeyCurrentReward = "CurrentReward";
    public static string KeyPlayerNoAds = "PlayerNoAds";
    public static string KeyPlayerNotifycation = "PlayerNotifycation";
    public static int layerDefault = 0;
    public static int layerTuto = 9;
    public static int layerItem = 7;
    public static float CurrencyBonusEndGame = 10;
    public static float CurrencyInGame;
    public static bool isToolMode;
    private Dictionary<string, object> eventParams = new Dictionary<string, object>();


    public static string GetStreamingPath()
    {
        string _path = "file://" + Application.streamingAssetsPath + "/";
        // string _path = Application.dataPath + "/StreamingAssets/";
#if UNITY_ANDROID && !UNITY_EDITOR
		_path = "jar:file://" + Application.dataPath + "!/assets/";
#elif UNITY_IOS && !UNITY_EDITOR
		_path = "file://" + Application.dataPath + "/Raw/";
#endif
        return _path;
    }

    public static string GetPersistentPath()
    {
        string _path = Application.persistentDataPath + "/";
#if UNITY_ANDROID && !UNITY_EDITOR
		_path = Application.persistentDataPath + "/";
#elif UNITY_IOS && !UNITY_EDITOR
		_path = Application.persistentDataPath + "/";
#endif
        return _path;
    }


    public static void SetLayerRecursively(GameObject go, int layerNumber)
    {
        foreach (Transform trans in go.GetComponentsInChildren<Transform>(true))
        {
            trans.gameObject.layer = layerNumber;
        }
    }

    public static bool IsAdmin
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyAdmin, 0) == 1;
        }
        set
        {
            if (value)
            {
                PlayerPrefs.SetInt(StringUtility.KeyAdmin, 1);
               
            }
            else
            {
                PlayerPrefs.SetInt(StringUtility.KeyAdmin, 0);
              
            }
        }
    }


    public static bool IsMusicOn()
    {
        return PlayerPrefs.GetInt(StringUtility.KeyMusic, 0) == 0;
    }

    public static bool IsVibrateOn()
    {
        return PlayerPrefs.GetInt(StringUtility.KeyVibrate, 0) == 0;
    }

    public static int Level
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyLevel, 1);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.KeyLevel, value);
        }
    }
    public static int UfoBoosterOn
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyHeart, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.KeyHeart, value);
        }
    }
    public static int ClockOn
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyClock, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.KeyClock, value);
        }
    }




    public static int Magnet
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyMagnet, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.KeyMagnet, value);
        }
    }
    public static int Undo
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyUndo, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.KeyUndo, value);
        }
    }
    public static int Freeze
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyFreeze, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.KeyFreeze, value);
        }
    }
    public static int PowerBolt
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyPowerBolt, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.KeyPowerBolt, value);
        }
    }
    public static int ButtonZoo
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyButtonZoo, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.KeyButtonZoo, value);
        }
    }
    public static int ButtonBuildZoo
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyBuildAnimals, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.KeyBuildAnimals, value);
        }
    }
    public static int ZooToHomeToturial
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyHomeZoo, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.KeyHomeZoo, value);
        }
    }

    public static int SpinToturial
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyTutorialSpin, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.KeyTutorialSpin, value);
        }
    }
    public static int CountItems
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyHandToturial, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.KeyHandToturial, value);
        }
    }


    public static int LevelShow
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyLevelShow, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.KeyLevelShow, value);
         
        }
    }

    public static int AnimalId
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.keyanimal, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.keyanimal, value);
        }
    }
    public static int GroupId
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.keygroupanimal, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.keygroupanimal, value);
        }
    }
    public static int MissionZooIndex
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.keyzooC, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.keyzooC, value);
        }
    }
    public static int IndexMaxZoo
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.keyzooD, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.keyzooD, value);
        }
    }
    public static int firtZoo
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.keyzooE, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.keyzooE, value);
        }
    }
    public static int BuildZooIndex
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.keyzooF, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.keyzooF, value);
        }
    }
    public static int ToturialBuildZoo
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.keyzooG, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.keyzooG, value);
        }
    }

    public static int IdActiveIap
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.keyiapactive, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.keyiapactive, value);
        }
    }

    public static int IndexImageColect
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.keyzooH, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.keyzooH, value);
        }
    }
    public static int StarReward
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.keyzooJ, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.keyzooJ, value);
        }
    }
    public static int CollectReward
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.keyzooK, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.keyzooK, value);
        }
    }
    public static int AnimalReward
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.keyzooL, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.keyzooL, value);
        }
    }
    public static int CurrentSpin
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.keyzooM, 1);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.keyzooM, value);
        }
    }
    public static int TimeInfinity
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.keyzooN, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.keyzooN, value);
        }
    }

    public static int LiveInfinityStatus
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.keylivesinfinity, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.keylivesinfinity, value);
        }
    }

    public static int StatusHeathInfinity
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.keystatusheath, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.keystatusheath, value);
        }
    }


    public static int ModelTest
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.keyzooO, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.keyzooO, value);
       
       }
    }
  
    public static int IdBoyDog
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.indexBoyDog, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.indexBoyDog, value);
        }
    }



    public static int BestScore
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyBestScore, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.KeyBestScore, value);
        }
    }

    public static string Name
    {
        get
        {
            return PlayerPrefs.GetString(StringUtility.KeyName, "Player");
        }
        set
        {
            PlayerPrefs.SetString(StringUtility.KeyName, value);
        }
    }


    public static bool IsFinishTutorial
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyTutorial, 0) == 1;
        }
        set
        {
            if (value)
            {
                PlayerPrefs.SetInt(StringUtility.KeyTutorial, 1);
            }
            else
            {
                PlayerPrefs.SetInt(StringUtility.KeyTutorial, 0);
            }
        }
    }

    public static bool IsFinishTutorialHide
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyTutorialHide, 0) == 1;
        }
        set
        {
            if (value)
            {
                PlayerPrefs.SetInt(StringUtility.KeyTutorialHide, 1);
            }
            else
            {
                PlayerPrefs.SetInt(StringUtility.KeyTutorialHide, 0);
            }
        }
    }


    public static int CurrentProgressReward
    {
        get
        {
            return PlayerPrefs.GetInt(KeyCurrentReward, 0);
        }
        set
        {
            PlayerPrefs.SetInt(KeyCurrentReward, value);
        }
    }

    public static int CurrentNumberSpin
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeySpinWheel, 1);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.KeySpinWheel, value);
        }
    }

    public static bool IsPassThisLevel(int level)
    {
        return PlayerPrefs.GetInt(StringUtility.Level + level, 0) == 1;
    }

    public static void PassLevel(int level)
    {
        PlayerPrefs.SetInt(StringUtility.Level + level, 1);
    }

    public static bool IsPlayThisLevel(int level)
    {
        return PlayerPrefs.GetInt(StringUtility.LevelPlay + level, 0) == 1;
    }

    public static void PlayLevel(int level)
    {
        PlayerPrefs.SetInt(StringUtility.LevelPlay + level, 1);
    }


    const string echoServer = "http://google.com";

    [Obsolete]
    public static IEnumerator CheckInternetConnection(Action<bool> syncResult)
    {
        bool result;
        using (var request = UnityWebRequest.Head(echoServer))
        {
            request.timeout = 3;
            yield return request.SendWebRequest();
            result = !request.isNetworkError && !request.isHttpError && request.responseCode == 200;
        }
        syncResult(result);
    }

    public static bool CheckInternetConnection()
    {
        return !(Application.internetReachability == NetworkReachability.NotReachable);
    }

    public static bool IsRated
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyRated, 0) == 1;
        }
        set
        {
            if (value)
            {
                PlayerPrefs.SetInt(StringUtility.KeyRated, 1);
            }
            else
            {
                PlayerPrefs.SetInt(StringUtility.KeyRated, 0);
            }

        }
    }

    public static bool IsShowGDPR
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyShowGDPR, 0) == 1;
        }
        set
        {
            if (value)
            {
                PlayerPrefs.SetInt(StringUtility.KeyShowGDPR, 1);
            }
            else
            {
                PlayerPrefs.SetInt(StringUtility.KeyShowGDPR, 0);
            }

        }
    }

    public static bool IsGDPR
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyGDPR, 0) == 1;
        }
        set
        {
            if (value)
            {
                PlayerPrefs.SetInt(StringUtility.KeyGDPR, 1);
            }
            else
            {
                PlayerPrefs.SetInt(StringUtility.KeyGDPR, 0);
            }

        }
    }

    public static int TotalAdsInter
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.total_interstitial_ads, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.total_interstitial_ads, value);
           
        }
    }

    public static int TotalAdsReward
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.total_rewarded_ads, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.total_rewarded_ads, value);
          
        }
    }

    public static int NumberFailInLevel
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.level_fail + Level, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.level_fail + Level, value);
        }
    }

    public static bool IsPlayFirstTime
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyPlayFirstTime, 0) == 0;
        }
        set
        {
            if (value)
            {
                PlayerPrefs.SetInt(StringUtility.KeyPlayFirstTime, 0);
            }
            else
            {
                PlayerPrefs.SetInt(StringUtility.KeyPlayFirstTime, 1);
            }
        }
    }

    public static bool IsCheckRetention
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyCheckRetention, 0) == 1;
        }
        set
        {
            if (value)
            {
                PlayerPrefs.SetInt(StringUtility.KeyCheckRetention, 1);
            }
            else
            {
                PlayerPrefs.SetInt(StringUtility.KeyCheckRetention, 0);
            }
        }
    }

    public static bool IsCheckThisLevel
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyCheckLevel+Level, 0) == 1;
        }
        set
        {
            if (value)
            {
                PlayerPrefs.SetInt(StringUtility.KeyCheckLevel + Level, 1);
            }
            else
            {
                PlayerPrefs.SetInt(StringUtility.KeyCheckLevel + Level, 0);
            }
        }
    }

    public static int NumberDayPlay
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyNumberDayPlay, 0);
        }
        set
        {
            PlayerPrefs.SetInt(StringUtility.KeyNumberDayPlay, value);
           
        }
    }

    public static bool IsNoShowAds
    {
        get
        {
            return PlayerPrefs.GetInt(StringUtility.KeyPlayerNoAds, 0) == 1;
        }
        set
        {
            if (value)
            {
                PlayerPrefs.SetInt(StringUtility.KeyPlayerNoAds, 1);
            }
            else
            {
                PlayerPrefs.SetInt(StringUtility.KeyPlayerNoAds, 0);
            }
        }
    }

    public static void FinishBuyAds()
    {
        IsNoShowAds = true;
        IronSourceManager.Instance.RemoveBanner();
    }

    public static void SetTimeStartPlay()
    {
        PlayerPrefs.SetString(StringUtility.KeyStartPlay, DateTime.Now.ToString(StringUtility.DateTimeFormat));
    }

    public static DateTime GetDateTimeByString(string str, DateTime def)
    {
        if (!string.IsNullOrEmpty(str))
        {
            try
            {
                return DateTime.Parse(str);
            }
            catch (Exception ex)
            {
                //Debug.Log(ex.ToString());  

            }
        }
        return def;
    }

    public static int GetDayBackToPlay()
    {
        DateTime receivedDate = GetDateTimeByString(PlayerPrefs.GetString(StringUtility.KeyStartPlay, DateTime.Now.ToString(StringUtility.DateTimeFormat)), DateTime.Now);
        int dayDiff = (int)(DateTime.Now - receivedDate.Date).TotalDays;
        return dayDiff;
    }


    public static string GetAppsflyerRevenue(decimal amount)
    {
        decimal val = decimal.Multiply(amount, 0.63m);
        return val.ToString();
    }
}

