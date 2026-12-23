using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
public class PanelRewardManager : MonoBehaviour
{
    public static PanelRewardManager instance;
    float lerpSpeed;
  //  [SerializeField] CollectEatItems collectEatItems;
    [Header("STAR CHALLENGE REWARD")]
    [SerializeField] Image starBar;
    [SerializeField] Image starPoupBar;
    [SerializeField] TextMeshProUGUI starText;
    [SerializeField] TextMeshProUGUI starHomeText;
    public Transform firstPosStar;
    public GetItemObject _star;
    private bool starPoupOn;
    public ParticleSystem star_vfx;

    [Header("COLLECT CHALLENGE REWARD")]
    public DataItemsGiftScriptable imageCollectData;
   // public GameObject icon_Collect;
    public GameObject new_Challenge;
    [SerializeField] TextMeshProUGUI collectPoupText;
    [SerializeField] Image levelBarCollectPoup;
    [SerializeField] Image levelCollectBar;
    [SerializeField] TextMeshProUGUI collectHomeText;
    [SerializeField] Image imageItemsHome;
    [SerializeField] Image imageItemsPoup;
    public Transform firstPosCollect;
    public GetItemObject _collect;
    public ParticleSystem collect_vfx;
    public GameObject collect_On;
    public GameObject collect_Off;
    private bool isPoupCollect;
  
    [Header("ZOO CHALLENGE REWARD")]
    public ZooValueScriptable zooValue;
    public int maxZooHome;
    public GameObject iconGift;
    public GetItemObject _iconGiftInit;
    public Transform firstPosIconGift;
    [SerializeField] Image animasZooBar;
    [SerializeField] Image zoo_Image_Poup;
    [SerializeField] TextMeshProUGUI textButton;
    [SerializeField] TextMeshProUGUI animalZooText;
    [SerializeField] TextMeshProUGUI animalZooPoupText;
    [SerializeField] Image animalZooPoupBar;   
    private bool zooPoupOn;
    [SerializeField] private Vector2 rectOn;
    [SerializeField] private Vector2 rectOff;
    public GetItemObject _collectAnimal;
    public Transform firstPosAnimal;
  //  public Button btnToturial;
    [Header("BUTTON SHOW POUP")]
    public Button btnCollectPoup;
    public Button btnStarChest;
    public Button btnZooReward;
    public Button btnCloseStarChest;
    public Button btnCloseZooReward;
    public Button btnCloseCollectPoup;
    [Header("POUP")]
    public GameObject collectPoup;
    public GameObject starChestPoup;
    public GameObject zooRewardPoup;
    [Header("VFX IN UI")]
    public ParticleSystem collect_Vfx;
    public ParticleSystem flash_Vfx;
    public ParticleSystem getItems_Vfx;
    public ParticleSystem getAnimalItems_Vfx;
    public ParticleSystem getCoin_Vfx;
    [Header("BUTTON PLAY")]
    public GameObject buttonPlay;
    [SerializeField] private Vector2 rectBtnPlayOn;
    [SerializeField] private Vector2 rectBtnPlayOff;
    [Header("SPIN WHEEL")]
    public Button btnSpin;
    public GameObject spinWheelPoup;
    public Button btnWatchAdSpin;
    public Button btnCloseSpin;
    [SerializeField] GameObject spin_Off;
    [Header("GET ITEMS OBJECT")]
    public GetItemObject _coinIap;
    public GetItemObject _mangetIap;
    public GetItemObject _undoIap;
    public GetItemObject _freezeIap;
    public GetItemObject _stopIap;
    public GetItemObject _ufoIap;
    public GetItemObject _clockIap;
    public Transform firstPosItems;
    private Dictionary<string, object> eventParams = new Dictionary<string, object>();
    private void Awake()
    {
        maxZooHome = zooValue.zooValues[ConstrainsProperty.IndexMaxZoo].maxZoo;
        btnCollectPoup.onClick.AddListener(ShowCollectPoup);
        btnStarChest.onClick.AddListener(ShowStarChest);
        btnZooReward.onClick.AddListener(ShowZooChest);
        ItemsRewardData.Instance.isCheckPoup = true;
        btnCloseCollectPoup.onClick.AddListener(CloseCollectPoup);
        btnCloseStarChest.onClick.AddListener(CloseStarChest);
        btnCloseZooReward.onClick.AddListener(CloseZooChest);     
        btnSpin.onClick.AddListener(OpenLuckySpin);
        btnWatchAdSpin.onClick.AddListener(RewardAdSpin);
        btnCloseSpin.onClick.AddListener(CloseSpinWheel);
        StopCollectVfx();             
        instance = this;
    }
 

