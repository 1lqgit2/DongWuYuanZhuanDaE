using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 评分弹窗。原实现依赖 Google Play In-App Review（GooglePlayPlugins，已随其它平台 SDK 移除），
/// 现改为抖音小游戏版本：不再请求应用商店评分流程，提交后仅记录已评分并关闭弹窗。
/// 字段名与方法签名保持不变，Prefab 序列化引用与 CommonUI 调用无需改动。
/// </summary>
public class PanelRateUs : MonoBehaviour
{
    public string STORE_APP_ID;
    public GameObject content;
    public GameObject[] starActive;
    public Button btnSubmit;
    public Button btnLater;
    private int _id = 5;

    private void Awake()
    {
        btnLater.onClick.AddListener(OnBtnLater);
        btnSubmit.onClick.AddListener(OnBtnSubmit);
    }

    private void OnBtnLater()
    {
        ConstrainsProperty.IsRated = true;
        ClosePanel();
    }

    private void OnBtnSubmit()
    {
        ConstrainsProperty.IsRated = true;
        // 抖音小游戏没有应用商店评分页，这里只结束评分弹窗流程
        ClosePanel();
    }

    public void Show()
    {
        content.SetActive(true);
        Time.timeScale = 0;
    }

    /// <summary>
    /// 评分流程预加载。抖音平台无商店评分接口，直接回调，保持 CommonUI 的调用顺序不变。
    /// </summary>
    public void CheckLoadReview(Action callBack)
    {
        callBack?.Invoke();
    }

    public void RateStar(int id)
    {
        ResetStar();
        for (int i = 0; i < id; i++)
        {
            starActive[i].SetActive(true);
        }
    }

    private void ResetStar()
    {
        for (int i = 0; i < starActive.Length; i++)
        {
            starActive[i].SetActive(false);
        }
    }

    private void ClosePanel()
    {
        content.SetActive(false);
        gameObject.SetActive(false);
        Time.timeScale = 1;
    }
}
