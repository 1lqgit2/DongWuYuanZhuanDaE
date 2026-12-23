using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

//源码网站 开vpn全局模式打开 https://web3incubators.com/
//客服联系方式 https://web3incubators.com/kefu.html
public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public List<GameObject> tileBar;
    public List<GameObject> itemsInCurrentLevel;
    public List<GameObject> collectedList;
    public List<GameObject[]> newList;
    public List<GameObject> itemsToturial;
    public List<GameObject> ufoList;
    private List<int> group; 
    public Transform targetBar;
   // public Transform targetPropsBar;
    public Timer timer;  
    public GameObject mainCamera;
    public GameObject match3ExplosionVFX;
    public GameObject giftItemsVfx;
    public GameObject spinItemsVfx;
    public GameObject returnItemsVfx;
    public GameObject clockItemsVfx;
    public int idCheckWin;
    public float clockPowerupTimeRemaining;
    public bool stopItemsReady = true;
    public bool gameOver;
    public bool gameStart = false;
    public bool clockPowerup;
    public bool shuffle = false;
    private bool isMerging = false;
    private bool isWinShow = true;
    private bool isClear = false;
    public bool isUfo = false;
    public bool isPoup = false;
    private Vector3 _tempVector3;
    public bool isCollect = false;
    public bool isAlert = true;
    public bool isMatch = false;
    private void Awake()
    {
        instance = this;      
          
    }

    void Start()
    {
        gameOver = false;
        isAlert = true;
        isMatch = false;
        isCollect = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver == false && InGameUiManager.gameIsPause == false )
        {
            MoveItemToItemList();
            MatchPointsAndMove();        
            if (isUfo)
            {             
                UfoMoveToItems();
                MatchItemsUfo();
                ResetListItems();
            }
          
        }
        
    }

    public void EnableExtraTime()
    {       
            timer.SetTextExtraTime();
            ItemsRewardData.Instance.SpenTimeExtra(1);       
    }

    public void CheckLevelComplete()
    {
        if(gameOver == false && InGameUiManager.gameIsPause == false && idCheckWin == 0 && isWinShow )
        {
            SoundManager.Instance.StopBGM();
            SupportButtonsManager.instance.SetActiveClock(false);
            GameComplete();
        }
    }

    public void CheckLowTileBar()
    {
        if (tileBar.Count == 6 && !isMerging)
        {
            BlinkTitleBar.instance.isBlink = true;
        }
        else if(tileBar.Count < 6)
        {
            BlinkTitleBar.instance.SetCurrentColor();
        }           
    }

    public void SetBlinkCurrentItems()
    {
        BlinkTitleBar.instance.TitleCurrentBlink(tileBar.Count - 1);
    }
    public void SetBlinkToturialItems()
    {
        BlinkTitleBar.instance.TitleCurrentBlink(tileBar.Count);
    }

    public void MatchPointsAndMove()
    {      
        var group = tileBar
       .Where(x => x.gameObject != null)
       .Select(x => new { Item = x, Id = x.GetComponent<ItemId>().id })
       .GroupBy(x => x.Id)
       .Where(g => g.Count() == 3)
       .Select(g => g.Key)
       .ToList();
        if (group.Count > 0 )
        {
            collectedList = new List<GameObject>();
            collectedList = tileBar.FindAll(x => x.GetComponent<ItemId>().id == group[0]);
            isMerging = true;
            if(collectedList.Count > 0)
            {
                isMatch = true;
            }
            else
            {
                isMatch = false;
            }
            group.Remove(0);
            if (isMatch) { StartCoroutine(MergeItem(0)); }
                     
        }
       
        CheckBarLimit();
    }
    IEnumerator MergeItem(int i)
    {
        yield return new WaitForSeconds(0.7f);
        if (collectedList.Count > 0)
        {
            collectedList.ElementAt(i).GetComponent<ItemId>().isInTileBar = false;
            collectedList.ElementAt(i + 2).GetComponent<ItemId>().isInTileBar = false;
            collectedList.ElementAt(i).transform.DOMove(collectedList.ElementAt(i + 1).transform.position, 0.1f);
            collectedList.ElementAt(i + 2).transform.DOMove(collectedList.ElementAt(i + 1).transform.position, 0.1f);   
            for (int j = 0; j < collectedList.Count; j++)
            {
                collectedList[j].SetActive(false);
                tileBar.Remove(collectedList[j]);
            }               
            SoundManager.Instance.PlayEffect(SoundList.sound_sfx_match_items);
            Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeLongBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
            GameObject matchVfx = Instantiate(match3ExplosionVFX, new Vector3(collectedList.ElementAt(i + 1).transform.position.x, collectedList.ElementAt(i + 1).transform.position.y + 0.36f, collectedList.ElementAt(i + 1).transform.position.z + 0.15f), Quaternion.identity);
            matchVfx.transform.parent = targetBar.transform.GetChild(i + 1).transform;            
            collectedList.Clear();
            isMerging = false;
            CheckLowTileBar();
            ResetListItems();
            isMatch = false;
        }
    }

    public void CheckBarLimit()
    {
        if (tileBar.Count >= 7)
        {
            if (!isMerging && !tileBar[6].GetComponent<ItemId>().isCollectItems && !isClear && isAlert )
            {
                SoundManager.Instance.StopBGM();
                timer.timerIsRunning = false;
                gameOver = true;
                gameStart = false;
                OutOfSpaceGameOver();
                isPoup = true;
                isAlert = false;
               
            }
        }
    }



