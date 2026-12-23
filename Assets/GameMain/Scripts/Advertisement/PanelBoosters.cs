using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;
public class PanelBoosters : MonoBehaviour
{
    public TimeDataScriptable LevelMode;
    public GameObject image_LevelHard;
    [SerializeField] PanelRewardManager panelRewardManager;
    [SerializeField] ItemsHomeController itemsHome;
    [SerializeField] Button btnPlayGame;
    public TextMeshProUGUI textLevel;
    [SerializeField] Button btnClose;
    [Header("FOR UFO BOOSTER")]
    [SerializeField] Button btnUsedUfoBooster;
    [SerializeField] Button btnOpenAddUfoBooster;
    [SerializeField] Button btnBuyUfoBooster;
    [SerializeField] Button btnCloseHeart;
    [SerializeField] Button btnUnSelectUfoBooster;
    [SerializeField] Button btnAdRewardUfo;
    [SerializeField] int price_UfoBooster;
    public TextMeshProUGUI textUfoBooster;
    public GameObject icon_PlusUfoBooster;
    public GameObject icon_UsedUfoBooster;
    public GameObject panelAddUfoBooster;
    public GameObject lockBtnUfo;
    [Header("FOR CLOCK")]
    [SerializeField] Button btnUsedClock;
    [SerializeField] Button btnOpenAddClock;
    [SerializeField] Button btnBuyClock;
    [SerializeField] Button btnCloseClock;
    [SerializeField] Button btnUnSelectClock;
    [SerializeField] Button btnAdRewardClock;
    [SerializeField] int price_Clock;
    public TextMeshProUGUI textClock;
    public GameObject icon_PlusClock;
    public GameObject icon_UsedClock;
    public GameObject panelAddClock;
    public GameObject lockBtnClock;
    private Dictionary<string, object> eventParams = new Dictionary<string, object>();
    private void Awake()
    {     
        btnUsedUfoBooster.onClick.AddListener(UsingUfoBooster);
        btnOpenAddUfoBooster.onClick.AddListener(OpenAddUfoBooster);
        btnCloseHeart.onClick.AddListener(ClosePanelUfoBooster);
        btnBuyUfoBooster.onClick.AddListener(BuyItemsUfoBooster);
        btnUsedClock.onClick.AddListener(UsingExtraTime);
        btnOpenAddClock.onClick.AddListener(OpenAddClock);
        btnCloseClock.onClick.AddListener(ClosePanelClock);
        btnBuyClock.onClick.AddListener(BuyItemsClock);
        btnUnSelectUfoBooster.onClick.AddListener(UnSelectUfoBooster);
        btnUnSelectClock.onClick.AddListener(UnSelectClock);
        btnPlayGame.onClick.AddListener(PlayGame);
        btnClose.onClick.AddListener(ClosePanel);
        btnAdRewardUfo.onClick.AddListener(UfoRewardAd);
        btnAdRewardClock.onClick.AddListener(ClockRewardAd);
    }

    private void OnEnable()
    {
        SetUnlockBooster();
        SetUpUfoBoosterCurrent();
        SetUpClockCurrent();
        UfoBoosterStateUsed();
        ClockStateUsed();        
    }

    private void Start()
    {
        textLevel.text = "第" + ConstrainsProperty.Level.ToString() + "关";

        if (LevelMode.levelTime[ConstrainsProperty.Level - 1].levelHard == true)
        {
            image_LevelHard.SetActive(true);
        }
    }
  

    public void SetUnlockBooster()
    {
        if(ConstrainsProperty.Level >= 11)
        {
            btnUsedUfoBooster.gameObject.SetActive(true);  // ===> ################################### 12
            lockBtnUfo.SetActive(false);
           // AdjustEvent adjustEvent = new AdjustEvent(StringUtility.aj_achievement_unlocked);
           // Adjust.trackEvent(adjustEvent);
        }
        if(ConstrainsProperty.Level >= 13)
        {
            btnUsedClock.gameObject.SetActive(true);  // ===> ################################### 12
            lockBtnClock.SetActive(false);
          //  AdjustEvent adjustEvent = new AdjustEvent(StringUtility.aj_achievement_unlocked);
           // Adjust.trackEvent(adjustEvent);
        }
    }




