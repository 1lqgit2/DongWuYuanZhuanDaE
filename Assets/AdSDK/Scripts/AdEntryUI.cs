using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// AdSDK 入口按钮（运行时自动创建的一块常驻 HUD 画布，不依赖具体场景）：
///  - 侧边栏按钮：Resources/广告奖励与侧边栏按钮设计.png      → cebian.Show()   打开 Resources/cebianPanel
///  - 广告奖励按钮：Resources/广告奖励与侧边栏按钮设计 (3).png → AdConfirm.Show() 打开 Resources/AdConfirm
/// 按钮位置/大小改下面的常量即可（参考分辨率 720x1280，与 AdConfirm 的 CanvasScaler 一致）。
/// </summary>
public class AdEntryUI : MonoBehaviour
{
    private const string SidebarSpriteName = "广告奖励与侧边栏按钮设计";
    private const string RewardSpriteName = "广告奖励与侧边栏按钮设计 (3)";

    // 广告奖励入口对应的奖励：与 Resources/AdConfirm 预制体上「添加金币 / 100」的数值保持一致
    private const int RewardCoins = 100;

    // 画布排序值：低于 AdConfirm 预制体自带 Canvas 的 999，保证确认弹窗盖在入口按钮上面
    private const int SortingOrder = 10;
    private static readonly Vector2 ReferenceResolution = new Vector2(720f, 1280f);

    // 关卡场景（UI.prefab，同为 720x1280 等比）里：顶部 HUD 占 yTop 0..174，
    // 目标物品条（最多 7 张卡）占 yTop 175..306，棋盘 yTop 314..1015，
    // 底部道具栏的 4 个按钮占 x 29..695 / yTop 1024..1174。
    // 唯一始终空闲的是底部道具栏下方那条紫色底边（yTop 1176..1280），两个入口都放在这里，不压任何 HUD。

    // 侧边栏入口：左下角（rect yTop 1174..1266，正好在道具按钮下方）
    private static readonly Vector2 SidebarAnchor = new Vector2(0f, 0f);
    private static readonly Vector2 SidebarOffset = new Vector2(58f, 60f);
    private const float SidebarSize = 92f;

    // 广告奖励入口：右下角。素材 200x200 里可见胶囊只在 x 22..178 / y 58..131，
    // 所以按钮本体用方形放图，点击区单独按可见胶囊裁出来，透明留白不会挡住别的东西。
    private static readonly Vector2 RewardAnchor = new Vector2(1f, 0f);
    private static readonly Vector2 RewardOffset = new Vector2(-94f, 64f);
    private const float RewardSize = 150f;
    // 可见胶囊占整张图的比例：宽 78%、高 36.5%，视觉中心比图片中心高 2.75%
    private static readonly Vector2 RewardHitSize = new Vector2(0.78f, 0.365f);
    private const float RewardHitOffsetY = 0.0275f;

    private static AdEntryUI instance;
    private static EventSystem fallbackEventSystem;

    /// <summary>入口画布节点，cebianPanel 这类不带 Canvas 的弹窗挂在它下面</summary>
    public static Transform CanvasRoot { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (instance != null)
        {
            return;
        }

        var go = new GameObject("AdEntryCanvas");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<AdEntryUI>();
        instance.Build();

        SceneManager.sceneLoaded += OnSceneLoaded;
        RefreshEventSystem();
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RefreshEventSystem();
    }

    private void Build()
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = SortingOrder;

        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = ReferenceResolution;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0f;

        gameObject.AddComponent<GraphicRaycaster>();
        CanvasRoot = transform;

