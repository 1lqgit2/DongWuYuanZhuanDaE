using System;
using UnityEngine;

/// <summary>
/// 原 Unity IAP（Google Play / App Store 内购）已移除，只保留抖音小游戏平台（无内购通道）。
/// 保留类名、序列化字段和公开方法，避免 InitScene 组件引用和商店 UI 编译报错；
/// 现在商店只展示本地默认价格，点击购买会直接走失败提示，不再发起任何支付。
/// </summary>
public class IAPController : MonoBehaviour
{
    public static IAPController instance;
    public IAPScriptObjectAble iAPScriptObjectAble;
    public IAPScriptObjectAble iAPScriptObjectAbleIOS;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(instance);
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        InitializePurchasing();
    }

    public void InitializePurchasing()
    {
        Debug.Log("[内购] Unity IAP 已移除（仅保留抖音小游戏平台），内购不可用");
    }

    private IAPItem GetItem(int index)
    {
        IAPScriptObjectAble data = iAPScriptObjectAble != null ? iAPScriptObjectAble : iAPScriptObjectAbleIOS;
        if (data == null || data.iAPData == null || data.iAPData.iAPItems == null
            || index < 0 || index >= data.iAPData.iAPItems.Length)
        {
            return null;
        }
        return data.iAPData.iAPItems[index];
    }

    public string GetPriceString(string id, int index)
    {
        IAPItem item = GetItem(index);
        return item != null ? item.valueUsd + " $" : "";
    }

    public decimal GetPriceProduct(string id, int index)
    {
        IAPItem item = GetItem(index);
        return item != null ? (decimal)item.valueUsd : 0m;
    }

    public string GetPriceCurrencyCode(string id)
    {
        return "USD";
    }

    public void BuyCurrencyIAP(int index, string productId, int valueCurrency, Action<int, string, int> callback = null)
    {
        Debug.LogWarning("[内购] 当前平台（抖音小游戏）不支持内购，已取消购买：" + productId);
        if (ShopCurrencyPanel.instance != null)
        {
            ShopCurrencyPanel.instance.PurchaseFailed();
        }
    }

    public void RestorePurchases()
    {
        if (NotifyPanel.Instance != null)
        {
            NotifyPanel.Instance.ShowNotify("当前平台不支持内购恢复。");
        }
    }
}
