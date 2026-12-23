using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;


public class GetItemObject : MonoBehaviour
{
    Vector2 first;
    Vector2 last;
    int count;
    public GameObject pItem;
    public ItemGetType itemGetType;

    public void GetItem(int value, Vector2 f)
    {
        if (value <= 5)
        {
            count = value;           
        }
        else if (value <= 10 && value > 5)
        {
            count = value;
        }
        else if (value > 10 && value <= 50)
        {
            count = 10;
        }
        else if (value > 50 && value <= 100)
        {
            count = 7;
        }
        else if (value > 100 && value <= 300)
        {
            count = 9;
        }
        else if (value > 300 && value <= 500)
        {
            count = 11;
        }
        else if (value > 500 && value <= 1000)
        {
            count = 13;
        }
        else
        {
            count = 20;
        }

        first = f;
        switch (itemGetType)
        {          
            case ItemGetType.Coins:
                last = GetComponent<GetItem>().posCoins.position;            
                break;
            case ItemGetType.UfoBooster:
                last = GetComponent<GetItem>().posUfo.position;               
                break;
            case ItemGetType.Freezee:
                last = GetComponent<GetItem>().posItem.position;              
                break;
            case ItemGetType.Return:
                last = GetComponent<GetItem>().posItem.position;
                break;
            case ItemGetType.Suggest:
                last = GetComponent<GetItem>().posItem.position;
                break;
            case ItemGetType.Stop:
                last = GetComponent<GetItem>().posItem.position;
                break;
            case ItemGetType.Star:
                last = GetComponent<GetItem>().posStar.position;
                break;
            case ItemGetType.Collect:
                last = GetComponent<GetItem>().posCollect.position;
                break;
            case ItemGetType.Clock:
                last = GetComponent<GetItem>().posClock.position;
                break;
            case ItemGetType.ExtraTime:
                last = GetComponent<GetItem>().posExtratime.position;
                break;
            case ItemGetType.Animal:
                last = GetComponent<GetItem>().posAnimal.position;
                break;
            case ItemGetType.FrozeTime:
                last = GetComponent<GetItem>().posTimeShow.position;
                break;
            case ItemGetType.StopAction:
                last = GetComponent<GetItem>().posStopAction.position;
                break;
            case ItemGetType.Heart:
                last = GetComponent<GetItem>().posHeart.position;
                break;
            case ItemGetType.RefillHeart:
                last = GetComponent<GetItem>().posRefillHeart.position;
                break;
            case ItemGetType.IconGift:
                last = GetComponent<GetItem>().posIconGift.position;
                break;
            case ItemGetType.coinIap:
                last = GetComponent<GetItem>().posItemIap.position;
                break;
            case ItemGetType.HeathIap:
                last = GetComponent<GetItem>().posHeathIap.position;
                break;
            case ItemGetType.mangetIap:
                last = GetComponent<GetItem>().posItemIap.position;
                break;
            case ItemGetType.undoIap:
                last = GetComponent<GetItem>().posItemIap.position;
                break;
            case ItemGetType.freezeIap:
                last = GetComponent<GetItem>().posItemIap.position;
                break;
            case ItemGetType.stopIap:
                last = GetComponent<GetItem>().posItemIap.position;
                break;
            case ItemGetType.ufoIap:
                last = GetComponent<GetItem>().posItemIap.position;
                break;
            case ItemGetType.clockIap:
                last = GetComponent<GetItem>().posItemIap.position;
                break;
           

        }
        for (int i = 0; i < count; i++)
        {
            StartCoroutine(SpwanCoinCo());
        }
        // 0.5 =====>(A)
        transform.DOMove(transform.position, 1f).OnComplete(() =>
        {
            switch (itemGetType)
            {
                case ItemGetType.Coins:
                    PanelRewardManager.instance.GetCoinVfx();
                    ItemsGameMenu.Instance.SetCoin(value);
                    if (ItemsRewardData.Instance.is_ZooReward)
                    {                      
                        ZooRewardManager.instance.SetNewMissionZoo();                      
                        PanelRewardManager.instance.SetActiveOnBtnPlay(true);                      
                    }
                    if (ItemsRewardData.Instance.is_Collect)
                    {
                        PanelRewardManager.instance.SetNewMissionCollect();
                    }
                    break;
                case ItemGetType.UfoBooster:
                    PanelRewardManager.instance.GetItemsVfx();                   
                    break;
                case ItemGetType.Freezee:
                    ItemsSupportData.Instance.AddFreezeInGame(value);
                    PanelRewardManager.instance.GetItemsVfx();                   
                    break;
                case ItemGetType.Return:
                    ItemsSupportData.Instance.AddReturnIngame(value);
                    PanelRewardManager.instance.GetItemsVfx();                  
                    break;
                case ItemGetType.Stop:
                    ItemsSupportData.Instance.AddStopPowerInGame(value);
                    PanelRewardManager.instance.GetItemsVfx();                 
                    break;
                case ItemGetType.Suggest:
                    ItemsSupportData.Instance.AddMangetIngame(value);
                    PanelRewardManager.instance.GetItemsVfx();                    
                    break;
                case ItemGetType.Star:                   
                    if(ConstrainsProperty.StarReward == 0)
                    {
                        PanelRewardManager.instance.PlayStarVfx();
                        ItemsRewardData.Instance.AddValueStarChest(ItemsRewardData.Instance.totalStar);
                        ItemsRewardData.Instance.totalStar = 0;
                        ConstrainsProperty.StarReward = 1;
                    }                                
                    break;              
                case ItemGetType.Collect:
                    if(ItemsRewardData.Instance.totalCollectItems > 0)
                    {
                        PanelRewardManager.instance.PlayCollect_Vfx();
                        if (ConstrainsProperty.CollectReward == 0)
                        {
                            ItemsRewardData.Instance.AddCollectChallenge(ItemsRewardData.Instance.totalCollectItems);
                            ItemsRewardData.Instance.totalCollectItems = 0;
                            ConstrainsProperty.CollectReward = 1;
                        }                                              
                    }
                    else
                    {
                        if (ItemsRewardData.Instance.is_Collect)
                        {
                            PanelRewardManager.instance.SetNewChallenge();
                        }
                    }                                    
                    break;
                case ItemGetType.Clock:
                    PanelRewardManager.instance.GetItemsVfx();                  
                    break;
                case ItemGetType.ExtraTime:
                    InGameUiManager.instance.PlayItemsExtraTime();
                    GameManager.instance.EnableExtraTime();
                    break;
                case ItemGetType.Animal:
                    ConstrainsProperty.AnimalReward = 1;
                    if (ConstrainsProperty.firtZoo == 0)
                    {
                        PanelRewardManager.instance.GetAnimalItemVfx();
                        ItemsRewardData.Instance.AddValueAnimals(1);
                        ConstrainsProperty.IndexImageColect++;
                        ConstrainsProperty.firtZoo = 1;
                    }
                    else
                    {
                        PanelRewardManager.instance.GetAnimalItemVfx();
                        ItemsRewardData.Instance.AddValueAnimals(ItemsRewardData.Instance.totalItemsZoo);
                        ConstrainsProperty.IndexImageColect++;
                    }                                                           
                    PanelRewardManager.instance.CheckOpenRewardItems();                                   
                    break;
                case ItemGetType.FrozeTime:
                    SupportButtonsManager.instance.FreezeClockVfx();
                    break;
                case ItemGetType.StopAction:
                    SupportButtonsManager.instance.isStop = true;
                    InGameUiManager.instance.ActionStop();
                    break;
                case ItemGetType.Heart:
                    ConstrainsProperty.TimeInfinity = 1;
                    InitScript.Instance.SetCurrentMin(15);
                    ItemsGameMenu.Instance.ActiveLivesInfinity();                   
                    break;
                case ItemGetType.RefillHeart:
                    ItemsGameMenu.Instance.SetCurrentLifes();
                    break;
                case ItemGetType.IconGift:
                    PanelRewardManager.instance.GetAnimalItemVfx();
                    PanelRewardManager.instance.SetButtonZooOff(true);
                    break;
                case ItemGetType.HeathIap:
                    ConstrainsProperty.TimeInfinity = 1;
                    ItemsGameMenu.Instance.ActiveLivesInfinity();
                    break;
                case ItemGetType.coinIap:
                    PanelRewardManager.instance.GetCoinVfx();
                    break;
                case ItemGetType.mangetIap:
                    PanelRewardManager.instance.GetItemsVfx();
                    break;
                case ItemGetType.undoIap:
                    PanelRewardManager.instance.GetItemsVfx();
                    break;
                case ItemGetType.freezeIap:
                    PanelRewardManager.instance.GetItemsVfx();
                    break;
                case ItemGetType.stopIap:
                    PanelRewardManager.instance.GetItemsVfx();
                    break;
                case ItemGetType.ufoIap:
                    PanelRewardManager.instance.GetItemsVfx();
                    break;
                case ItemGetType.clockIap:
                    PanelRewardManager.instance.GetItemsVfx();
                    break;
            }
        }).SetDelay(0.65f); //0.65
        
    }
       IEnumerator SpwanCoinCo()
       {
        float time = Random.Range(0, 0.15f);
        yield return new WaitForSeconds(time);
        Vector2 posf = Camera.main.WorldToScreenPoint(first);
        GameObject item = PoolManager.Spawn(pItem, posf, Quaternion.identity);
        item.transform.SetParent(transform, false);
        item.transform.position = first;
        item.transform.localScale = Vector3.one;
        Vector2 poss = Random.insideUnitCircle * 0.9f*100;
        item.transform.DOMove(first + poss, 0.2f).SetEase(Ease.OutSine);
        yield return new WaitForSeconds(0.15f + time);
        // DOMove(last, 1f)  =====>(B)
        item.transform.DOMove(last, 1.5f).SetEase(Ease.InCubic).OnComplete(() =>
        {
         
        });
        PoolManager.Despawn(item, 1.5f); //0.5  =====>(C)

        yield return new WaitForSeconds(0.5f);//0.25

        switch (itemGetType)
        {
            case ItemGetType.Coins:
                break;
            case ItemGetType.UfoBooster:
                break;
            case ItemGetType.Freezee:
                break;
            case ItemGetType.Return:
                break;
            case ItemGetType.Stop:
                break;
            case ItemGetType.Suggest:
                break;
            case ItemGetType.Star:
                break;
            case ItemGetType.Collect:
                break;
            case ItemGetType.Clock:
                break;
            case ItemGetType.ExtraTime:
                break;
            case ItemGetType.Animal:
                break;
            case ItemGetType.FrozeTime:
                break;
            case ItemGetType.StopAction:
                break;
            case ItemGetType.Heart:
                break;
            case ItemGetType.RefillHeart:
                break;
            case ItemGetType.IconGift:
                break;
            case ItemGetType.HeathIap:
                break;
            case ItemGetType.coinIap:
                break;
            case ItemGetType.mangetIap:
                break;
            case ItemGetType.undoIap:
                break;
            case ItemGetType.freezeIap:
                break;
            case ItemGetType.stopIap:
                break;
            case ItemGetType.ufoIap:
                break;
            case ItemGetType.clockIap:
                break;
        }
  
    
       }
}

