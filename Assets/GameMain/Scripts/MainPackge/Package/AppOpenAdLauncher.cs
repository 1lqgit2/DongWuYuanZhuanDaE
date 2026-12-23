using TandTBrothers.Utils;

/// <summary>
/// Google Mobile Ads 的 App Open 广告已移除（只保留抖音平台）。
/// 保留类名以兼容 InitScene 里的组件引用，不再做任何广告加载。
/// </summary>
public class AppOpenAdLauncher : SingletonMono<AppOpenAdLauncher>
{
    public void LoadAoA()
    {
    }
}
