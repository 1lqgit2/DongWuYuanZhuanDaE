using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using static GameManager;
public class InGameUiManager : MonoBehaviour
{
    public static InGameUiManager instance;
    public LevelCompletePanel levelComplete;
    public LevelLosePanel levelLose;
    public PausePanel pausePanel;
    public Timer timer;
    [SerializeField] CheckNetworkPanel checkNetworkPanel;
    public static bool gameIsPause;
    public static bool gameWon;
    public float timeNormar;
    public Button btnPause;

    [Header("UFO SHOW")]
    float lerpSpeed;
    [SerializeField] Image ufoBar;
    [SerializeField] float currentTimeUfo;
    [SerializeField] float maxTimeUfo;
    [SerializeField] bool isUfo;
    public GameObject ufoIcon;

    [SerializeField] TextMeshProUGUI levelText;
    public DataItemsGiftScriptable giftScriptable;
    [SerializeField] GameObject collect_Items;
    [SerializeField] Image iconGiftItems;
    [SerializeField] TextMeshProUGUI itemsGiftText;
    [Header("LEVEL CARD TARGET")] 
    public List<UiItemsController> uiItemsTarget;
    public UiItemsController uiItemsController;
    public int totalItems;
    public Vector3 cardInit;
    public Vector3 cardFinish;
    public Vector3 scaleFinish;
    public Vector3 maxScale;
    public Vector3 minScale;
 
    [Header("ITEMS REWARD IN GAME")] // Show số lượng items user nhận được trong game
    [SerializeField] Image iconItemsGift;
    [SerializeField] Image iconItemsSpin;
    [SerializeField] GameObject itemsGift;
    [SerializeField] GameObject itemsSpin;
    [SerializeField] TextMeshProUGUI countGift;
    [SerializeField] TextMeshProUGUI countSpin;
    [SerializeField] TextMeshProUGUI countStar;
    [Header("GET ITEMS OBJECT")]
    public GetItemObject _itemClock;
    public Transform firstPosItems;
    public ParticleSystem spawnExtraTime_Vfx;
    [Header("EFFECT WIN")]
    public ParticleSystem[] win_Vfxs;
    public ParticleSystem clockItemsVfx;
    public GameObject stopItemVfx;
    public ParticleSystem vfx_StopPower;
    private Dictionary<string, object> eventParams = new Dictionary<string, object>();

    private void Awake()
    {
        instance = this;
        btnPause.onClick.AddListener(PauseGame);
        if (ConstrainsProperty.Level >= 11)
        {
            collect_Items.SetActive(true);           
        }
        if (ConstrainsProperty.UfoBoosterOn == 1 && ItemsRewardData.Instance.UfoBoosterCurrent > 0)
        {
            ufoIcon.SetActive(true);
            maxTimeUfo = 6.5f;
            currentTimeUfo = maxTimeUfo;
            isUfo = true;
        }      
    }

    // Start is called before the first frame update
    void Start()
    {       
        SoundManager.Instance.PlayBGM(SoundList.background_sound);
        StartCoroutine(DelaySetUpCardTarget());
        levelText.text = "关卡：" + ConstrainsProperty.Level.ToString();
        gameIsPause = false;
        timeNormar = timer.timeRemaining / 3;       
        if (LevelManager.instance.currentDataLevel.isColectItems)
        {
            iconGiftItems.sprite = giftScriptable.itemsForGifts[ItemsRewardData.Instance.IdGiftItems].iconImage;
        }
        if (ConstrainsProperty.ClockOn == 1 && ItemsRewardData.Instance.TimeExtra >= 0)
        {
            spawnExtraTime_Vfx.Play();
            GetExtraTime(1, firstPosItems.position);
        }
       // CheckNetWork();
        eventParams.Clear();
        eventParams.Add(StringUtility.level, ConstrainsProperty.Level);
        eventParams.Add(StringUtility.current_gold, CoinManager.Instance.Coins);
        AnalyticHelper.LogEvent(StringUtility.level_start, eventParams);
    }