    private void OnEnable()
    {
        if (ItemsRewardData.Instance.isReward)
        {
            StartCoroutine(DelayShowGetItems());        
        }
        if(ConstrainsProperty.Level >= 11)    // ===> ################################### 12
        {
            EnableCollectReward();
        }
        if(ConstrainsProperty.Level >= 10)  
        {
            spin_Off.SetActive(false);
            btnSpin.GetComponent<Button>().interactable = true;       // ===> ################################### 12    
        }
      
        if(ItemsRewardData.Instance.totalItemsZoo > 0)
        {
            buttonPlay.GetComponent<Button>().interactable = false;
        }


    }

    private void Start()
    {
        ItemsRewardData.Instance.isOpenReward = true;
        CheckOpenRewardItems();
        SetNewTitleImage();
    }
    // Update is called once per frame
    void Update()
    {
            StarChestProgrees();                    
            LevelCollectProgrees();
            ZooRewardProcess();
        if (starPoupOn)
        {
            StarChestPoupProgrees();
        }
        if (isPoupCollect)
        {
            LevelCollectPoupProgrees();
        }
        if (zooPoupOn)
        {
            ZooReawdPoupProgrees();
        }
        maxZooHome = zooValue.zooValues[ConstrainsProperty.IndexMaxZoo].maxZoo;
    }
    
    public void CheckOpenRewardItems()
    {
        int index = 0;
        do
        {
            if (ItemsRewardData.Instance.CollectItemsCurrentValue >= ItemsRewardData.Instance.collectChallengeMax && ItemsRewardData.Instance.isOpenReward)
            {               
                StartCoroutine(DelayOpenCollect());
                break;
            }
            else
            {
                index++;
            }
            if (ItemsRewardData.Instance.StarChestCurrentValue >= ItemsRewardData.Instance.starChestMax && ItemsRewardData.Instance.isOpenReward)
            {
                StartCoroutine(DelayOpenStarChest());
                break;
            }
            else
            {
                index++;
            }          
            if (ItemsRewardData.Instance.AnimalsCurrentValue >= maxZooHome && ItemsRewardData.Instance.isOpenReward)
            {
                StartCoroutine(DelayOpenZooChest());                         
                break;
            }
            else
            {
                index++;
            }
            if(index == 3)
            {
                break;
            }
        } while (ItemsRewardData.Instance.isCheckPoup);

    }


  // STAR REWARD 
   
    public void GetStarReward(int value, Vector2 firstPos)
    {        
        _star.GetItem(value, firstPos);
    }

    public void StarChestProgrees()
    {
        lerpSpeed = 3f * Time.deltaTime;
        starBar.fillAmount = Mathf.Lerp(starBar.fillAmount, (ItemsRewardData.Instance.StarChestCurrentValue / ItemsRewardData.Instance.starChestMax), lerpSpeed);
        starHomeText.text = (ItemsRewardData.Instance.StarChestCurrentValue + "/" + ItemsRewardData.Instance.starChestMax).ToString();
    }
    public void StarChestPoupProgrees()
    {
        lerpSpeed = 3f * Time.deltaTime;
        starPoupBar.fillAmount = Mathf.Lerp(starPoupBar.fillAmount, (ItemsRewardData.Instance.StarChestCurrentValue / ItemsRewardData.Instance.starChestMax), lerpSpeed);    
        starText.text = (ItemsRewardData.Instance.StarChestCurrentValue + "/" + ItemsRewardData.Instance.starChestMax).ToString();
    }

