using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class LevelLosePanel : MonoBehaviour
{
    public static LevelLosePanel instance;

    [SerializeField] TimeDataScriptable timeGamePlay;
    public GameObject timeIsUpPanel;
    public GameObject outOffSpacePanel;
    public GameObject levelLosePanel;
    public InGameUiManager inGameUiManager;
    public string title;
    public TextMeshProUGUI titleHeaderText;
    [Header("CURENT COIN")]
    [SerializeField]  TextMeshProUGUI currentCoinLose;
    public GameObject curentCoin;
    [Header("OUT OF SPACE PANEL")]
    public GameObject clearBarIcon;
    public Button btnBuyClearBar;
    public Button btnAdsRewardClearBar;
    public Button btnTryAgainOutOfSpace;
    public Button btnNoThanks;
    public Button btnOk;


    [Header("TIME IS UP PANEL")]
    public GameObject timeIconImage;
    public Button btnBuyTime;
    public Button btnAdsRewardTime;
    public Button btnTryAgainTimeUp;
    public Button btnTimeNoThanks;
    public Button btnTimeOk;

    [Header("HOME AND RESET")]
    public Button btnBackToHome;
    public Button btnRestartGame;

    [Header("COIN TO BUY")]
    [SerializeField] private int coinIndex = 100;

    [Header("SHOP")]
    [SerializeField] TextMeshProUGUI currentCoinText;
    public GameObject fade_Shop;
    public Button btnCloseShop;
    [Header("COUNT LOSE ITEMS")]
    public GameObject loseItemsPanel;
    [SerializeField] Image iconItemsGift;
    [SerializeField] GameObject heart;
    [SerializeField] GameObject itemsGift;
    [SerializeField] GameObject itemsCard;
    [SerializeField] TextMeshProUGUI countGift;
    [SerializeField] TextMeshProUGUI countCard;
    [Header("QUIT LEVEL")]
    public GameObject panelQuit;
    public Button stayBtn;
    public Button quitBtn;
    private Dictionary<string, object> eventParams = new Dictionary<string, object>();
    private void Awake()
    {
        instance = this;
        // Button Xử lý Trường Hợp OUT OF SPACE
        btnBuyClearBar.onClick.AddListener(BuyClearBarAction);
        btnAdsRewardClearBar.onClick.AddListener(RewardClearBarAction);
        btnNoThanks.onClick.AddListener(NoThanksAction);
        btnOk.onClick.AddListener(OkOutOfSpaceAction);
        btnTryAgainOutOfSpace.onClick.AddListener(RestartGameAction);
        // Button Xử lý Trường Hợp TIME IS UP
        btnBuyTime.onClick.AddListener(BuyTimeToContinueGame);
        btnAdsRewardTime.onClick.AddListener(RewardTimeToContinueGame);
        btnTimeNoThanks.onClick.AddListener(NoThankTimeAction);
        btnTimeOk.onClick.AddListener(OkTimeUpAction);
        btnTryAgainTimeUp.onClick.AddListener(RestartGameAction);
        // Button Chung
        btnBackToHome.onClick.AddListener(BackToHomeAction);
        btnRestartGame.onClick.AddListener(RestartGameAction);
        btnCloseShop.onClick.AddListener(CloseShop);

        // Quit Level
        stayBtn.onClick.AddListener(StayAction);
        quitBtn.onClick.AddListener(QuitAction);
    }

    // Update is called once per frame
    void Update()
    {
        currentCoinText.text = game.main.Utility.ChangeThousandsSeparator(CoinManager.Instance.Coins);
    }

    public void ShowIsTimeUpGameover()
    {
        SupportButtonsManager.instance.SetActiveClock(false);
        StartCoroutine(DelayShowEndTime());
        ConstrainsProperty.NumberFailInLevel++;
        eventParams.Clear();
        eventParams.Add(StringUtility.level, ConstrainsProperty.Level);
        eventParams.Add(StringUtility.failcount, ConstrainsProperty.NumberFailInLevel);
        AnalyticHelper.LogEvent(StringUtility.level_fail, eventParams);
    }


    IEnumerator DelayShowEndTime()
    {
        yield return new WaitForSecondsRealtime(0.8f);
        if (GameManager.instance.idCheckWin > 0)
        {
            SoundManager.Instance.PlayEffect(SoundList.sound_sfx_level_lose);
            timeIsUpPanel.SetActive(true);
            curentCoin.SetActive(true);
            currentCoinLose.text = CoinManager.Instance.Coins.ToString();
        }

    }



    public void ShowOutSpacePanelGameOver()
    {
        SoundManager.Instance.PlayEffect(SoundList.sound_sfx_level_lose);
        SupportButtonsManager.instance.SetActiveClock(false);
        outOffSpacePanel.SetActive(true);
        curentCoin.SetActive(true);
        currentCoinLose.text = CoinManager.Instance.Coins.ToString();
        return;
    }


    // Các Hàm Xử Lý Trường Hợp OUT OF SPCE
    public void BuyClearBarAction()                    // clear bar bằng coin
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        if (CoinManager.Instance.Coins >= coinIndex)
        {
            CoinManager.Instance.RemoveCoins(coinIndex);
            eventParams.Clear();
            eventParams.Add(StringUtility.virtual_currency_name, StringUtility.coin);
            eventParams.Add(StringUtility.value, coinIndex);
            eventParams.Add(StringUtility.spend_virtual_currency, eventParams);
            GameManager.instance.ContinueGameOutOfSpace();
            loseItemsPanel.SetActive(false);
            outOffSpacePanel.SetActive(false);
            SupportButtonsManager.instance.SetActiveClock(true);
            curentCoin.SetActive(false);
        }
        else
        {
            fade_Shop.SetActive(true);
            MainUiManager.instance.ShowShopCurrency();
        }

    }

    public void RewardClearBarAction()                 // Xem ads clear bar
    {
       // SoundManager.Instance.PlayEffect(SoundList.main_button);
      
        IronSourceManager.Instance.ShowRewardedAds(() =>
        {
            GameManager.instance.ContinueGameOutOfSpace();
            loseItemsPanel.SetActive(false);
            outOffSpacePanel.SetActive(false);
            SupportButtonsManager.instance.SetActiveClock(true);
            curentCoin.SetActive(false);           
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
        }, "LevelLosePanel");

    }

    public void NoThanksAction()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        clearBarIcon.SetActive(false);
        loseItemsPanel.SetActive(true);
        if (ConstrainsProperty.TimeInfinity == 1)
        {
            heart.SetActive(false);
            btnTryAgainOutOfSpace.gameObject.SetActive(true);
            btnAdsRewardClearBar.gameObject.SetActive(false);
        }
        if (LevelManager.instance.currentDataLevel.isColectItems && ItemsRewardData.Instance.totalCollectItems > 0)
        {
            itemsGift.SetActive(true);
            iconItemsGift.sprite = inGameUiManager.giftScriptable.itemsForGifts[ItemsRewardData.Instance.IdGiftItems].iconImage;
            countGift.text = ItemsRewardData.Instance.totalCollectItems.ToString();
        }
        btnNoThanks.gameObject.SetActive(false);
        btnOk.gameObject.SetActive(true);

    }
    public void CloseShop()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        fade_Shop.SetActive(false);
        MainUiManager.instance.HideShopCurrency();
    }
    public void OkOutOfSpaceAction()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        curentCoin.SetActive(false);
        if (ConstrainsProperty.TimeInfinity == 1)
        {
            LevelManager.instance.ResetDataLevel();
            ItemsRewardData.Instance.totalCollectItems = 0;
            ItemsRewardData.Instance.totalItemsZoo = 0;
            LevelLoader.Instance.LoadGameMenu(true);
        }
        else
        {
            loseItemsPanel.SetActive(false);
            outOffSpacePanel.SetActive(false);
            levelLosePanel.SetActive(true);
            title = "LEVEL LOSE!";
            titleHeaderText.text = title;
        }
    }

    // Các Hàm Xử Lý Trường Hợp TIME IS UP

    public void BuyTimeToContinueGame()                  // mua time bằng coin
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        if (CoinManager.Instance.Coins >= coinIndex)
        {
            CoinManager.Instance.RemoveCoins(coinIndex);
            eventParams.Clear();
            eventParams.Add(StringUtility.virtual_currency_name, StringUtility.coin);
            eventParams.Add(StringUtility.value, coinIndex);
            eventParams.Add(StringUtility.spend_virtual_currency, eventParams);
            GameManager.instance.ContinueGameTimeIsUp();
            loseItemsPanel.SetActive(false);
            timeIsUpPanel.SetActive(false);
            SupportButtonsManager.instance.SetActiveClock(true);
            curentCoin.SetActive(false);
        }
        else
        {
            fade_Shop.SetActive(true);
            MainUiManager.instance.ShowShopCurrency();
        }
    }

    public void RewardTimeToContinueGame()                // xem ads thêm time
    {
        IronSourceManager.Instance.ShowRewardedAds(() =>
        {
            GameManager.instance.ContinueGameTimeIsUp();
            loseItemsPanel.SetActive(false);
            timeIsUpPanel.SetActive(false);
            SupportButtonsManager.instance.SetActiveClock(true);
            curentCoin.SetActive(false);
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
        }, "LevelLosePanel");
    }

    public void NoThankTimeAction()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        timeIconImage.SetActive(false);
        loseItemsPanel.SetActive(true);
        if (ConstrainsProperty.TimeInfinity == 1)
        {
            heart.SetActive(false);
            btnTryAgainTimeUp.gameObject.SetActive(true);
            btnAdsRewardTime.gameObject.SetActive(false);
        }
        if (LevelManager.instance.currentDataLevel.isColectItems && ItemsRewardData.Instance.totalCollectItems > 0)
        {
            itemsGift.SetActive(true);
            iconItemsGift.sprite = inGameUiManager.giftScriptable.itemsForGifts[ItemsRewardData.Instance.IdGiftItems].iconImage;
            countGift.text = ItemsRewardData.Instance.totalCollectItems.ToString();
        }
        btnTimeNoThanks.gameObject.SetActive(false);
        btnTimeOk.gameObject.SetActive(true);
    }

    public void OkTimeUpAction()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        curentCoin.SetActive(false);
        if (ConstrainsProperty.TimeInfinity == 1)
        {
            LevelManager.instance.ResetDataLevel();
            ItemsRewardData.Instance.totalCollectItems = 0;
            ItemsRewardData.Instance.totalItemsZoo = 0;
            LevelLoader.Instance.LoadGameMenu(true);
        }
        else
        {
            loseItemsPanel.SetActive(false);
            timeIsUpPanel.SetActive(false);
            levelLosePanel.SetActive(true);
            title = "LEVEL LOSE!";
            titleHeaderText.text = title;
        }
    }



    // Các Hàm Xử Lý Trường Hợp Chung
    public void BackToHomeAction()
    {       
        // 关卡失败/中途退出后回主页或重玩：按 RemoteConfig.LevelShowAds（默认第 5 关起）展示插屏广告
        if (ConstrainsProperty.Level >= RemoteConfig.Instance.LevelShowAds)
        {
        IronSourceManager.Instance.ShowInterWaitTime(() =>
        {

        }, (result) =>
        {
            switch (result)
            {
                default:
                case ShowAdsResult.AdsNotAvailable:
                    break;
            }
        }, "LevelLosePanel");
        }
      //  SoundManager.Instance.PlayEffect(SoundList.main_button);
      //  Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        if (ConstrainsProperty.TimeInfinity == 0)
        {
            InitScript.Instance.SpendLife(1);
        }
        LevelManager.instance.ResetDataLevel();
        ItemsRewardData.Instance.totalCollectItems = 0;
        ItemsRewardData.Instance.totalItemsZoo = 0;
        LevelLoader.Instance.LoadGameMenu(true);
       
    }

    public void RestartGameAction()
    {
           
        // 关卡失败/中途退出后回主页或重玩：按 RemoteConfig.LevelShowAds（默认第 5 关起）展示插屏广告
        if (ConstrainsProperty.Level >= RemoteConfig.Instance.LevelShowAds)
        {
            IronSourceManager.Instance.ShowInterWaitTime(() =>      // ====> ############################################## 15
            {
               
            }, (result) =>
            {
                switch (result)
                {
                    default:
                    case ShowAdsResult.AdsNotAvailable:
                        break;
                }
            }, "LevelLosePanel");
        }
      //  SoundManager.Instance.PlayEffect(SoundList.main_button);
       // Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        ItemsRewardData.Instance.totalCollectItems = 0;
        LevelManager.instance.ResetDataLevel();
        LevelLoader.Instance.RestartGame();
       
    }
  

    // Quit Level Lose
    public void PanelQuitLevelActive()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        panelQuit.SetActive(true);
        loseItemsPanel.SetActive(true);
        if (ConstrainsProperty.TimeInfinity == 1)
        {
            heart.SetActive(false);
        }
        if (LevelManager.instance.currentDataLevel.isColectItems && ItemsRewardData.Instance.totalCollectItems > 0)
        {
            itemsGift.SetActive(true);
            iconItemsGift.sprite = inGameUiManager.giftScriptable.itemsForGifts[ItemsRewardData.Instance.IdGiftItems].iconImage;
            countGift.text = ItemsRewardData.Instance.totalCollectItems.ToString();
        }
    }



    public void StayAction()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        loseItemsPanel.SetActive(false);
        panelQuit.SetActive(false);
        InGameUiManager.instance.ResumeGame();
    }

    public void QuitAction()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        loseItemsPanel.SetActive(false);
        panelQuit.SetActive(false);
        if (ConstrainsProperty.TimeInfinity == 1)
        {
            // 暂停退出关卡直接回主页（无限生命模式走这里）：按 RemoteConfig.LevelShowAds 展示插屏
            if (ConstrainsProperty.Level >= RemoteConfig.Instance.LevelShowAds)
            {
                IronSourceManager.Instance.ShowInterWaitTime(null, null, "LevelLosePanel_Quit");
            }
            LevelManager.instance.ResetDataLevel();
            ItemsRewardData.Instance.totalCollectItems = 0;
            ItemsRewardData.Instance.totalItemsZoo = 0;
            LevelLoader.Instance.LoadGameMenu(true);
        }
        else
        {
            levelLosePanel.SetActive(true);
            title = "QUIT LEVEL!";
            titleHeaderText.text = title;
        }
    }

    void OnApplicationQuit()
    {
        if (ConstrainsProperty.TimeInfinity == 0)
        {
            InitScript.Instance.SpendLife(1);
        }
    }
}