    private void Update()
    {
        if (isUfo)
        {
            currentTimeUfo -= Time.deltaTime;
            UfoProgrees();
            if(currentTimeUfo <= 0) 
            {
                ufoIcon.SetActive(false);
                isUfo = false;
            };
        }
    }

    public void GetBonusOverGame()
    {
        spawnExtraTime_Vfx.Play();
        GetExtraTime(1, firstPosItems.position);
    }


    public void UfoProgrees()
    {
        lerpSpeed = 3f * Time.deltaTime;
        ufoBar.fillAmount = Mathf.Lerp(ufoBar.fillAmount, (currentTimeUfo / maxTimeUfo), lerpSpeed);
      
    }

    public void GetExtraTime(int value, Vector2 firstPos)
    {
        _itemClock.GetItem(value, firstPos);
    }

    public void PlayItemsExtraTime()
    {
        clockItemsVfx.Play();
    }

    public void PauseGame()
    {
        GameManager.instance.isPoup = true;
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        timer.timerIsRunning = false;
        gameIsPause = true;
        pausePanel.gameObject.SetActive(true);
       // poup_Items.GetComponent<RectTransform>().DOAnchorPos(new Vector2(rectOffPos.x, rectOffPos.y), 0.8f);      
    }

    IEnumerator DelaySetUpCardTarget()
    {
        
        for (int i = 0; i < LevelManager.instance.currentDataLevel.itemsRequireInGames.Length; i++)
        {
            UiItemsController uiItemsControllerClone = Instantiate<UiItemsController>(uiItemsController, uiItemsController.transform.parent);
            uiItemsControllerClone.gameObject.SetActive(true);
            uiItemsControllerClone.transform.DORotate(cardInit, 0.5f);
            yield return new WaitForSecondsRealtime(0.3f);
            uiItemsControllerClone.SetUpItem(LevelManager.instance.currentDataLevel.itemsRequireInGames[i]);
            uiItemsTarget.Add(uiItemsControllerClone);
            if(i == (LevelManager.instance.currentDataLevel.itemsRequireInGames.Length - 1) && isUfo)
            {
                UfoController.instance.UfoStart();
                GameManager.instance.gameStart = true;
            }
            else if (i == (LevelManager.instance.currentDataLevel.itemsRequireInGames.Length - 1))
            {
                GameManager.instance.gameStart = true;
            }
            
        }
        totalItems = uiItemsTarget.Count;
        GameManager.instance.idCheckWin = totalItems;
    }

    public void ShowSpinItems()
    {
        ItemsRewardData.Instance.totalCollectItems++;
        itemsGiftText.text = ItemsRewardData.Instance.totalCollectItems.ToString();
     
    }
  


    public void ButtonStatus(bool isActive, GameObject button)
    {
        button.transform.GetChild(0).gameObject.SetActive(!isActive);
        button.transform.GetChild(1).gameObject.SetActive(isActive);
    }


    public void ResumeGame()
    {
        gameIsPause = false;
        timer.timerIsRunning = true;
        pausePanel.gameObject.SetActive(false);
      
    }



    public void ShowPanelGameComplete()
    {            
        gameIsPause = true;
        SupportButtonsManager.instance.DisEnableSupportVfx();
        levelComplete.gameObject.SetActive(true);
        SetupStar();
        countStar.text = "X" + ItemsRewardData.Instance.totalStar.ToString();
        if (LevelManager.instance.currentDataLevel.isColectItems && ItemsRewardData.Instance.totalCollectItems > 0)
        {
            itemsGift.SetActive(true);
            iconItemsGift.sprite = giftScriptable.itemsForGifts[ItemsRewardData.Instance.IdGiftItems].iconImage;
            countGift.text = "X" + ItemsRewardData.Instance.totalCollectItems.ToString();
        }
       
    }

