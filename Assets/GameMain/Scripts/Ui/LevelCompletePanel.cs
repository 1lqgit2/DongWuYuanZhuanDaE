using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class LevelCompletePanel : MonoBehaviour
{
    [SerializeField] TimeDataScriptable timeGamePlay;
    public List<NewItemsCollect> newItemsCollects;
  //  private int totalNewItems;
    public Button btnContinue;
  //  public GameObject itemsCollect;
    public Vector3 scaleTarget;
    public List<GameObject> star;
  //  private bool isScale;
    public TextMeshProUGUI timeText;
    [SerializeField] private Vector2[] rectStarPos;
    private Dictionary<string, object> eventParams = new Dictionary<string, object>();
    private void Awake()
    {
        btnContinue.onClick.AddListener(ContinueGame);

    }
    // Start is called before the first frame update
    void Start()
    {
        DisplayFinishTime(GameManager.instance.timer.timeRemaining);
       // ItemsRewardData.Instance.totalItemsZoo += 1;
       // ItemsRewardData.Instance.AddIndexAnimal();
        ConstrainsProperty.StarReward = 0;
        ConstrainsProperty.CollectReward = 0;
        ConstrainsProperty.AnimalReward = 0;
    }
    private void Update()
    {
      /*  if (isScale)
        {
            itemsCollect.transform.DOScale(scaleTarget, 1f);
        }*/
    }
    public void ShowStarWinPanel(int index)
    {
        StartCoroutine(LevelCompletePanelStarDelay(index));
        // ShowNewItemsCollect();
      
        eventParams.Clear();
        eventParams.Add(StringUtility.level, ConstrainsProperty.Level);
        eventParams.Add(StringUtility.timeplayed, CoinManager.Instance.Coins);//Time choi
        AnalyticHelper.LogEvent(StringUtility.level_complete, eventParams);
    }
    
    IEnumerator LevelCompletePanelStarDelay(int indexStar)
    {
        for(int i = 0; i < indexStar; i++)
        {          
            SoundManager.Instance.PlayEffect(SoundList.sound_star_collect);
            Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
            star[i].GetComponent<RectTransform>().DOAnchorPos(new Vector2(rectStarPos[i].x, rectStarPos[i].y), 0.8f);
            yield return new WaitForSecondsRealtime(0.5f);
        }
        //yield return new WaitForSecondsRealtime(0.3f);
       // isScale = true;
    }



    public void ShowNewItemsCollect()
    {
       // newItemsCollects[0].gameObject.SetActive(true);
        for (int i = 0; i < LevelManager.instance.dataItemsRequire.Count; i++)
        {
            if (LevelManager.instance.dataItemsRequire[i].isNewItem)
            {
                newItemsCollects[0].SetUpItem(LevelManager.instance.currentDataLevel.itemsRequireInGames[i]);
            }
        }

    }

   
    // 3 5 7 9
    public void ContinueGame()
    {
        ItemsRewardData.Instance.totalItemsZoo += 1;
        ItemsRewardData.Instance.AddIndexAnimal();           
        // 关卡通过后进入下一关：按 RemoteConfig.LevelShowAds（默认第 5 关起）展示插屏广告
        if (ConstrainsProperty.Level >= RemoteConfig.Instance.LevelShowAds) {
            IronSourceManager.Instance.ShowInterWaitTime(() =>             // ====> ############################################## 15
            {
               
            }, (result) =>
            {
                switch (result)
                {
                    default:
                    case ShowAdsResult.AdsNotAvailable:
                        break;
                }
            }, "LevelCompletePanel");
        }
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);    
        ConstrainsProperty.Level++;
        if (ConstrainsProperty.Level > SceneManager.sceneCountInBuildSettings - 2)
        {
            ConstrainsProperty.Level = 1;
        }
        ConstrainsProperty.PassLevel(ConstrainsProperty.LevelShow);
        ConstrainsProperty.LevelShow++;
        LevelManager.instance.ResetDataLevel();       
        if (ConstrainsProperty.Level <= 2)
        {
            LevelLoader.Instance.LoadGamePlay(true);
        }
        else
        {
            LevelLoader.Instance.LoadGameMenu(true);
        }

    }

    void DisplayFinishTime(float timeToDisplay)
    {
        timeToDisplay += 1;
        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);
        timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

  
 



}
