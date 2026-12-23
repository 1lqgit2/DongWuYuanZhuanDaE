using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TandTBrothers.Utils;
using AMSDK.Utility;

public class GlobalConfig : SingletonMono<GlobalConfig>
{ 

    [SerializeField] FpsHelper fpsHelper = default;
    private float _valueScreen = ((float)1920 / (float)1080);
    public float valueCurrentScreen;
    public float valueReduceScreen;
   
    protected override void Awake()
    {
        base.Awake();
        //SetUpBase();
    }

    /// <summary>
    /// 获取 GlobalConfig 实例，场景中没有挂载时自动创建一个（兜底，避免启动流程空引用）
    /// </summary>
    public static GlobalConfig GetOrCreate()
    {
        var instance = Instance;
        if (instance == null)
        {
            var go = new GameObject("GlobalConfig");
            instance = go.AddComponent<GlobalConfig>();
        }
        return instance;
    }

    public void SetUpBase()
    {
        Debug.Log("Value Screen " + _valueScreen);
        //valueCurrentScreen = ((float)Screen.height / (float)Screen.width)/_valueScreen;
        //valueReduceScreen = _valueScreen/((float)Screen.height / (float)Screen.width);
        Input.multiTouchEnabled = false;
        valueCurrentScreen = (float)1920/(float)Screen.height;
        valueReduceScreen = (float)Screen.height/(float)1920 ;
#if UNITY_EDITOR
        Debug.unityLogger.logEnabled = true;
#else
        Debug.unityLogger.logEnabled = false;
#endif
       
        ConstrainsProperty.IsAdmin = false;
        //ConstrainsProperty.Level = 5;
        //ConstrainsProperty.LevelShow = 5;
        //ConstrainsProperty.IsFinishTutorial = true;
#if UNITY_EDITOR
        if (fpsHelper != null)
        {
            fpsHelper.gameObject.SetActive(true);
        }
#endif
        //LevelLoader.Instance.LoadMenu();
    }

}

[System.Serializable]
public class UpdateLevelByCoin
{
    public int level;
    public int valueCoin;
}

[System.Serializable]
public class MapShow
{
    public string mapName;
    public Sprite sprtMapLoading;
    public Sprite sprtMapIncaditor;
}
