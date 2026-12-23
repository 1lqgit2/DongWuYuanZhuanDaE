using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class CollectEatItems : MonoBehaviour
{
    public static CollectEatItems instance;
   // public PanelRewardManager panelReward;
    public Button btnSuggestItems;
    public Button btnFreezeItems;
    public Button btnStopItems;
    public Button btnReturnItems;
    public Button btnUfoBoosterItems;
    public Button btnClockItems;
    public Button btnHeartItems;
    // public Button btnGetItemsSpin;
    [Header("GET ITEMS OBJECT")]
    public GetItemObject _itemSuggest;
    public GetItemObject _itemFreeze;
    public GetItemObject _itemReturn;
    public GetItemObject _itemStop;
    public GetItemObject _itemUfoBooster;
    public GetItemObject _itemClock;
    public GetItemObject _itemCoins;
    public GetItemObject _itemHeart;
    public Transform firstPosItems;   
    public Transform firstPosCoins;   
    public int valueCoin;
    public int valueItems;   
    [Header("SPIN REWARD")] 
    public int _valueSuggestItems;
    public int _valueFreezeItems;
    public int _valueStopItems;
    public int _valueReturnItems;
    public int _valueUfoBoosterItems;
    public int _valueClockItems;
    public int _valueHeartItems;
    public bool is_Lives = false;
    [Header("POUP REWARD")]
    public int idPoup;
    [SerializeField] PoupSetupItems[] poupSetups;
    [SerializeField] WheelPanel wheelPanel;
    private Dictionary<string, object> eventParams = new Dictionary<string, object>();
    private void Awake()
    {
        instance = this;
        btnSuggestItems.onClick.AddListener(GetItemsSuggest);
        btnStopItems.onClick.AddListener(GetItemsStop);
        btnFreezeItems.onClick.AddListener(GetItemsFreeze);
        btnReturnItems.onClick.AddListener(GetItemsReturn);
        btnUfoBoosterItems.onClick.AddListener(GetItemsUfoBooster);
        btnClockItems.onClick.AddListener(GetItemsClock);
        btnHeartItems.onClick.AddListener(GetHeartInfinity);
    }

    public void GetItemsStop()
    {
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        poupSetups[idPoup].gameObject.SetActive(false);
        StartCoroutine(DelayShowGetItemsStop());
        btnStopItems.gameObject.SetActive(false);
    }
    IEnumerator DelayShowGetItemsStop()
    {
        SoundManager.Instance.PlayEffect(SoundList.items_get_reward);
        PanelRewardManager.instance.PlayCollectVfx(true);      
        GetCoin(valueCoin, firstPosCoins.position);      
        yield return new WaitForSecondsRealtime(0.5f);
        PanelRewardManager.instance.PlayCollectVfx(true);
        GetStop(valueItems, firstPosItems.position);       
        yield return new WaitForSecondsRealtime(0.5f);
        // PanelRewardManager.instance.StopCollectVfx();
        yield return new WaitForSecondsRealtime(0.5f);
        ItemsRewardData.Instance.isOpenReward = true;
        PanelRewardManager.instance.CheckOpenRewardItems();
        SoundManager.Instance.ResumeBGM();
        eventParams.Clear();
        eventParams.Add(StringUtility.virtual_currency_name, StringUtility.coin);
        eventParams.Add(StringUtility.value, StringUtility.coin);
        eventParams.Add(StringUtility.earn_virtual_currency, eventParams);
    }


    public void GetItemsSuggest()
    {    
        poupSetups[idPoup].gameObject.SetActive(false);
        StartCoroutine(DelayShowGetItemsSuggest());
        btnSuggestItems.gameObject.SetActive(false);
      
    }
    IEnumerator DelayShowGetItemsSuggest()
    {
        SoundManager.Instance.PlayEffect(SoundList.items_get_reward);       
        PanelRewardManager.instance.PlayCollectVfx(true);
        GetCoin(valueCoin, firstPosCoins.position);     
        yield return new WaitForSecondsRealtime(0.5f);
        PanelRewardManager.instance.PlayCollectVfx(true);
        GetSuggestItems(valueItems, firstPosItems.position);
        yield return new WaitForSecondsRealtime(0.5f);
      //  PanelRewardManager.instance.StopCollectVfx();
        yield return new WaitForSecondsRealtime(0.5f);
        ItemsRewardData.Instance.isOpenReward = true;
        PanelRewardManager.instance.CheckOpenRewardItems();
        SoundManager.Instance.ResumeBGM();
        eventParams.Clear();
        eventParams.Add(StringUtility.virtual_currency_name, StringUtility.coin);
        eventParams.Add(StringUtility.value, valueCoin);
        eventParams.Add(StringUtility.earn_virtual_currency, eventParams);
    }


    public void GetItemsFreeze()
    {
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        poupSetups[idPoup].gameObject.SetActive(false);
        StartCoroutine(DelayShowGetFreeze());
        btnFreezeItems.gameObject.SetActive(false);
    }
    IEnumerator DelayShowGetFreeze()
    {
        SoundManager.Instance.PlayEffect(SoundList.items_get_reward);       
        PanelRewardManager.instance.PlayCollectVfx(true);
        GetCoin(valueCoin, firstPosCoins.position);       
        yield return new WaitForSecondsRealtime(0.5f);
        PanelRewardManager.instance.PlayCollectVfx(true);
        GetFreezeItems(valueItems, firstPosItems.position);
        yield return new WaitForSecondsRealtime(0.5f);
       // PanelRewardManager.instance.StopCollectVfx();
        yield return new WaitForSecondsRealtime(0.5f);
        ItemsRewardData.Instance.isOpenReward = true;
        PanelRewardManager.instance.CheckOpenRewardItems();
        SoundManager.Instance.ResumeBGM();
    }


    public void GetItemsReturn()
    {
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        poupSetups[idPoup].gameObject.SetActive(false);
        StartCoroutine(DelayShowGetItemsReturn());
        btnReturnItems.gameObject.SetActive(false);
    }

    IEnumerator DelayShowGetItemsReturn()
    {
        SoundManager.Instance.PlayEffect(SoundList.items_get_reward);
        PanelRewardManager.instance.PlayCollectVfx(true);
        GetCoin(valueCoin, firstPosCoins.position);  
        yield return new WaitForSecondsRealtime(0.5f);
        PanelRewardManager.instance.PlayCollectVfx(true);
        GetReturnItems(valueItems, firstPosItems.position);
        yield return new WaitForSecondsRealtime(0.5f);
      //  PanelRewardManager.instance.StopCollectVfx();
        yield return new WaitForSecondsRealtime(0.5f);
        ItemsRewardData.Instance.isOpenReward = true;
        PanelRewardManager.instance.CheckOpenRewardItems();
        SoundManager.Instance.ResumeBGM();
    }


    public void GetItemsUfoBooster()
    {
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        poupSetups[idPoup].gameObject.SetActive(false);
        StartCoroutine(DelayShowGetItemsUfo());
        btnUfoBoosterItems.gameObject.SetActive(false);
    }
    IEnumerator DelayShowGetItemsUfo()
    {
        SoundManager.Instance.PlayEffect(SoundList.items_get_reward);
        PanelRewardManager.instance.PlayCollectVfx(true);
        GetCoin(valueCoin, firstPosCoins.position);
        yield return new WaitForSecondsRealtime(0.5f);
        PanelRewardManager.instance.PlayCollectVfx(true);
        GetUfoBooster(valueItems, firstPosItems.position);
        yield return new WaitForSecondsRealtime(0.5f);
      //  PanelRewardManager.instance.StopCollectVfx();
        yield return new WaitForSecondsRealtime(0.5f);
        ItemsRewardData.Instance.isOpenReward = true;
        PanelRewardManager.instance.CheckOpenRewardItems();
        SoundManager.Instance.ResumeBGM();
    }

    public void GetItemsClock()
    {
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        poupSetups[idPoup].gameObject.SetActive(false);
        StartCoroutine(DelayShowGetItemsClock());
        btnClockItems.gameObject.SetActive(false);
    }
    IEnumerator DelayShowGetItemsClock()
    {
        SoundManager.Instance.PlayEffect(SoundList.items_get_reward);
        PanelRewardManager.instance.PlayCollectVfx(true);
        GetCoin(valueCoin, firstPosCoins.position);
        yield return new WaitForSecondsRealtime(0.5f);
        PanelRewardManager.instance.PlayCollectVfx(true);
        GetClock(valueItems, firstPosItems.position);
        yield return new WaitForSecondsRealtime(0.5f);
      //  PanelRewardManager.instance.StopCollectVfx();
        yield return new WaitForSecondsRealtime(0.5f);
        ItemsRewardData.Instance.isOpenReward = true;
        PanelRewardManager.instance.CheckOpenRewardItems();
        SoundManager.Instance.ResumeBGM();
    }

    public void GetHeartInfinity()
    {
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        poupSetups[idPoup].gameObject.SetActive(false);
        StartCoroutine(DelayShowGetItemsHeart());
        btnHeartItems.gameObject.SetActive(false);
    }
    IEnumerator DelayShowGetItemsHeart()
    {
        SoundManager.Instance.PlayEffect(SoundList.items_get_reward);
        PanelRewardManager.instance.PlayCollectVfx(true);
        GetCoin(valueCoin, firstPosCoins.position);
        yield return new WaitForSecondsRealtime(0.5f);
        PanelRewardManager.instance.PlayCollectVfx(true);
        GetHeart(valueItems, firstPosItems.position);
        yield return new WaitForSecondsRealtime(0.5f);
      //  PanelRewardManager.instance.StopCollectVfx();
        yield return new WaitForSecondsRealtime(0.5f);
        ItemsRewardData.Instance.isOpenReward = true;
        PanelRewardManager.instance.CheckOpenRewardItems();
        SoundManager.Instance.ResumeBGM();
    }


    public void GetRewardItemsSpin(int indexReward)
    {
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        wheelPanel.GetComponent<WheelPanel>().ResetSpinWheel();
        wheelPanel.gameObject.SetActive(false);   
        StartCoroutine(DelayShowGetItems(indexReward));          
    }



    IEnumerator DelayShowGetItems(int index)
    {
        SoundManager.Instance.PlayEffect(SoundList.items_get_reward);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        switch (index)
        {
            case 1: // Suggest Items
                PanelRewardManager.instance.PlayCollectVfx(true);
                GetSuggestItems(_valueSuggestItems, firstPosItems.position);
                break;
            case 2: // Freeze Items
                PanelRewardManager.instance.PlayCollectVfx(true);
                GetFreezeItems(_valueFreezeItems, firstPosItems.position);
                break;
            case 3: // Return Items
                PanelRewardManager.instance.PlayCollectVfx(true);
                GetReturnItems(_valueReturnItems, firstPosItems.position);
                break;
            case 4: // StopItems
                PanelRewardManager.instance.PlayCollectVfx(true);
                GetStop(_valueStopItems, firstPosItems.position);
                break;
            case 5: // Coins
                PanelRewardManager.instance.PlayCollectVfx(true);
                GetCoin(valueCoin, firstPosCoins.position);
                break;
            case 6: // Heart
                PanelRewardManager.instance.PlayCollectVfx(true);
                GetHeart(_valueHeartItems, firstPosItems.position);
                break;
            case 7: // UFO
                PanelRewardManager.instance.PlayCollectVfx(true);
                GetUfoBooster(_valueUfoBoosterItems, firstPosItems.position);
                break;
            case 8: // Clock
                PanelRewardManager.instance.PlayCollectVfx(true);
                GetClock(_valueClockItems, firstPosItems.position);
                break;
            default:
                break;
        }    
        yield return new WaitForSecondsRealtime(0.5f);
        ItemsRewardData.Instance.isOpenReward = true;
        PanelRewardManager.instance.CheckOpenRewardItems();
        ResetValueItems();
        SoundManager.Instance.ResumeBGM();
    }


    public void ResetValueItems()
    {
        valueCoin = 0;
        _valueClockItems = 0;
        _valueFreezeItems = 0;
        _valueUfoBoosterItems = 0;
        _valueReturnItems = 0;
        _valueStopItems = 0;
        _valueSuggestItems = 0;
        _valueHeartItems = 0;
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

    public void GetStop(int value, Vector2 firstPos)
    {
        _itemStop.GetItem(value, firstPos);
    }
  

    public void GetCoin(int value, Vector2 firstPos)
    {
        CoinManager.Instance.AddCoins(value);
        _itemCoins.GetItem(value, firstPos);
    }
    public void GetUfoBooster(int value, Vector2 firstPos)
    {
        ItemsRewardData.Instance.AddUfoBooster(value);
        _itemUfoBooster.GetItem(value, firstPos);
    }
    public void GetClock(int value, Vector2 firstPos)
    {
        ItemsRewardData.Instance.AddTimeExtra(value);
        _itemClock.GetItem(value, firstPos);
    }
    public void GetHeart(int value, Vector2 firstPos)
    {
        _itemHeart.GetItem(value, firstPos);
    }



    public void OpenLuckySpin()
    {
        SoundManager.Instance.PlayEffect(SoundList.sound_open_reward_sfx);
        wheelPanel.gameObject.SetActive(true);
    }


   
    public void OpenStarChest()
    {
        SoundManager.Instance.PlayEffect(SoundList.sound_open_reward_sfx);
        idPoup = 0;
        poupSetups[0].gameObject.SetActive(true);
    }  
    public void OpenZooChest()
    {
        SoundManager.Instance.PlayEffect(SoundList.sound_open_reward_sfx);
        idPoup = 2;
        poupSetups[2].gameObject.SetActive(true);
        PanelRewardManager.instance.SetButtonZooOff(false);
       
    }
    public void OpenCollectReward()
    {
        SoundManager.Instance.PlayEffect(SoundList.sound_open_reward_sfx);
        idPoup = 1;
        poupSetups[1].gameObject.SetActive(true);
    }
}