    public void UfoRewardAd() //REWARD ADS *****************************************************************************************************
    {
        IronSourceManager.Instance.ShowRewardedAds(() =>
        {
            ItemsRewardData.Instance.AddUfoBooster(3);        
            SetUpUfoBoosterCurrent();
            ClosePanelUfoBooster();
           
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
        }, "POUP_BosterPlay");
      
    }

    public void ClockRewardAd() //REWARD ADS *****************************************************************************************************
    {
        IronSourceManager.Instance.ShowRewardedAds(() =>
        {
            ItemsRewardData.Instance.AddTimeExtra(3);     
            SetUpClockCurrent();
            ClosePanelClock();
           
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
        }, "POUP_BosterPlay");
      
    }


    public void PlayGame()
    {
      
            SoundManager.Instance.PlayEffect(SoundList.main_button);
            Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
            LevelLoader.Instance.LoadGamePlay(true);

    }

    public void SetUpUfoBoosterCurrent()
    {
        if(ItemsRewardData.Instance.UfoBoosterCurrent > 0)
        {
            btnUsedUfoBooster.GetComponent<Button>().interactable = true;
            btnOpenAddUfoBooster.gameObject.SetActive(false);
            icon_PlusUfoBooster.SetActive(false);
            icon_UsedUfoBooster.SetActive(false);
            textUfoBooster.gameObject.SetActive(true);
            textUfoBooster.text = ItemsRewardData.Instance.UfoBoosterCurrent.ToString();
        }
        else
        {
            icon_PlusUfoBooster.SetActive(true);
            icon_UsedUfoBooster.SetActive(false);
            textUfoBooster.gameObject.SetActive(false);
            btnUsedUfoBooster.GetComponent<Button>().interactable = false;
            btnOpenAddUfoBooster.gameObject.SetActive(true);
        }
    }

    public void SetUpClockCurrent()
    {
        if (ItemsRewardData.Instance.TimeExtra > 0)
        {
            btnUsedClock.GetComponent<Button>().interactable = true;
            btnOpenAddClock.gameObject.SetActive(false);
            icon_PlusClock.SetActive(false);
            icon_UsedClock.SetActive(false);
            textClock.gameObject.SetActive(true);
            textClock.text = ItemsRewardData.Instance.TimeExtra.ToString();
        }
        else
        {
            icon_PlusClock.SetActive(true);
            icon_UsedClock.SetActive(false);
            textClock.gameObject.SetActive(false);
            btnUsedClock.GetComponent<Button>().interactable = false;
            btnOpenAddClock.gameObject.SetActive(true);
        }
    }

    public void UsingUfoBooster()
    {
        if (ItemsRewardData.Instance.UfoBoosterCurrent > 0)
        {
            SoundManager.Instance.PlayEffect(SoundList.main_button);
            Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
            ConstrainsProperty.UfoBoosterOn = 1;
            btnUsedUfoBooster.GetComponent<Button>().interactable = false;
            btnOpenAddUfoBooster.gameObject.SetActive(false);
            btnUnSelectUfoBooster.gameObject.SetActive(true);
            icon_PlusUfoBooster.SetActive(false);
            icon_UsedUfoBooster.SetActive(true);      
        }
    }

