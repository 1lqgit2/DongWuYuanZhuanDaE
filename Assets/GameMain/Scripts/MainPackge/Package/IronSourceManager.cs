using System;
using System.Collections;
using UnityEngine;
using TandTBrothers.Utils;

/// <summary>
/// 游戏内广告统一入口。
/// 原实现基于 IronSource（含 Adjust / AppsFlyer / Firebase 埋点），现已全部移除，
/// 改为只调用抖音小游戏广告（AdSDK 的 AdManager / TikTokPlatform）。
/// 类名和方法签名保持不变，游戏里原有的广告按钮、面板调用无需改动。
/// </summary>
public class IronSourceManager : SingletonMono<IronSourceManager>
{
    private const string TAG = "[广告]";
    private const string KeyRemovedInterstitialAds = "iron_source_manager_removed_interstitial_ads";

    private bool _inited;
    private bool _isWaitInter;
    private Action _onRewardedComplete;
    private Action _onInterstitialClosed;

    /// <summary>
    /// 初始化（幂等）。抖音广告平台由 AdSDK.AdManager 自己负责创建，这里只做日志。
    /// </summary>
    public void Init()
    {
        if (_inited)
        {
            return;
        }
        _inited = true;

        if (AdManager.Instance == null)
        {
            Debug.LogError(TAG + " 场景里没有 AdManager，抖音广告无法播放（请确认 InitScene 中有 AdManager 或使用自动创建）");
            return;
        }
        Debug.Log(TAG + " 游戏内广告已切换到抖音平台");
    }

    // ---------------------------------------------------------------------
    // 插屏
    // ---------------------------------------------------------------------

    /// <summary>按 RemoteConfig.ads_interval 控制间隔的插屏（原逻辑保留）</summary>
    public void ShowInterWaitTime(Action onInterstitialClosed = null, Action<ShowAdsResult> showAdsResult = null, string where = null)
    {
        if (_isWaitInter)
        {
            onInterstitialClosed?.Invoke();
        }
        else
        {
            _isWaitInter = true;
            ShowInterstitialAd(onInterstitialClosed, showAdsResult, where);
            StartCoroutine(WaitTimeInter());
        }
    }

    private IEnumerator WaitTimeInter()
    {
        float interval = RemoteConfig.Instance != null ? RemoteConfig.Instance.ads_interval : 25f;
        yield return new WaitForSeconds(interval);
        _isWaitInter = false;
    }

    public void ShowInterstitialAd(Action onInterstitialClosed = null, Action<ShowAdsResult> showAdsResult = null,
        string where = "", int level = 0, bool isReward = false)
    {
        if (!isReward && (ConstrainsProperty.IsAdmin || ConstrainsProperty.IsNoShowAds))
        {
            onInterstitialClosed?.Invoke();
            return;
        }

        if (IsRemovedInterstitialAds())
        {
            showAdsResult?.Invoke(ShowAdsResult.RemovedInterstitial);
            onInterstitialClosed?.Invoke();
            return;
        }

#if UNITY_EDITOR
        // 编辑器里没有真实抖音广告，直接当播放完成，便于调试游戏流程
        Debug.Log(TAG + " 编辑器环境：模拟插屏广告关闭");
        AnalyticHelper.LogEvent(StringUtility.ad_inter_show);
        onInterstitialClosed?.Invoke();
        showAdsResult?.Invoke(ShowAdsResult.Success);
#else
        if (AdManager.Instance == null)
        {
            Debug.LogError(TAG + " 场景里没有 AdManager，无法播放插屏广告");
            showAdsResult?.Invoke(ShowAdsResult.AdsNotAvailable);
            onInterstitialClosed?.Invoke();
            return;
        }

        _onInterstitialClosed = onInterstitialClosed;
        try
        {
            AnalyticHelper.LogEvent(LOG_AD.iad_request);
            ConstrainsProperty.TotalAdsInter++;
            showAdsResult?.Invoke(ShowAdsResult.Success);
            AnalyticHelper.LogEvent(LOG_AD.iad_success);
            AnalyticHelper.LogEvent(StringUtility.ad_inter_show);
            // 抖音插屏是异步的：广告真正关闭（或本次被频率限制跳过/加载失败）时再回调业务流程
            AdManager.Instance.ShowInterstitialAd(InvokeInterstitialClosed);
        }
        catch (Exception e)
        {
            Debug.LogError(TAG + " 播放插屏异常：" + e.Message);
            _onInterstitialClosed = null;
            showAdsResult?.Invoke(ShowAdsResult.AdsNotAvailable);
            onInterstitialClosed?.Invoke();
        }
#endif
    }

