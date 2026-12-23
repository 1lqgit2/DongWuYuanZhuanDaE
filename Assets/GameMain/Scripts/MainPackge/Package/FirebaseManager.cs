using System;
using UnityEngine;
using TandTBrothers.Utils;

/// <summary>
/// Firebase 已从工程中移除（只保留抖音平台）。
/// 这个类保留原名和序列化字段，是为了不破坏 InitScene 里已挂载的组件引用；
/// 现在它只负责用本地默认值启动 RemoteConfig 流程。
/// </summary>
public class FirebaseManager : SingletonMono<FirebaseManager>
{
    public FirebaseMessage firebaseMessage;
    public bool enableFirebaseAnalytic = true;
    public float remoteConfigFetchTimeExpire = 0;

    public delegate void CheckFibase(bool ready);
    public event CheckFibase onInitialized;

    public enum FirebaseStatus
    {
        INIT,
        READY,
        FAILED
    }
    public static FirebaseStatus firebaseStatus = FirebaseStatus.READY;

    public static Action<bool> onCheckFirebaseDependencyFinish;

    public bool IsFirebaseAnalyticInitSuccess
    {
        get { return false; }
    }

    public void Init()
    {
        Debug.Log("[配置] Firebase 已移除，直接使用 RemoteConfig 本地默认值");
        firebaseStatus = FirebaseStatus.READY;

        if (RemoteConfig.Instance != null)
        {
            RemoteConfig.Instance.InitRemoteConfig(false);
        }

        onCheckFirebaseDependencyFinish?.Invoke(true);
        onInitialized?.Invoke(true);
    }

    public void LogEvent(string eventName)
    {
#if UNITY_EDITOR
        Debug.Log("Event: " + eventName);
#endif
    }
}
