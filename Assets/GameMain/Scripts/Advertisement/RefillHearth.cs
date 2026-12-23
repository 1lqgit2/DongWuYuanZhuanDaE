using UnityEngine;
using System.Collections;
using System;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class RefillHearth : MonoBehaviour
{
    public Button btnRefillByCoin;
    public Button btnReFillAds;
    public Button btnClose;
    [SerializeField] TextMeshProUGUI titleLifesText;
    [SerializeField] TextMeshProUGUI priceText;
    [SerializeField] int price;
    private Dictionary<string, object> eventParams = new Dictionary<string, object>();
    private void Awake()
    {  
        btnRefillByCoin.onClick.AddListener(ReFillLivesByCoin);
        btnReFillAds.onClick.AddListener(RewardReFillLives);
        btnClose.onClick.AddListener(ClosePoup);
       
    }

    // Start is called before the first frame update
    void Start()
    {
        if(InitScript.Lifes < 1)
        {
            titleLifesText.text = "生命不足";
        }
        priceText.text = price.ToString();
    }

    public void ReFillLivesByCoin()
    {
        if(CoinManager.Instance.Coins >= price)
        {
            SoundManager.Instance.PlayEffect(SoundList.main_button);
            Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
            ItemsGameMenu.Instance.GetBuyRefillHeart();
            CoinManager.Instance.RemoveCoins(price);
            eventParams.Clear();
            eventParams.Add(StringUtility.virtual_currency_name, StringUtility.coin);
            eventParams.Add(StringUtility.value, price);
            eventParams.Add(StringUtility.spend_virtual_currency, eventParams);
            this.gameObject.SetActive(false);
        }
        else
        {
            CommonUI.Instance.OpenShop();
        }
       
    }

    public void RewardReFillLives() //REWARD ADS *****************************************************************************************************
    {     
        IronSourceManager.Instance.ShowRewardedAds(() =>
        {
            ItemsGameMenu.Instance.GetBuyRefillHeart();
            this.gameObject.SetActive(false);
         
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
        }, "POUP_AddLife");
    }

    public void ClosePoup() 
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        this.gameObject.SetActive(false);
    }
}
