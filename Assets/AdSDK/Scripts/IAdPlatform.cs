using System;

public abstract class IAdPlatform
{
    /* 调起侧边栏 */
    public abstract void NavigateToScene(Action onSuccess, Action<string> onFail);

    /* 激励视频广告 */
    public abstract void ShowRewardedVideoAd(string adId, Action onSuccess, Action<string> onFail);

    /* 插屏广告；onClosed 在广告关闭或本次未能展示时回调，保证业务流程不会被卡住 */
    public abstract void ShowInterstitialAd(string adId, Action onClosed);

    /** 游戏分享 */
    public abstract void ShareGame(Action<bool> callBack);
}