using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 侧边栏奖励弹窗（Resources/cebianPanel）
/// </summary>
public class cebian : MonoBehaviour
{
    private const string PrefabPath = "cebianPanel";
    private static cebian instance;

    //前往按钮
    public Button btn_Go;
    //关闭按钮
    [SerializeField] private Button btn_Close;

    private void Start()
    {
        //检查是否支持侧边栏功能
        //CheckSideBarSupport();
        BindButtons();
    }

    /// <summary>
    /// 打开侧边栏弹窗（Resources/cebianPanel）
    /// </summary>
    public static void Show()
    {
        if (instance == null)
        {
            GameObject prefab = Resources.Load<GameObject>(PrefabPath);
            if (prefab == null)
            {
                Debug.LogError("cebianPanel 预制体未找到，请确保其位于 Resources 文件夹中。");
                return;
            }

            GameObject panel = Instantiate(prefab);
            panel.name = PrefabPath;

            // cebianPanel 预制体自身没有 Canvas，必须挂到画布下才能显示并接收点击
            Transform parent = AdEntryUI.CanvasRoot;
            if (parent == null)
            {
                Canvas canvas = FindObjectOfType<Canvas>();
                if (canvas != null)
                {
                    parent = canvas.transform;
                }
            }

            if (parent != null)
            {
                panel.transform.SetParent(parent, false);
            }
            else
            {
                Debug.LogWarning("cebianPanel 未找到可用的 Canvas，弹窗可能无法显示。");
            }

            instance = panel.GetComponent<cebian>();
            if (instance == null)
            {
                // 预制体上没有挂脚本，运行时补上
                instance = panel.AddComponent<cebian>();
            }

            // AddComponent 之后 Start 还没执行，这里先把按钮绑定好
            instance.BindButtons();
        }

        instance.gameObject.SetActive(true);
        instance.transform.SetAsLastSibling();
    }

    /// <summary>
    /// 关闭侧边栏弹窗
    /// </summary>
    public void OnClose()
    {
        gameObject.SetActive(false);
    }

    private void BindButtons()
    {
        if (btn_Go == null) btn_Go = FindButton(transform, "go");
        if (btn_Close == null) btn_Close = FindButton(transform, "close");

        if (btn_Go != null)
        {
            btn_Go.onClick.RemoveListener(NavigateToSideBar);
            btn_Go.onClick.AddListener(NavigateToSideBar);
        }
        else
        {
            Debug.LogWarning("cebianPanel 中未找到 go 按钮");
        }

        if (btn_Close != null)
        {
            btn_Close.onClick.RemoveListener(OnClose);
            btn_Close.onClick.AddListener(OnClose);
        }
        else
        {
            Debug.LogWarning("cebianPanel 中未找到 close 按钮");
        }
    }

    private static Button FindButton(Transform root, string buttonName)
    {
        Button[] buttons = root.GetComponentsInChildren<Button>(true);
        foreach (Button button in buttons)
        {
            if (button.name == buttonName)
            {
                return button;
            }
        }
        return null;
    }

    /// <summary>
    /// 跳转到抖音侧边栏（对应「前往侧边栏」go 按钮）
    /// </summary>
    public void NavigateToSideBar()
    {
        // 侧边栏跳转与其它广告/平台能力统一从 AdManager 走（AdManager.NavigateToScene → IAdPlatform.NavigateToScene → TikTokPlatform）
        if (AdManager.Instance == null)
        {
            Debug.LogWarning("[侧边栏] 场景里没有 AdManager，无法跳转侧边栏");
            return;
        }

        Debug.Log("[侧边栏] 请求跳转到抖音侧边栏");
        AdManager.Instance.NavigateToScene(() =>
        {
            Debug.Log("[侧边栏] 跳转成功");
            OnClose();
        }, errMsg =>
        {
            Debug.LogWarning($"[侧边栏] 跳转失败：{errMsg}（请确认宿主版本支持侧边栏能力且后台已开启）");
        });
    }
}
