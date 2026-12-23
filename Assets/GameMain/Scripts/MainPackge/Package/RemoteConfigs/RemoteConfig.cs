using SDKs.RemoteCfg;
using UnityEngine;

public class RemoteConfig : RemoteConfigSDK
{
    // 远程配置已移除（Firebase 已删除），以下为本地默认值：
    public int LevelShowAds = 5;
    public int LevelShowRate = 5;
    public float TimeWaitLoadingFirstTime = 5f;
    public int ads_interval = 25;
    public bool resume_ads = true;
    public bool rating_popup = true;
    public bool show_open_ads = true;
    public bool show_open_ads_first_open = false;

    // End load remote config and process the final config
    public override void EndLoad(bool isNew = false)
    {
        if (loaded)
        {
            return;
        }
        base.EndLoad(isNew);
        GlobalConfig.GetOrCreate().SetUpBase();
        LevelLoader.Instance.StartLoadOpenApp();
        IronSourceManager.Instance.Init();
    }
}
