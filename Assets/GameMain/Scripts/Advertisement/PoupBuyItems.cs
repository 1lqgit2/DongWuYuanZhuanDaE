using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
public class PoupBuyItems : MonoBehaviour
{

    [Header("POUP BUY ITEMS")]
    public GameObject poup_Suggest;
    public GameObject poup_Return;
    public GameObject poup_Freeze;
    public GameObject poup_Stop;
    [Header("BUTTON BUY USING COIN")]
    [SerializeField] int price_Items;
    public Button btnBuySuggest;
    public Button btnBuyReturn;
    public Button btnBuyFrezzeTime;
    public Button btnBuyStopItems;
    [Header("BUTTON BUY USING ADS")]
    public Button btnAdsSuggest;
    public Button btnAdsReturn;
    public Button btnAdsFrezzeTime;
    public Button btnAdsStopItems;
    [Header("GET ITEMS OBJECT")]
    public GetItemObject _itemSuggest;
    public GetItemObject _itemFreeze;
    public GetItemObject _itemReturn;
    public GetItemObject _itemStop;
    public Transform firstPosItems;
    [SerializeField] int value_Items;
    [SerializeField] int value_Ad_Items;
    [Header("SPAWN VFX")]
    public ParticleSystem spawn_Vfx;
    [Header("SHOP")]
    [SerializeField] TextMeshProUGUI currentCoinText;
    public GameObject fade_Shop;
    public Button btnCloseShop;
    private Dictionary<string, object> eventParams = new Dictionary<string, object>();
    private void Awake()
    {
        btnBuySuggest.onClick.AddListener(BuySuggestItems);
        btnBuyReturn.onClick.AddListener(BuyReturnItems);
        btnBuyFrezzeTime.onClick.AddListener(BuyFreezeTimesItems);
        btnBuyStopItems.onClick.AddListener(BuyStopItems);
        // Reward Button
       btnAdsSuggest.onClick.AddListener(RewardAdsSuggestItems);
       btnAdsReturn.onClick.AddListener(RewardAdsReturnItems);
       btnAdsFrezzeTime.onClick.AddListener(RewardAdsFreezeTimes);
       btnAdsStopItems.onClick.AddListener(RewardAdsStopItems);

       btnCloseShop.onClick.AddListener(CloseShop);
    }

