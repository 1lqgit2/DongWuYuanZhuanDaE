using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
using UnityEngine.EventSystems;
using TandTBrothers.Utils;

public class CommonUI : SingletonMono<CommonUI>
{
    public TimeDataScriptable LevelMode;
    [SerializeField] PanelRewardManager panelRewardManager;
    [SerializeField] TextMeshProUGUI levelShowText;
    [SerializeField] TextMeshProUGUI currentCoinText;
    [SerializeField] ItemsHomeController itemsHome;
    [SerializeField] PanelBoosters panelBoosters;
    [SerializeField] CheckNetworkPanel checkNetworkPanel;
    [SerializeField] PanelRateUs panelRateUs;
    public GameObject fade_Shop;
    public Button btnCloseShop;
    public Button btnPlayGame;
    public Button btnShop;
    Coroutine coroutine;
    public GameObject safeAreaItemsIngame;
    public GameObject panel_Reward_Chest;
    public GameObject image_LevelHard;
    [Header("MODEL TEST")]
    public Button btnPlayTest;
    public GameObject inputModelTest;

    // public Text TestText;
    protected override void Awake()
    {
        base.Awake();       
        btnPlayGame.onClick.AddListener(PlayGame);
        btnCloseShop.onClick.AddListener(CloseShop);
        btnShop.onClick.AddListener(OpenShop);
        btnPlayTest.onClick.AddListener(PlayModelTest);
        CheckBooster();   
        if(ConstrainsProperty.ModelTest == 1)
        {
            btnPlayTest.gameObject.SetActive(true);
            inputModelTest.SetActive(true);
        }
        else
        {
            btnPlayTest.gameObject.SetActive(false);
            inputModelTest.SetActive(false);
        }
    }
    private void OnEnable()
    {
        levelShowText.text = "第" + ConstrainsProperty.Level.ToString() + "关";
        SoundManager.Instance.PlayBGM(SoundList.background_sound);
       // CheckNetWork();
    }
   
    /// <summary>
    /// Initialize all UI.
    /// </summary>
  
    public void PlayModelTest()
    {
        LevelLoader.Instance.LoadGamePlay(true);
    }

    public void ShowHidePanel(bool value, CanvasGroup targetGroup, float t = 0.25f)
    {
        float time = t;
        if (!value)
        {
            if (targetGroup != null)
            {
                targetGroup.gameObject.SetActive(true);
                targetGroup.DOKill();
                targetGroup.DOFade(1f, time).SetEase(Ease.OutCubic);
                targetGroup.transform.DOScale(1f, time).SetEase(Ease.OutCubic);
            }
        }
        else
        {          
            if (targetGroup != null)
            {
                targetGroup.DOKill();
                targetGroup.DOFade(0f, time).SetEase(Ease.OutCubic);
                targetGroup.transform.DOScale(0.95f, time).SetEase(Ease.OutCubic).OnComplete(() =>
                {
                    targetGroup.gameObject.SetActive(false);
                });
            }
        }
    }


    public void FadeOut(float time = 0.25f)
    {
       // fade.gameObject.SetActive(true);
       // fade.DOKill();
       // fade.DOFade(1f, time).SetEase(Ease.OutCubic);
    }

    public void FadeIn(float time = 0.25f)
    {
       // fade.DOKill();
       // fade.DOFade(0f, time).SetEase(Ease.OutCubic).OnComplete(() => { fade.gameObject.SetActive(false); });
    }


    private void Start()
    {
       if(LevelMode.levelTime[ConstrainsProperty.Level - 1].levelHard == true)
       {
            image_LevelHard.SetActive(true);
       }


    }
    private void Update()
    {
        
        currentCoinText.text = game.main.Utility.ChangeThousandsSeparator(CoinManager.Instance.Coins);
     
    }