    public void ShowStarChest()
    {
        if (ItemsRewardData.Instance.StarChestCurrentValue < ItemsRewardData.Instance.starChestMax)
        {
            SoundManager.Instance.PlayEffect(SoundList.main_button);
            Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
            starChestPoup.SetActive(true);
            starPoupOn = true;         
        }

    }
    public void CloseStarChest()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        starPoupOn = false;
        starChestPoup.SetActive(false);
    }
    IEnumerator DelayOpenStarChest()
    {
        yield return new WaitForSecondsRealtime(0.1f);
        ItemsRewardData.Instance.isOpenReward = false;
        CollectEatItems.instance.OpenStarChest();
        SoundManager.Instance.PauseBGM();
    }
    public void PlayStarVfx()
    {
        star_vfx.Play();     
    }

    // COLLECT CHALLENGE REAWRD 

    public void LevelCollectProgrees()
    {
        lerpSpeed = 3f * Time.deltaTime;
        levelCollectBar.fillAmount = Mathf.Lerp(levelCollectBar.fillAmount, (ItemsRewardData.Instance.CollectItemsCurrentValue / ItemsRewardData.Instance.collectChallengeMax), lerpSpeed);
        imageItemsHome.sprite = imageCollectData.itemsForGifts[ItemsRewardData.Instance.IdGiftItems].iconImage;
        collectHomeText.text = (ItemsRewardData.Instance.CollectItemsCurrentValue + "/" + ItemsRewardData.Instance.collectChallengeMax).ToString();
    }
    public void LevelCollectPoupProgrees() 
    {
        lerpSpeed = 3f * Time.deltaTime;
        levelBarCollectPoup.fillAmount = Mathf.Lerp(levelBarCollectPoup.fillAmount, (ItemsRewardData.Instance.CollectItemsCurrentValue / ItemsRewardData.Instance.collectChallengeMax), lerpSpeed);
        collectPoupText.text = (ItemsRewardData.Instance.CollectItemsCurrentValue + "/" + ItemsRewardData.Instance.collectChallengeMax).ToString();
       
    } 
    public void GetCollectReward(int levelChestvalue, Vector2 firstSpinPos)
    {
        _collect.GetItem(levelChestvalue, firstSpinPos);
    }
    public void ShowCollectPoup()
    {
        if (ConstrainsProperty.Level >= 11)
        {
            SoundManager.Instance.PlayEffect(SoundList.main_button);
            Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
            collectPoup.SetActive(true);
            isPoupCollect = true;
            imageItemsPoup.sprite = imageCollectData.itemsForGifts[ItemsRewardData.Instance.IdGiftItems].iconImage;
        }

    }
    public void CloseCollectPoup()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        isPoupCollect = false;
        collectPoup.SetActive(false);
        if (ConstrainsProperty.Level == 11)
        {
            LevelLoader.Instance.LoadGamePlay(true);
        }
    }
    public void EnableCollectReward()
    {
        collect_On.SetActive(true);
        collect_Off.SetActive(false);
    }

    public void PlayCollect_Vfx()
    {
        collect_vfx.Play();
    }
  
    IEnumerator DelayOpenCollect()
    {
        yield return new WaitForSecondsRealtime(0.1f);
        ItemsRewardData.Instance.isOpenReward = false;
        new_Challenge.SetActive(false);
        ItemsRewardData.Instance.is_Collect = true;
        CollectEatItems.instance.OpenCollectReward();
        SoundManager.Instance.PauseBGM();
    }

    public void SetNewMissionCollect()
    {
        GetCollectReward(1, firstPosCollect.position);      
    }
    public void SetNewChallenge()
    {
        new_Challenge.SetActive(true);
        ItemsRewardData.Instance.is_Collect = false;
    }


    // ZOO HOME REWARD ***************************************************************

    public void ZooRewardProcess()
    {
        lerpSpeed = 3f * Time.deltaTime;
        animasZooBar.fillAmount = Mathf.Lerp(animasZooBar.fillAmount, (ItemsRewardData.Instance.AnimalsCurrentValue / maxZooHome), lerpSpeed);
        animalZooText.text = (ItemsRewardData.Instance.AnimalsCurrentValue + "/" + maxZooHome).ToString();
       
    }

    public void ZooReawdPoupProgrees()
    {
        lerpSpeed = 3f * Time.deltaTime;
        animalZooPoupBar.fillAmount = Mathf.Lerp(animalZooPoupBar.fillAmount, (ItemsRewardData.Instance.AnimalsCurrentValue / maxZooHome), lerpSpeed);
        zoo_Image_Poup.sprite = zooValue.zooValues[ConstrainsProperty.MissionZooIndex].newMisson;
        animalZooPoupText.text = (ItemsRewardData.Instance.AnimalsCurrentValue + "/" + maxZooHome).ToString();
    }

    public void ShowZooChest()
    {
        if (ItemsRewardData.Instance.AnimalsCurrentValue < maxZooHome)
        {
            SoundManager.Instance.PlayEffect(SoundList.main_button);
            Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
            zooRewardPoup.SetActive(true);
            zooPoupOn = true;
        }

    }

    public void CloseZooChest()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        zooPoupOn = false;
        zooRewardPoup.SetActive(false);
    }


    IEnumerator DelayOpenZooChest()
    {
        yield return new WaitForSecondsRealtime(0.5f);     
        ItemsRewardData.Instance.isOpenReward = false;
        ItemsRewardData.Instance.is_ZooReward = true;
        CollectEatItems.instance.OpenZooChest();
        buttonPlay.GetComponent<Button>().interactable = false;
        SoundManager.Instance.PauseBGM();

    }
    
    public void SetButtonZooOff(bool isOn)
    {
        if (isOn)
        {
            iconGift.SetActive(true);
            buttonPlay.GetComponent<Button>().interactable = true;
        }
        else
        {
            iconGift.SetActive(false);
        }
        
    }
    public void SetNewTitleImage()
    {
        textButton.text = zooValue.zooValues[ConstrainsProperty.IndexMaxZoo].zooName;
        zoo_Image_Poup.sprite = zooValue.zooValues[ConstrainsProperty.IndexMaxZoo].newMisson;       
    }

   
    public void GetAnimalCollect(int animalValue, Vector2 firstAnimalPos)
    {
        _collectAnimal.GetItem(animalValue, firstAnimalPos);
    }

    public void GetIconGift(int value, Vector2 firstPos)
    {
        flash_Vfx.Play();
        _iconGiftInit.GetItem(value, firstPos);
    }

    // END REWARD ##################################################################################

    IEnumerator DelayShowGetItems()
    {
        GetStarReward(ItemsRewardData.Instance.totalStar, firstPosStar.position);        
        yield return new WaitForSecondsRealtime(0.8f);
        if (ItemsRewardData.Instance.totalCollectItems > 0)
        {
            GetCollectReward(ItemsRewardData.Instance.totalCollectItems, firstPosCollect.position);
        }
        yield return new WaitForSecondsRealtime(2f);                  
        ItemsRewardData.Instance.isOpenReward = true;
        CheckOpenRewardItems();
        if (!ItemsRewardData.Instance.is_ZooReward)
        {
            buttonPlay.GetComponent<Button>().interactable = true;
        }
    }

    public void SetActiveOnBtnPlay(bool is_On)
    {
        if (is_On)
        {        
            buttonPlay.GetComponent<Button>().interactable = true;
            ItemsRewardData.Instance.is_ZooReward = false;
        }
        else
        {
         
            buttonPlay.GetComponent<Button>().interactable = false;
                                            
        }
            
    }

    public void GetItemsVfx()
    {
        getItems_Vfx.Play();
    }

    public void GetCoinVfx()
    {
        getCoin_Vfx.Play();
    }
    public void GetAnimalItemVfx()
    {
        getAnimalItems_Vfx.Play();
    }
    public void PlayCollectVfx(bool isFlash)
    {
        if (isFlash)
        {
            flash_Vfx.Play();
        }
        else
        collect_Vfx.Play();
    }
   
    public void StopCollectVfx()
    {
        collect_Vfx.Stop();
    }

    public void OpenLuckySpin()
    {
        if(ConstrainsProperty.CurrentSpin > 0)
        {
            CollectEatItems.instance.OpenLuckySpin();
        }
        else
        {
            spinWheelPoup.SetActive(true);
        }        
    }
    public void BuyNewTurnSpin()
    {
        if(CoinManager.Instance.Coins >= 199)
        {
            ConstrainsProperty.CurrentSpin += 3;
            CoinManager.Instance.RemoveCoins(199);
            eventParams.Clear();
            eventParams.Add(StringUtility.virtual_currency_name, StringUtility.coin);
            eventParams.Add(StringUtility.value, 199);
            eventParams.Add(StringUtility.spend_virtual_currency, eventParams);
            OpenLuckySpin();
            CloseSpinWheel();
        }
        else
        {
            CommonUI.Instance.OpenShop();
        }
    }
    public void RewardAdSpin()    //REWARD ADS *****************************************************************************************************
    {      
        IronSourceManager.Instance.ShowRewardedAds(() =>
        {
            ConstrainsProperty.CurrentSpin += 1;      
            OpenLuckySpin();
            CloseSpinWheel();           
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
        }, "Panel_Reward_Manager");
       
    }
    public void CloseSpinWheel()
    {
        spinWheelPoup.SetActive(false);
    }


    public void GetItemIap()
    {
        if(ConstrainsProperty.IdActiveIap == 1)
        {
            if(ItemsRewardData.Instance.id_Pack == 0)
            {
                StartCoroutine(DelayShowGetItemsIap(1));
            }
            else
            {
                StartCoroutine(DelayShowGetItemsIap(ItemsRewardData.Instance.id_Pack));
            }
           
        }
      
    }


    IEnumerator DelayShowGetItemsIap(int value)
    {
        GetCoinItems(50, firstPosItems.position);
        yield return new WaitForSecondsRealtime(0.3f);
        GetMangetItems(value, firstPosItems.position);
        yield return new WaitForSecondsRealtime(0.3f);
        GetUndoItems(value, firstPosItems.position);
        yield return new WaitForSecondsRealtime(0.3f);
        GetFreezeItems(value, firstPosItems.position);
        yield return new WaitForSecondsRealtime(0.3f);
        GetStopItems(value, firstPosItems.position);
        yield return new WaitForSecondsRealtime(0.3f);
        GetUfoItems(value, firstPosItems.position);
        yield return new WaitForSecondsRealtime(0.3f);
        GetClockItems(value, firstPosItems.position);
        ConstrainsProperty.IdActiveIap = 0;
    }

    public void GetMangetItems(int value, Vector2 firstPos)
    {
        _mangetIap.GetItem(value, firstPos);
    }
    public void GetUndoItems(int value, Vector2 firstPos)
    {
        _undoIap.GetItem(value, firstPos);
    }
    public void GetFreezeItems(int value, Vector2 firstPos)
    {
        _freezeIap.GetItem(value, firstPos);
    }
    public void GetStopItems(int value, Vector2 firstPos)
    {
        _stopIap.GetItem(value, firstPos);
    }
    public void GetUfoItems(int value, Vector2 firstPos)
    {
        _ufoIap.GetItem(value, firstPos);
    }
    public void GetClockItems(int value, Vector2 firstPos)
    {
        _clockIap.GetItem(value, firstPos);
    }
    public void GetCoinItems(int value, Vector2 firstPos)
    {
        _coinIap.GetItem(value, firstPos);
    }
}