    public void UfoBoosterStateUsed()
    {
        if(ConstrainsProperty.UfoBoosterOn == 1)
        {
            btnUsedUfoBooster.GetComponent<Button>().interactable = false;
            btnOpenAddUfoBooster.gameObject.SetActive(false);
            btnUnSelectUfoBooster.gameObject.SetActive(true);
            icon_PlusUfoBooster.SetActive(false);
            icon_UsedUfoBooster.SetActive(true);
        }
    }
    public void UnSelectUfoBooster()
    {
        if(ItemsRewardData.Instance.UfoBoosterCurrent > 0)
        {
            ConstrainsProperty.UfoBoosterOn = 0;
            icon_PlusUfoBooster.SetActive(false);
            icon_UsedUfoBooster.SetActive(false);
            btnUsedUfoBooster.GetComponent<Button>().interactable = true;
            btnUnSelectUfoBooster.gameObject.SetActive(false);
            Debug.Log("ID HHEART ON" + " " + ConstrainsProperty.UfoBoosterOn);
        }
        
    }
    public void UsingExtraTime()
    {
        if (ItemsRewardData.Instance.TimeExtra > 0)
        {
            SoundManager.Instance.PlayEffect(SoundList.main_button);
            Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
            ConstrainsProperty.ClockOn = 1;
            btnUsedClock.GetComponent<Button>().interactable = false;
            btnOpenAddClock.gameObject.SetActive(false);
            btnUnSelectClock.gameObject.SetActive(true);
            icon_PlusClock.SetActive(false);
            icon_UsedClock.SetActive(true);
            Debug.Log("ID CLOCK ON" + " " + ConstrainsProperty.ClockOn);
        }
    }

    public void ClockStateUsed()
    {
        if(ConstrainsProperty.ClockOn == 1)
        {
            btnUsedClock.GetComponent<Button>().interactable = false;
            btnOpenAddClock.gameObject.SetActive(false);
            btnUnSelectClock.gameObject.SetActive(true);
            icon_PlusClock.SetActive(false);
            icon_UsedClock.SetActive(true);
        }
    }
    public void UnSelectClock()
    {
        if (ItemsRewardData.Instance.TimeExtra > 0)
        {
            ConstrainsProperty.ClockOn = 0;
            icon_PlusClock.SetActive(false);
            icon_UsedClock.SetActive(false);
            btnUsedClock.GetComponent<Button>().interactable = true;
            btnUnSelectClock.gameObject.SetActive(false);
            Debug.Log("ID CLOCK OFF" + " " + ConstrainsProperty.ClockOn);
        }

    }

    public void OpenAddUfoBooster()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        panelAddUfoBooster.SetActive(true);
    }
    public void OpenAddClock()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        panelAddClock.SetActive(true);
    }

    public void ClosePanelUfoBooster()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        panelAddUfoBooster.SetActive(false);
    }
    public void ClosePanelClock()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        panelAddClock.SetActive(false);
    }
    public void BuyItemsUfoBooster()
    {
        if(CoinManager.Instance.Coins >= price_UfoBooster)
        {
            SoundManager.Instance.PlayEffect(SoundList.main_button);
            Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
            ItemsRewardData.Instance.AddUfoBooster(3);
            CoinManager.Instance.RemoveCoins(price_UfoBooster);
            eventParams.Clear();
            eventParams.Add(StringUtility.virtual_currency_name, StringUtility.coin);
            eventParams.Add(StringUtility.value, price_UfoBooster);
            eventParams.Add(StringUtility.spend_virtual_currency, eventParams);
            SetUpUfoBoosterCurrent();
            ClosePanelUfoBooster();
        }
        else
        {
            SoundManager.Instance.PlayEffect(SoundList.main_button);
            Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
            ClosePanelUfoBooster();
            CommonUI.Instance.OpenShop();
        }
    }

    public void BuyItemsClock()
    {
        if (CoinManager.Instance.Coins >= price_Clock)
        {
            SoundManager.Instance.PlayEffect(SoundList.main_button);
            Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
            ItemsRewardData.Instance.AddTimeExtra(3);
            CoinManager.Instance.RemoveCoins(price_Clock);
            eventParams.Clear();
            eventParams.Add(StringUtility.virtual_currency_name, StringUtility.coin);
            eventParams.Add(StringUtility.value, price_Clock);
            eventParams.Add(StringUtility.spend_virtual_currency, eventParams);
            SetUpClockCurrent();
            ClosePanelClock();
        }
        else
        {
            SoundManager.Instance.PlayEffect(SoundList.main_button);
            Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
            ClosePanelClock();
            CommonUI.Instance.OpenShop();
        }
    }

    public void ClosePanel()
    {
        this.gameObject.SetActive(false);
    }



}