    public void PlayGame()
    {
        if(InitScript.Lifes > 0)
        {
            SoundManager.Instance.PlayEffect(SoundList.main_button);
            Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
            if (ConstrainsProperty.StarReward == 0)
            {
                ItemsRewardData.Instance.AddValueStarChest(ItemsRewardData.Instance.totalStar);
                ItemsRewardData.Instance.totalStar = 0;
                ConstrainsProperty.StarReward = 1;
            }
            if (ConstrainsProperty.CollectReward == 0)
            {
                ItemsRewardData.Instance.AddCollectChallenge(ItemsRewardData.Instance.totalCollectItems);
                ItemsRewardData.Instance.totalCollectItems = 0;
                ConstrainsProperty.CollectReward = 1;
            }
            if (ConstrainsProperty.AnimalReward == 0 && ItemsRewardData.Instance.isReward)
            {
                ConstrainsProperty.AnimalReward = 1;
                if (ConstrainsProperty.firtZoo == 0)
                {
                    ItemsRewardData.Instance.AddValueAnimals(2);
                    ConstrainsProperty.IndexImageColect += 2;
                    ConstrainsProperty.firtZoo = 1;
                }
                else
                {
                    ItemsRewardData.Instance.AddValueAnimals(ItemsRewardData.Instance.totalItemsZoo);
                    ConstrainsProperty.IndexImageColect++;
                }                            
            }
            ItemsRewardData.Instance.totalItemsZoo = 0;
            if (ConstrainsProperty.Level >= 3)
            {
                panelBoosters.gameObject.SetActive(true);
            }
            else
            {
                switch (ConstrainsProperty.Level)
                {
                    case 11:
                        panelRewardManager.ShowCollectPoup();
                        break; 
                    default:
                        LevelLoader.Instance.LoadGamePlay(true);
                        break;
                }
            }
           

        }
        else
        {
            itemsHome.ShowReFillLives();
        }
        
    }

  
    /// <summary>
    /// Enable toast popup
    /// </summary>
    public void SetToast(string info, float time = 1.5f)
    {
        if (coroutine != null)
        {
            StopCoroutine(coroutine);
           // toast.DOKill();
          //  toast.DOAnchorPosY(200f, 0f);
        }

       // textToast.text = info;
      //  toast.DOAnchorPosY(0f, 0.2f).SetEase(Ease.OutBack);
        coroutine = StartCoroutine(SetToastCo());
    }

    IEnumerator SetToastCo()
    {
        yield return new WaitForSecondsRealtime(1.5f);
       // toast.DOAnchorPosY(200f, 0.25f).SetEase(Ease.OutCubic);
    }

    public void CheckBooster()
    {
        if(ItemsRewardData.Instance.UfoBoosterCurrent <= 0)
        {
            ConstrainsProperty.UfoBoosterOn = 0;
        }
        if(ItemsRewardData.Instance.TimeExtra <= 0)
        {
            ConstrainsProperty.ClockOn = 0;
        }
    }

    public void Test()
    {
        CollectEatItems.instance.GetHeartInfinity();
    }
  
    public void OpenShop()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        fade_Shop.SetActive(true);
        MainUiManager.instance.ShowShopCurrency();
    }

    public void CloseShop()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        fade_Shop.SetActive(false);
        MainUiManager.instance.HideShopCurrency();       
        if(ConstrainsProperty.LiveInfinityStatus == 1)
        {
            ItemsGameMenu.Instance.GetInfinityHeathIap();
            ConstrainsProperty.LiveInfinityStatus = 0;
        }
        PanelRewardManager.instance.GetItemIap();
    }

    [System.Obsolete]
    public void CheckNetWork()
    {
        StartCoroutine(ConstrainsProperty.CheckInternetConnection((isConnected) =>
        {
            if (!isConnected)
            {
                checkNetworkPanel.gameObject.SetActive(true);
            }
            else
            {
                CheckShowRate();
            }
        }));
    }

    private void CheckShowRate()
    {
        if (!RemoteConfig.Instance.rating_popup)
        {
            return;
        }
        if (ConstrainsProperty.Level >= RemoteConfig.Instance.LevelShowRate && !ConstrainsProperty.IsRated)
        {
            panelRateUs.CheckLoadReview(() =>
            {
                panelRateUs.Show();
            });
        }
       
    }

}