    public void BuySuggestItems() 
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        SupportButtonsManager.instance.CloseBackground();
        poup_Suggest.SetActive(false);
        if(CoinManager.Instance.Coins >= price_Items)
        {
            spawn_Vfx.Play();          
            GetSuggestItems(value_Items, firstPosItems.position);
            CoinManager.Instance.RemoveCoins(price_Items);
            GameManager.instance.isPoup = false;
            eventParams.Clear();
            eventParams.Add(StringUtility.virtual_currency_name, StringUtility.coin);
            eventParams.Add(StringUtility.value, price_Items);
            eventParams.Add(StringUtility.spend_virtual_currency, eventParams);
            GameManager.instance.isPoup = false;
        }
        else
        {           
            fade_Shop.SetActive(true);       
            currentCoinText.text = game.main.Utility.ChangeThousandsSeparator(CoinManager.Instance.Coins);
            MainUiManager.instance.ShowShopCurrency();
        }
    }
    public void RewardAdsSuggestItems() //REWARD ADS *****************************************************************************************************
    {             
        IronSourceManager.Instance.ShowRewardedAds(() =>
        {
            SupportButtonsManager.instance.CloseBackground();
            poup_Suggest.SetActive(false);
            spawn_Vfx.Play();
            GetSuggestItems(value_Ad_Items, firstPosItems.position);
            GameManager.instance.isPoup = false;
          
        }, (result) =>
        {
            switch (result)
            {
                case ShowAdsResult.AdsNotAvailable:
                    // NotifyPanel.Instance.Show();
                    break;
                case ShowAdsResult.RemovedInterstitial:

                    break;
                case ShowAdsResult.Success:

                    break;
            }
        }, "PanelAddSupportItems");
    }
    public void BuyReturnItems()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        SupportButtonsManager.instance.CloseBackground();
        poup_Return.SetActive(false);
        if (CoinManager.Instance.Coins >= price_Items)
        {
            spawn_Vfx.Play();
            GetReturnItems(value_Items, firstPosItems.position);
            CoinManager.Instance.RemoveCoins(price_Items);
            eventParams.Clear();
            eventParams.Add(StringUtility.virtual_currency_name, StringUtility.coin);
            eventParams.Add(StringUtility.value, price_Items);
            eventParams.Add(StringUtility.spend_virtual_currency, eventParams);
            GameManager.instance.isPoup = false;
        }
        else
        {
            fade_Shop.SetActive(true);
            currentCoinText.text = game.main.Utility.ChangeThousandsSeparator(CoinManager.Instance.Coins);
            MainUiManager.instance.ShowShopCurrency();
        }
    }
    public void RewardAdsReturnItems() //REWARD ADS *****************************************************************************************************
    {       
        IronSourceManager.Instance.ShowRewardedAds(() =>
        {
            SupportButtonsManager.instance.CloseBackground();
            poup_Return.SetActive(false);
            spawn_Vfx.Play();
            GetReturnItems(value_Ad_Items, firstPosItems.position);
            GameManager.instance.isPoup = false;
         
        }, (result) =>
        {
            switch (result)
            {
                case ShowAdsResult.AdsNotAvailable:
                    // NotifyPanel.Instance.Show();
                    break;
                case ShowAdsResult.RemovedInterstitial:

                    break;
                case ShowAdsResult.Success:

                    break;
            }
        }, "PanelAddSupportItems");
    }

    public void BuyFreezeTimesItems()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        SupportButtonsManager.instance.CloseBackground();
        poup_Freeze.SetActive(false);
        if (CoinManager.Instance.Coins >= price_Items)
        {
            spawn_Vfx.Play();
            GetFreezeItems(value_Items, firstPosItems.position);
            CoinManager.Instance.RemoveCoins(price_Items);
            eventParams.Clear();
            eventParams.Add(StringUtility.virtual_currency_name, StringUtility.coin);
            eventParams.Add(StringUtility.value, price_Items);
            eventParams.Add(StringUtility.spend_virtual_currency, eventParams);
            GameManager.instance.isPoup = false;
        }
        else
        {
            fade_Shop.SetActive(true);
            currentCoinText.text = game.main.Utility.ChangeThousandsSeparator(CoinManager.Instance.Coins);
            MainUiManager.instance.ShowShopCurrency();
        }
    }
    public void RewardAdsFreezeTimes() //REWARD ADS *****************************************************************************************************
    {     
        IronSourceManager.Instance.ShowRewardedAds(() =>
        {
            SupportButtonsManager.instance.CloseBackground();
            poup_Freeze.SetActive(false);
            spawn_Vfx.Play();
            GetFreezeItems(value_Ad_Items, firstPosItems.position);
            GameManager.instance.isPoup = false;
         
        }, (result) =>
        {
            switch (result)
            {
                case ShowAdsResult.AdsNotAvailable:
                    // NotifyPanel.Instance.Show();
                    break;
                case ShowAdsResult.RemovedInterstitial:

                    break;
                case ShowAdsResult.Success:

                    break;
            }
        }, "PanelAddSupportItems");
    }

    public void BuyStopItems()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        SupportButtonsManager.instance.CloseBackground();
        poup_Stop.SetActive(false);
        if (CoinManager.Instance.Coins >= price_Items)
        {
            spawn_Vfx.Play();
            GetStopItems(value_Items, firstPosItems.position);
            CoinManager.Instance.RemoveCoins(price_Items);
            eventParams.Clear();
            eventParams.Add(StringUtility.virtual_currency_name, StringUtility.coin);
            eventParams.Add(StringUtility.value, price_Items);
            eventParams.Add(StringUtility.spend_virtual_currency, eventParams);
            GameManager.instance.isPoup = false;
        }
        else
        {
            fade_Shop.SetActive(true);
            currentCoinText.text = game.main.Utility.ChangeThousandsSeparator(CoinManager.Instance.Coins);
            MainUiManager.instance.ShowShopCurrency();
            
        }
    }
    public void RewardAdsStopItems() //REWARD ADS *****************************************************************************************************
    {       
        IronSourceManager.Instance.ShowRewardedAds(() =>
        {
            SupportButtonsManager.instance.CloseBackground();
            poup_Stop.SetActive(false);
            spawn_Vfx.Play();
            GetStopItems(value_Ad_Items, firstPosItems.position);
            GameManager.instance.isPoup = false;
          
        }, (result) =>
        {
            switch (result)
            {
                case ShowAdsResult.AdsNotAvailable:
                    // NotifyPanel.Instance.Show();
                    break;
                case ShowAdsResult.RemovedInterstitial:

                    break;
                case ShowAdsResult.Success:

                    break;
            }
        }, "PanelAddSupportItems");
    }

    public void CloseShop()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        SupportButtonsManager.instance.CheckShowAddSuggest();
        SupportButtonsManager.instance.CheckShowAddReturn();
        SupportButtonsManager.instance.CheckShowAddFreeze();
        SupportButtonsManager.instance.CheckShowAddStop();
        GameManager.instance.isPoup = false;
        fade_Shop.SetActive(false);
        MainUiManager.instance.HideShopCurrency();
      
    }

    public void GetSuggestItems(int value, Vector2 firstPos)
    {
        _itemSuggest.GetItem(value, firstPos);
    }

    public void GetFreezeItems(int value, Vector2 firstPos)
    {
        _itemFreeze.GetItem(value, firstPos);
    }
    public void GetReturnItems(int value, Vector2 firstPos)
    {
        _itemReturn.GetItem(value, firstPos);
    }

    public void GetStopItems(int value, Vector2 firstPos)
    {
        _itemStop.GetItem(value, firstPos);
    }


    
}
