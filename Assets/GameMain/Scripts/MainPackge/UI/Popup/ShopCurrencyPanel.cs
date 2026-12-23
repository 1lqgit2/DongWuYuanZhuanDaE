using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;
using UnityEngine.UI;

public class ShopCurrencyPanel : MonoBehaviour
{
    public static ShopCurrencyPanel instance;

    public GameObject panelPurchaseSuccess;
    public GameObject panelPurchaseFailed;
    public Button btnCloseSuccess;
    public Button btnCloseFailed;
    [SerializeField] OverlayPanel overlayPanel;

    [SerializeField]
    private Text[] txtCurrency;
    [SerializeField]
    private Text[] txtUsd;
    private void Awake()
    {
        instance = this;
        btnCloseSuccess.onClick.AddListener(ClosePanelPurchaseSuccess);
        btnCloseFailed.onClick.AddListener(ClosePanelPurchaseFailed);
    }


    private void SetUpValue()
    {
        for (int i = 0; i < 3; i++)
        {
#if UNITY_IOS
            txtCurrency[i].text = IAPController.instance.iAPScriptObjectAbleIOS.iAPData.iAPItems[i].valueCurrency.ToString();
            txtUsd[i].text = IAPController.instance.GetPriceString(IAPController.instance.iAPScriptObjectAbleIOS.iAPData.iAPItems[i].bundleId, i);
#else
            txtCurrency[i].text = IAPController.instance.iAPScriptObjectAble.iAPData.iAPItems[i].valueCurrency.ToString();
            txtUsd[i].text = IAPController.instance.GetPriceString(IAPController.instance.iAPScriptObjectAble.iAPData.iAPItems[i].bundleId, i);
#endif
        }
    }

    public void OnBtnBuyItem(int index)
    {
        overlayPanel.gameObject.SetActive(true);
#if UNITY_IOS
        IAPController.instance.BuyCurrencyIAP(index,IAPController.instance.iAPScriptObjectAbleIOS.iAPData.iAPItems[index].bundleId, IAPController.instance.iAPScriptObjectAbleIOS.iAPData.iAPItems[index].valueCurrency,PurchaseSuccess);
#else
        IAPController.instance.BuyCurrencyIAP(index, IAPController.instance.iAPScriptObjectAble.iAPData.iAPItems[index].bundleId, IAPController.instance.iAPScriptObjectAble.iAPData.iAPItems[index].valueCurrency, PurchaseSuccess);
#endif
    }
    public void PurchaseSuccess(int index, string idPurchase, int value)
    {
        ItemsRewardData.Instance.id_Pack = index;
        ConstrainsProperty.IdActiveIap = 1;
        overlayPanel.gameObject.SetActive(false);
        panelPurchaseSuccess.SetActive(true);
        switch (index)
        {
            case 0:
                // OFF ADS HERE
                CoinManager.Instance.AddCoins(500);
                ItemsSupportData.Instance.AddFreezeItems(1);
                ItemsSupportData.Instance.AddReturnItems(1);
                ItemsSupportData.Instance.AddStopPowerItems(1);
                ItemsSupportData.Instance.AddSuggestItems(1);
                ItemsRewardData.Instance.AddUfoBooster(1);
                ItemsRewardData.Instance.AddTimeExtra(1);
                break;
            case 1:
                CoinManager.Instance.AddCoins(500);
                ItemsSupportData.Instance.AddFreezeItems(1);
                ItemsSupportData.Instance.AddReturnItems(1);
                ItemsSupportData.Instance.AddStopPowerItems(1);
                ItemsSupportData.Instance.AddSuggestItems(1);
                ItemsRewardData.Instance.AddUfoBooster(1);
                ItemsRewardData.Instance.AddTimeExtra(1);
                InitScript.Instance.SetCurrentHours(1);
                ConstrainsProperty.LiveInfinityStatus = 1;
                break;
            case 2:
                CoinManager.Instance.AddCoins(1000);
                ItemsSupportData.Instance.AddFreezeItems(2);
                ItemsSupportData.Instance.AddReturnItems(2);
                ItemsSupportData.Instance.AddStopPowerItems(2);
                ItemsSupportData.Instance.AddSuggestItems(2);
                ItemsRewardData.Instance.AddUfoBooster(2);
                ItemsRewardData.Instance.AddTimeExtra(2);
                InitScript.Instance.SetCurrentHours(3);
                ConstrainsProperty.LiveInfinityStatus = 1;
                break;
            case 3:
                CoinManager.Instance.AddCoins(2500);
                ItemsSupportData.Instance.AddFreezeItems(6);
                ItemsSupportData.Instance.AddReturnItems(6);
                ItemsSupportData.Instance.AddStopPowerItems(6);
                ItemsSupportData.Instance.AddSuggestItems(6);
                ItemsRewardData.Instance.AddUfoBooster(6);
                ItemsRewardData.Instance.AddTimeExtra(6);
                InitScript.Instance.SetCurrentHours(6);
                ConstrainsProperty.LiveInfinityStatus = 1;
                break;
            case 4:
                CoinManager.Instance.AddCoins(5000);
                ItemsSupportData.Instance.AddFreezeItems(12);
                ItemsSupportData.Instance.AddReturnItems(12);
                ItemsSupportData.Instance.AddStopPowerItems(12);
                ItemsSupportData.Instance.AddSuggestItems(12);
                ItemsRewardData.Instance.AddUfoBooster(12);
                ItemsRewardData.Instance.AddTimeExtra(12);
                InitScript.Instance.SetCurrentHours(12);
                ConstrainsProperty.LiveInfinityStatus = 1;
                break;
            case 5:
                CoinManager.Instance.AddCoins(8000);
                ItemsSupportData.Instance.AddFreezeItems(24);
                ItemsSupportData.Instance.AddReturnItems(24);
                ItemsSupportData.Instance.AddStopPowerItems(24);
                ItemsSupportData.Instance.AddSuggestItems(24);
                ItemsRewardData.Instance.AddUfoBooster(24);
                ItemsRewardData.Instance.AddTimeExtra(24);
                InitScript.Instance.SetCurrentHours(24);
                ConstrainsProperty.LiveInfinityStatus = 1;
                break;

        }
        PlayerPrefs.SetInt(StringUtility.KeyNumerBuyIap + idPurchase, PlayerPrefs.GetInt(StringUtility.KeyNumerBuyIap + idPurchase, 0) + 1);
    }



    public void PurchaseFailed()
    {
        OverlayPanel.instance.gameObject.SetActive(false);
        panelPurchaseFailed.SetActive(true);
    }

    public void ClosePanelPurchaseSuccess()
    {
        panelPurchaseSuccess.SetActive(false);       
    }
    public void ClosePanelPurchaseFailed()
    {
        panelPurchaseFailed.SetActive(false);
    }

 
}