    /// <summary>插屏关闭（或未展示）后回调一次并清空，避免重复触发</summary>
    private void InvokeInterstitialClosed()
    {
        var cb = _onInterstitialClosed;
        _onInterstitialClosed = null;
        try
        {
            cb?.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError(TAG + " 插屏关闭回调异常：" + e);
        }
    }

    /// <summary>抖音小游戏没有同步查询插屏是否就绪的接口，统一认为可调用（实际由 TikTokPlatform 内部判断频率并跳过）</summary>
    public bool IsInterstitialAdsAvailable()
    {
        return AdManager.Instance != null;
    }

    // ---------------------------------------------------------------------
    // 激励视频
    // ---------------------------------------------------------------------

    /// <param name="onRewardedComplete">完整看完时回调，发放奖励</param>
    /// <param name="showAdsResult">开始展示 / 失败结果</param>
    public void ShowRewardedAds(Action onRewardedComplete, Action<ShowAdsResult> showAdsResult = null,
        string where = "", int level = 0, bool showRewardInstead = true)
    {
        // 后台/管理员开关：直接发放（保持原逻辑）
        if (ConstrainsProperty.IsAdmin)
        {
            onRewardedComplete?.Invoke();
            showAdsResult?.Invoke(ShowAdsResult.Success);
            return;
        }

#if UNITY_EDITOR
        // 编辑器里没有真实抖音广告，直接当观看完成，便于调试游戏流程
        Debug.Log(TAG + " 编辑器环境：模拟激励视频观看完成，直接发放奖励");
        ConstrainsProperty.TotalAdsReward++;
        AnalyticHelper.LogEvent(LOG_AD.rad_complete);
        onRewardedComplete?.Invoke();
        showAdsResult?.Invoke(ShowAdsResult.Success);
#else
        if (AdManager.Instance == null)
        {
            Debug.LogError(TAG + " 场景里没有 AdManager，无法播放激励视频");
            AnalyticHelper.LogEvent(LOG_AD.rad_not_availiable);
            showAdsResult?.Invoke(ShowAdsResult.AdsNotAvailable);
            return;
        }

        AnalyticHelper.LogEvent(LOG_AD.rad_request);
        _onRewardedComplete = onRewardedComplete;

        try
        {
            AdManager.Instance.ShowRewardedVideoAd(
                () =>
                {
                    var complete = _onRewardedComplete;
                    _onRewardedComplete = null;
                    ConstrainsProperty.TotalAdsReward++;
                    AnalyticHelper.LogEvent(LOG_AD.rad_complete);
                    AnalyticHelper.LogEvent(StringUtility.ads_reward_complete);
                    complete?.Invoke();
                },
                error =>
                {
                    _onRewardedComplete = null;
                    Debug.LogWarning(TAG + " 激励视频未完成：" + error);
                    AnalyticHelper.LogEvent(LOG_AD.rad_not_availiable);
                    showAdsResult?.Invoke(ShowAdsResult.AdsNotAvailable);
                });
        }
        catch (Exception e)
        {
            Debug.LogError(TAG + " 播放激励异常：" + e.Message);
            _onRewardedComplete = null;
            showAdsResult?.Invoke(ShowAdsResult.AdsNotAvailable);
            return;
        }

        showAdsResult?.Invoke(ShowAdsResult.Success);
        AnalyticHelper.LogEvent(StringUtility.ads_reward_show_success);
#endif
    }

    /// <summary>抖音激励视频由 TikTokPlatform 预创建实例，这里只保证平台已就绪</summary>
    public bool IsRewardedVideoAvailable()
    {
        return AdManager.Instance != null;
    }

    // ---------------------------------------------------------------------
    // 去广告 / Banner（抖音小游戏暂未接入 Banner，保留空实现供旧调用）
    // ---------------------------------------------------------------------

    public void SetRemoveInterstitialAds(int flag)
    {
        PlayerPrefs.SetInt(KeyRemovedInterstitialAds, flag);
    }

    public bool IsRemovedInterstitialAds()
    {
        if (!PlayerPrefs.HasKey(KeyRemovedInterstitialAds))
        {
            return false;
        }
        return PlayerPrefs.GetInt(KeyRemovedInterstitialAds) == 1;
    }

    public void LoadBanner()
    {
        // 抖音小游戏未接入 Banner 广告，空实现
    }

    public void RemoveBanner()
    {
        // 抖音小游戏未接入 Banner 广告，空实现
    }

    public void ReturnAOA()
    {
        // 原来用于恢复 App Open 广告状态，GoogleMobileAds 移除后无需处理
    }
}

public enum ShowAdsResult
{
    OfferWallNotAvailable,
    AdsNotAvailable,
    RemovedInterstitial,
    Success
}