//######################################################## Start for ufo
    public void MatchItemsUfo()
    {
        var group = ufoList
       .Where(x => x.gameObject != null)
       .Select(x => new { Item = x, Id = x.GetComponent<ItemId>().id })
       .GroupBy(x => x.Id)
       .Where(g => g.Count() == 3)
       .Select(g => g.Key)
       .ToList();
        if (group.Count > 0)
        {
            collectedList = new List<GameObject>();
            collectedList = ufoList.FindAll(x => x.GetComponent<ItemId>().id == group[0]);
            isMerging = true;
            group.Remove(0);
            StartCoroutine(MergeItemUfo()); // 0

        }
    }

    IEnumerator MergeItemUfo() // int i
    {
        yield return new WaitForSeconds(0.5f); //0.8
        if (collectedList.Count > 0)
        {
            StartCoroutine(SetActionUfoItems());
            StartCoroutine(MergeItemUfoDelay());
        }
    }
    IEnumerator SetActionUfoItems()
    {
        yield return new WaitForSeconds(0.1f); //0.1
        if (collectedList.Count != 0)
        {       
            foreach (var item in collectedList)
            {
                item.SetActive(false);                
            }
           
        }
    }

    IEnumerator MergeItemUfoDelay()
    {
        yield return new WaitForSeconds(0.1f);
        if (collectedList.Count != 0)
        {
            foreach (GameObject ob in collectedList)
            {
                ufoList.Remove(ob);
            }
            collectedList.Clear();
            isMerging = false;         
        }
    }

    //######################################################## End for ufo

    public void EnableCompent(GameObject newlySpawnObject)
    {      
        if (newlySpawnObject.GetComponent<ItemId>().isBird)
        {
            newlySpawnObject.GetComponent<Animator>().SetTrigger("Idle");
        }
        newlySpawnObject.GetComponent<Collider>().enabled = true;
        newlySpawnObject.GetComponent<ItemsController>().enabled = true;
        newlySpawnObject.GetComponent<ItemsController>().EnableNavemesh();
        newlySpawnObject.GetComponent<ItemsController>().StartMove();
    }


    public void MoveItemToItemList()
    {
        var idMapping = tileBar
       .Where(x => x.gameObject != null)
       .Select(x => x.GetComponent<ItemId>().id)
       .Distinct()
       .Select((id, index) => new { id, index })
       .ToDictionary(x => x.id, x => x.index);
        tileBar = tileBar
        .OrderBy(x => x.gameObject == null ? -1 : (idMapping.TryGetValue(x.GetComponent<ItemId>().id, out var index) ? index : -1))
        .ToList();
        for (int i = 0; i < tileBar.Count; i++)
        {
            if (tileBar[i].gameObject != null)
            {
                switch (tileBar[i].GetComponent<ItemId>().idScale)  // id tang scale giam
                {
                    case 1:
                        _tempVector3 = Vector3.one * 1f;
                        break;
                    case 2:
                        _tempVector3 = Vector3.one * 0.9f;
                        break;
                    case 3:
                        _tempVector3 = Vector3.one * 0.8f;
                        break;
                    case 4:
                        _tempVector3 = Vector3.one * 0.7f;
                        break;
                    case 5:
                        _tempVector3 = Vector3.one * 0.6f;
                        break;
                    case 6:
                        _tempVector3 = Vector3.one * 0.5f;
                        break;
                    case 7:
                        _tempVector3 = Vector3.one * 0.4f;
                        break;
                    case 8:
                        _tempVector3 = Vector3.one * 0.3f;
                        break;
                    case 9:
                        _tempVector3 = Vector3.one * 0.2f;
                        break;
                    case 10:
                        _tempVector3 = Vector3.one * 0.1f;
                        break;
                    default:
                        break;
                }
                if (tileBar.ElementAt(i).GetComponent<ItemId>().isInTileBar)
                {
                    if (tileBar.ElementAt(i).GetComponent<ItemId>().isCollectItems)
                    {
                        tileBar.ElementAt(i).transform.parent = targetBar.transform.GetChild(i).transform;
                        tileBar.ElementAt(i).GetComponent<ItemsCollectChallenge>().Fly(_tempVector3);
                        StartCoroutine(DelayMergerCollectItems());
                    }
                    if(tileBar.ElementAt(i).GetComponent<ItemId>().isItems)
                    {
                        tileBar.ElementAt(i).transform.parent = targetBar.transform.GetChild(i).transform;
                        tileBar.ElementAt(i).GetComponent<ItemCollect>().Fly(_tempVector3);
                    }
                    if (tileBar.ElementAt(i).GetComponent<ItemId>().isToturial)
                    {
                        tileBar.ElementAt(i).transform.parent = targetBar.transform.GetChild(i).transform;
                        tileBar.ElementAt(i).GetComponent<TouchToturial>().Fly(_tempVector3);
                    }
                  
                }             
               
               
            }
        }
    }


    public void UfoMoveToItems()
    {
        var orderedList = ufoList.GroupBy(x => x.gameObject == null ? -1 : x.GetComponent<ItemId>().id).Select(y => y.Key).ToList();
        ufoList = ufoList.OrderBy(x => x.gameObject == null ? -1 : orderedList.IndexOf(x.GetComponent<ItemId>().id)).ToList();
        for (int i = 0; i < ufoList.Count; i++)
        {
            if (ufoList[i].gameObject != null)
            {              
                if (ufoList.ElementAt(i).GetComponent<ItemId>().isUfo)
                {
                    ufoList.ElementAt(i).transform.DOMove(UfoController.instance.pointItems.position, 1.8f).OnComplete(() =>
                    {
                        ufoList.ElementAt(i).transform.localScale = ufoList.ElementAt(i).GetComponent<ItemId>().scale * 0.5f;                     
                    });                                 
                }
               
            }
        }
    }


    IEnumerator DelayMergerCollectItems()
    {
        yield return new WaitForSecondsRealtime(0.6f);
        for (int i = 0; i < tileBar.Count; i++)
        {
            if (tileBar[i].GetComponent<ItemId>().isCollectItems && isCollect)
            {                
                SoundManager.Instance.PlayEffect(SoundList.items_collect_ingame);
                Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeLongBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
                GameObject giftVfx = Instantiate(giftItemsVfx, new Vector3(targetBar.transform.GetChild(i).transform.position.x, targetBar.transform.GetChild(i).transform.position.y + 0.39f, targetBar.transform.GetChild(i).transform.position.z + 0.15f), Quaternion.identity);
                giftVfx.transform.parent = targetBar.transform.GetChild(i).transform;
                InGameUiManager.instance.ShowSpinItems();
                Destroy(tileBar[i]);
                tileBar.Remove(tileBar[i]);
                isCollect = false;
                break;
            }
        }

    }

    public void OutOfSpaceGameOver()
    {
        gameOver = true;
        clockPowerup = true;
        ItemsRewardData.Instance.isReward = false;
        StartCoroutine(OutOfSpaceGameOverDelay());
    }

    IEnumerator OutOfSpaceGameOverDelay()
    {
        yield return new WaitForSeconds(0.1f);
        LevelLosePanel.instance.ShowOutSpacePanelGameOver();
    }

    public void ContinueGameOutOfSpace()
    {
        gameOver = false;
        clockPowerup = false;
        timer.timerIsRunning = true;
        isClear = true;
        gameStart = true;
        StartCoroutine(DelayClearActionTilebar());
        SoundManager.Instance.PlayBGM(SoundList.background_sound);
    }

    public void ContinueGameTimeIsUp()
    {
        gameOver = false;
        InGameUiManager.instance.GetBonusOverGame();
        StartCoroutine(TimeUpGameOverDelay());
    }

    IEnumerator TimeUpGameOverDelay()
    {
        yield return new WaitForSeconds(3f);
        timer.timerIsRunning = true;       
        SoundManager.Instance.PlayBGM(SoundList.background_sound);
    }


    void GameComplete()
    {
        SoundManager.Instance.PlayEffect(SoundList.sound_sfx_level_win);
        timer.timerIsRunning = false;
        StartCoroutine(GameCompleteDelay());
        ItemsRewardData.Instance.isReward = true;
        isWinShow = false;

    }


    IEnumerator GameCompleteDelay()
    {
        yield return new WaitForSecondsRealtime(1f);
        InGameUiManager.instance.ShowPanelGameComplete();
    }

    public void ReturnItemsAction()
    {
        StartCoroutine(DelayUndoItems());
    }


    IEnumerator DelayUndoItems()
    {        
        isPoup = false;
        if (tileBar.Count != 0 && !gameOver)
        {
            for (int i = tileBar.Count - 1; i >= 0; i--)
            {
                if (tileBar[i] != null && tileBar[i].GetComponent<ItemId>().isItems)
                {                                      
                    GameObject eraserObject = Instantiate(tileBar[i], tileBar[i].transform.position, tileBar[i].transform.rotation);
                    eraserObject.transform.localScale = eraserObject.GetComponent<ItemId>().scale;
                    tileBar[i].SetActive(false);
                    tileBar.RemoveAt(i);
                    eraserObject.GetComponent<ItemId>().isInTileBar = false;
                    Vector3 newItemSpawn = RandomPointOnMesh.Instance.GetPointSpawned();
                    eraserObject.GetComponent<Animator>().SetTrigger("Hit");
                    yield return new WaitForSecondsRealtime(0.2f);
                    BlinkTitleBar.instance.BlinkPushItems(i);
                    eraserObject.transform.DOMove(newItemSpawn, 1.5f).OnComplete(() =>
                    {
                        EnableCompent(eraserObject);
                    });
                    InGameUiManager.instance.CheckTotalCurrentItems(eraserObject.GetComponent<ItemId>().id);               
                    if (!eraserObject.GetComponent<ItemId>().isToturial)
                    {
                        itemsInCurrentLevel.Add(eraserObject);
                    }
                    CheckLowTileBar();
                    ItemsSupportData.Instance.RemoveReturnItems();
                    SupportButtonsManager.instance.CheckShowAddReturn();
                    break;
                }

            }

        }
    }


    IEnumerator DelayClearActionTilebar()
    {
        if (tileBar.Count != 0 && !gameOver)
        {
            for (int i = tileBar.Count - 1; i >= 0; i--)
            {
                yield return new WaitForSecondsRealtime(0.5f);
                if (tileBar[i] != null)
                {                                    
                    GameObject eraserObject = Instantiate(tileBar[i], tileBar[i].transform.position, tileBar[i].transform.rotation);
                    eraserObject.transform.localScale = eraserObject.GetComponent<ItemId>().scale;
                    tileBar[i].SetActive(false);
                    tileBar.Remove(tileBar[i]);
                    Vector3 newItemSpawn = RandomPointOnMesh.Instance.GetPointSpawned();
                    BlinkTitleBar.instance.ClearTitleBarAction(i);
                    eraserObject.GetComponent<Animator>().SetTrigger("Hit");
                    yield return new WaitForSecondsRealtime(0.2f);
                    eraserObject.transform.DOMove(newItemSpawn, 1.5f).OnComplete(() =>
                    {
                        EnableCompent(eraserObject);
                    });
                    InGameUiManager.instance.CheckTotalCurrentItems(eraserObject.GetComponent<ItemId>().id);                                   
                    itemsInCurrentLevel.Add(eraserObject);
                    CheckLowTileBar();
                }
                if(i == 0)
                {
                    isAlert = true;
                    isPoup = false;
                    tileBar.Clear();
                    isClear = false;
                    gameStart = true;
                }
            }
        }

      
    }

    public void FrezzeTimeAction()
    {
        if (!gameOver && clockPowerupTimeRemaining <= 0)
        {
            timer.SetTextFreeze();
            clockPowerup = true;
            clockPowerupTimeRemaining = 15f;
            ItemsSupportData.Instance.RemoveFreezeItems();
            SupportButtonsManager.instance.CheckShowAddFreeze();
        }
       
    }

    public void StopItemsAction()
    {
        if (!gameOver)
        {         
            for (int i = 0; i < itemsInCurrentLevel.Count; i++)
            {
             itemsInCurrentLevel[i].GetComponent<ItemsController>().SetFreeze();
            }
            ItemsSupportData.Instance.RemoveStopPowerItems();
        }
    }

    public void SuggestItemsAction()
    {
        ResetListItems();
        isPoup = false;
        if (tileBar.Count > 0)
        {
            //var tempGroup = tileBar.GroupBy(x => x.gameObject == null ? -1 : x.GetComponent<ItemId>().id).Where(g => g.Count() == 2).Select(y => y.Key).ToList();
            var tempGroup = tileBar
           .Where(x => x.gameObject != null)
           .Select(x => new { Item = x, Id = x.GetComponent<ItemId>().id })
           .GroupBy(x => x.Id)
           .Where(g => g.Count() == 2)
           .Select(g => g.Key)
           .ToList();
            if (tileBar.Count < 7 && tempGroup.Count > 0)
            {
                for (int i = 0; i < LevelManager.instance.currentDataLevel.itemsRequireInGames.Length; i++)
                {
                    if (LevelManager.instance.currentDataLevel.itemsRequireInGames[i].numberRequire > 0)
                    {
                        for (int j = 0; j < tempGroup.Count; j++)
                        {
                            if(LevelManager.instance.currentDataLevel.itemsRequireInGames[i].id == tempGroup[j])
                            {
                            TargetGroupItems(tempGroup[j]);
                            }
                            else
                            {
                            if (tileBar.Count < 6)
                            {
                                ItemsSupportData.Instance.RemoveMangetIngame();
                                for (int k = 0; k < tileBar.Count; k++)
                                {
                                    if (tileBar[k].GetComponent<ItemId>().id == LevelManager.instance.currentDataLevel.itemsRequireInGames[i].id)
                                    {
                                        GetTargetItems(tileBar[k]);                                          
                                       // break;
                                    }
                                    else
                                    {
                                        if(tileBar.Count < 5)
                                        {
                                            DoTargetItems();                                               
                                        }
                                    }                                        
                                }
                            }
                            continue;
                            }                            
                        }
                    }
                    else
                    {
                        continue;
                    }                   
                }                
            }
            else if (tileBar.Count < 6)
            {
                ItemsSupportData.Instance.RemoveMangetIngame();
                for (int i = 0; i < LevelManager.instance.currentDataLevel.itemsRequireInGames.Length; i++)
                {               
                if (LevelManager.instance.currentDataLevel.itemsRequireInGames[i].numberRequire > 0)
                {
                        
                    for (int j = 0; j < tileBar.Count; j++)
                    {
                        if (tileBar[j].GetComponent<ItemId>().id == LevelManager.instance.currentDataLevel.itemsRequireInGames[i].id)
                        {
                            GetTargetItems(tileBar[j]);
                           // break;
                        }
                        else
                        {
                            if (tileBar.Count < 5)
                            {
                                DoTargetItems();
                            }
                            else if (tileBar.Count < 6)
                            {
                                continue;
                            }
                            continue;
                        }                                                      
                    }
                }
                else
                {
                    continue;
                }    
                }
            }
            else
            {
                return;
            }
        }
        else       
        {
            ItemsSupportData.Instance.RemoveMangetIngame();
            DoTargetItems();
        }
      
    }

    public void TargetGroupItems(int idGroup)
    {
        foreach (var item in itemsInCurrentLevel)
        {
            //var pencilGroup = tileBar.GroupBy(x => x.gameObject == null ? -1 : x.GetComponent<ItemId>().id).Where(g => g.Count() == 3).Select(y => y.Key).ToList();
            var pencilGroup = tileBar
           .Where(x => x.gameObject != null)
           .Select(x => new { Item = x, Id = x.GetComponent<ItemId>().id })
           .GroupBy(x => x.Id)
           .Where(g => g.Count() == 3)
           .Select(g => g.Key)
           .ToList();

            if (pencilGroup.Count < 1)
            {
                if (item.GetComponent<ItemId>().id == idGroup)
                {
                    item.GetComponent<ItemsController>().StopMove();
                    item.GetComponent<ItemsController>().DisEnableNavemesh();
                    item.GetComponent<ItemsController>().enabled = false;
                    item.GetComponent<Animator>().SetTrigger("Hit");
                    item.transform.localScale = item.GetComponent<ItemId>().scale * 2f;
                    InGameUiManager.instance.CheckTotalItems(item.GetComponent<ItemId>().id);
                    tileBar.Add(item);
                    item.GetComponent<ItemId>().isInTileBar = true;
                    item.transform.rotation = Quaternion.identity;
                    item.transform.Rotate(-47.321f, 180f, 0f, Space.Self);
                    item.GetComponent<Collider>().enabled = false;
                    CheckLowTileBar();
                    ItemsSupportData.Instance.RemoveMangetIngame();
                    return;
                }

            }

        }
    }


    public void GetTargetItems(GameObject itemTarget)
    {
        foreach (var item in itemsInCurrentLevel)
        {
            //var pencilGroup = tileBar.GroupBy(x => x.gameObject == null ? -1 : x.GetComponent<ItemId>().id).Where(g => g.Count() == 3).Select(y => y.Key).ToList();
            var pencilGroup = tileBar
            .Where(x => x.gameObject != null)
            .Select(x => new { Item = x, Id = x.GetComponent<ItemId>().id })
            .GroupBy(x => x.Id)
            .Where(g => g.Count() == 3)
            .Select(g => g.Key)
            .ToList();

            if (pencilGroup.Count < 1)
            {
                if (item.GetComponent<ItemId>().id == itemTarget.GetComponent<ItemId>().id)
                {
                    item.GetComponent<ItemsController>().StopMove();
                    item.GetComponent<ItemsController>().DisEnableNavemesh();
                    item.GetComponent<ItemsController>().enabled = false;
                    item.GetComponent<Animator>().SetTrigger("Hit");
                    item.transform.localScale = item.GetComponent<ItemId>().scale * 2f;
                    InGameUiManager.instance.CheckTotalItems(item.GetComponent<ItemId>().id);
                    tileBar.Add(item);
                    item.GetComponent<ItemId>().isInTileBar = true;
                    item.transform.rotation = Quaternion.identity;
                    item.transform.Rotate(-47.321f, 180f, 0f, Space.Self);
                    item.GetComponent<Collider>().enabled = false;
                    CheckLowTileBar();
                   
                }
            }

        }
    }

    public void DoTargetItems()
    {
        for (int i = 0; i < LevelManager.instance.currentDataLevel.itemsRequireInGames.Length; i++)
        {
            if (LevelManager.instance.currentDataLevel.itemsRequireInGames[i].numberRequire > 0)
            {
                for (int j = 0; j < itemsInCurrentLevel.Count; j++)
                {
                    if (itemsInCurrentLevel[j].GetComponent<ItemId>().id == LevelManager.instance.currentDataLevel.itemsRequireInGames[i].id)
                    {
                        GetTargetItems(itemsInCurrentLevel[j]);
                    }
                }
            }


        }
    }

    public void ResetListItems()
    {
        for(int i = 0; i < itemsInCurrentLevel.Count; i++)
        {
            if (!itemsInCurrentLevel[i].activeInHierarchy)
            {
                itemsInCurrentLevel.Remove(itemsInCurrentLevel[i]);
            }
        }
       
    }

    public void CheckHandToturial()
    {
        for(int i = 0; i < itemsToturial.Count; i++)
        {
            if(ConstrainsProperty.CountItems <= 2)
            {
                itemsToturial[ConstrainsProperty.CountItems].GetComponent<TouchToturial>().hand.SetActive(true);
            }
            
        }
    }

    public void UfoItemsAction()
    {     
        GameObject luckyItem = itemsInCurrentLevel[Random.Range(0, itemsInCurrentLevel.Count)];
        foreach (var item in itemsInCurrentLevel)
        {
            var pencilGroup = ufoList
           .Where(x => x.gameObject != null)
           .Select(x => new { Item = x, Id = x.GetComponent<ItemId>().id })
           .GroupBy(x => x.Id)
           .Where(g => g.Count() == 3)
           .Select(g => g.Key)
           .ToList();
            if (pencilGroup.Count < 1)
            {                   
                if (item.GetComponent<ItemId>().id == luckyItem.GetComponent<ItemId>().id)
                {
                item.GetComponent<ItemsController>().StopMove();
                item.GetComponent<ItemsController>().DisEnableNavemesh();
                item.GetComponent<ItemsController>().enabled = false;
                InGameUiManager.instance.CheckTotalItems(item.GetComponent<ItemId>().id);
                ufoList.Add(item);
                item.GetComponent<ItemId>().isUfo = true;            
                item.transform.rotation = Quaternion.identity;
                item.transform.Rotate(-47.321f, 180f, 0f, Space.Self);
                item.GetComponent<Collider>().enabled = false;                        
                }
            }
        }
        
        
    }




}