        CreateEntryButton("Btn_Sidebar", SidebarSpriteName, SidebarAnchor, SidebarOffset, SidebarSize, Vector2.zero, 0f, OnSidebarClick);
        CreateEntryButton("Btn_AdReward", RewardSpriteName, RewardAnchor, RewardOffset, RewardSize,
            RewardHitSize * RewardSize, RewardHitOffsetY * RewardSize, OnRewardClick);
    }

    /// <param name="hitSize">零向量表示整块 RectTransform 都可点；非零则只在这块子区域接收点击（用于裁掉图片透明留白）</param>
    private Button CreateEntryButton(string name, string spriteName, Vector2 anchor, Vector2 offset, float size,
        Vector2 hitSize, float hitOffsetY, UnityAction onClick)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(transform, false);
        rt.localScale = Vector3.one;
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = offset;
        rt.sizeDelta = new Vector2(size, size);

        bool hasHitArea = hitSize.x > 0f && hitSize.y > 0f;

        var image = go.AddComponent<Image>();
        image.sprite = LoadSprite(spriteName);
        image.preserveAspect = true;
        image.raycastTarget = !hasHitArea;

        var button = go.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(onClick);

        if (hasHitArea)
        {
            // 透明的点击区子节点：只覆盖图片可见部分，事件冒泡回父节点上的 Button
            var hitGo = new GameObject("HitArea", typeof(RectTransform));
            var hitRt = (RectTransform)hitGo.transform;
            hitRt.SetParent(rt, false);
            hitRt.localScale = Vector3.one;
            hitRt.anchorMin = hitRt.anchorMax = new Vector2(0.5f, 0.5f);
            hitRt.pivot = new Vector2(0.5f, 0.5f);
            hitRt.anchoredPosition = new Vector2(0f, hitOffsetY);
            hitRt.sizeDelta = hitSize;

            var hitImage = hitGo.AddComponent<Image>();
            hitImage.color = new Color(0f, 0f, 0f, 0f);
            hitImage.raycastTarget = true;
        }

        return button;
    }

    private static Sprite LoadSprite(string spriteName)
    {
        Sprite sprite = Resources.Load<Sprite>(spriteName);
        if (sprite != null)
        {
            return sprite;
        }

        // 兜底：图片不是 Sprite 导入类型时，用贴图临时生成一张 Sprite
        Texture2D texture = Resources.Load<Texture2D>(spriteName);
        if (texture != null)
        {
            return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
        }

        Debug.LogError($"[广告] 入口按钮图片未找到：Resources/{spriteName}");
        return null;
    }

    private static void OnSidebarClick()
    {
        cebian.Show();
    }

    private static void OnRewardClick()
    {
        // AdConfirm 在编辑器中直接回调，真机上等抖音激励视频看完（OnClose.ended=true）才回调；
        // 回调里统一发放「添加金币 100」奖励
        AdConfirm.Show(GrantAdReward);
    }

    /// <summary>激励视频观看完成后发放对应奖励</summary>
    private static void GrantAdReward()
    {
        if (CoinManager.Instance == null)
        {
            Debug.LogWarning("[广告] CoinManager 尚未初始化，金币奖励未发放");
            return;
        }

        CoinManager.Instance.AddCoins(RewardCoins);
        Debug.Log($"[广告] 激励视频观看完成，发放金币 {RewardCoins}，当前金币：{CoinManager.Instance.Coins}");
    }

    // ---------------------------------------------------------------------
    // EventSystem 兜底：
    // InitScene 场景里没有 EventSystem，MainMenu / Level 场景自带一个。
    // 有现成的就用场景里的，没有就自己建一个常驻的，避免按钮点不动或多 EventSystem 警告。
    // ---------------------------------------------------------------------
    private static void RefreshEventSystem()
    {
        EventSystem other = null;
        foreach (EventSystem es in FindObjectsOfType<EventSystem>())
        {
            if (es != fallbackEventSystem)
            {
                other = es;
                break;
            }
        }

        if (other != null)
        {
            if (fallbackEventSystem != null)
            {
                Destroy(fallbackEventSystem.gameObject);
                fallbackEventSystem = null;
            }
            return;
        }

        if (fallbackEventSystem == null)
        {
            var go = new GameObject("AdEntryEventSystem");
            DontDestroyOnLoad(go);
            fallbackEventSystem = go.AddComponent<EventSystem>();
            go.AddComponent<StandaloneInputModule>();
        }
    }
}