    public void SetupStar()
    {
        if (timer.timeRemaining <= timeNormar)
        {
            levelComplete.GetComponent<LevelCompletePanel>().ShowStarWinPanel(1);           
            ItemsRewardData.Instance.totalStar = 1;
        }
        else if (timer.timeRemaining >= timeNormar && timer.timeRemaining <= (2 * timeNormar))
        {
            levelComplete.GetComponent<LevelCompletePanel>().ShowStarWinPanel(2);          
            ItemsRewardData.Instance.totalStar = 2;
        }
        else if (timer.timeRemaining >= (2 * timeNormar))
        {
            levelComplete.GetComponent<LevelCompletePanel>().ShowStarWinPanel(3);               
            ItemsRewardData.Instance.totalStar = 3;
        }
    }




      public void CheckTotalItems(int iditems)
      {      
        for (int i = 0; i < uiItemsTarget.Count; i++)
        {
            if (uiItemsTarget[i].id_Item == iditems)
            {
                LevelManager.instance.dataItemsRequire[i].numberRequire--;
                StartCoroutine(DelayAnimCard(i));
                uiItemsTarget[i].currentItems = LevelManager.instance.dataItemsRequire[i].numberRequire;
                uiItemsTarget[i].textItems.text = uiItemsTarget[i].currentItems.ToString();
                if(LevelManager.instance.dataItemsRequire[i].numberRequire == 0)
                {
                    StartCoroutine(DelayCarFinsh(i));
                    GameManager.instance.idCheckWin--;
                    GameManager.instance.CheckLevelComplete();
                }
            }
        }

      }


    IEnumerator DelayCarFinsh(int c)
    {
        uiItemsTarget[c].textItems.gameObject.SetActive(false);
        uiItemsTarget[c].checkIcon.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(0.3f);
        uiItemsTarget[c].transform.DORotate(cardFinish, 0.5f);
        yield return new WaitForSecondsRealtime(0.5f);
        uiItemsTarget[c].finish_Vfx.Play();
        yield return new WaitForSecondsRealtime(0.2f);
        uiItemsTarget[c].transform.DOScale(scaleFinish, 0.5f);
        yield return new WaitForSecondsRealtime(0.5f);
        uiItemsTarget[c].gameObject.SetActive(false);
       

    }

    IEnumerator DelayAnimCard(int b)
    {
        uiItemsTarget[b].check_Vfx.Play();
        uiItemsTarget[b].transform.DOScale(maxScale, 0.3f);
        yield return new WaitForSeconds(0.2f);
        uiItemsTarget[b].transform.DOScale(minScale, 0.3f);
    }


    public void CheckTotalCurrentItems(int iditems)
    {      
        for (int i = 0; i < uiItemsTarget.Count; i++)
        {
            if (uiItemsTarget[i].id_Item == iditems)
            {
                LevelManager.instance.dataItemsRequire[i].numberRequire++;
                uiItemsTarget[i].currentItems = LevelManager.instance.dataItemsRequire[i].numberRequire;
                uiItemsTarget[i].textItems.text = uiItemsTarget[i].currentItems.ToString();
               
            }
        }

    }

   
    public void PlayRandomWinVfx(bool isPlay)
    {
        int randomIndex = Random.Range(0, win_Vfxs.Length);
        if (isPlay)
        {
            win_Vfxs[randomIndex].Play();
        }
        else
        {
            win_Vfxs[randomIndex].Stop();
        }
       
    }
    public void ActionStop()
    {
        SoundManager.Instance.PlayEffect(SoundList.sound_PowerStop_sfx);
        vfx_StopPower.Play();
        stopItemVfx.SetActive(true);
        GameManager.instance.StopItemsAction();
        GameManager.instance.stopItemsReady = false;
        SupportButtonsManager.instance.CheckShowAddStop();
    }

    public void CheckNetWork()
    {
        StartCoroutine(ConstrainsProperty.CheckInternetConnection((isConnected) =>
        {
            if (!isConnected)
            {
                checkNetworkPanel.gameObject.SetActive(true);
            }
        }));
    }
}
