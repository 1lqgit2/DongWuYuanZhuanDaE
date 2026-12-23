using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
public class SupportButtonsManager : MonoBehaviour
{
    public static SupportButtonsManager instance;
    public GameObject freezeFx; 
    public ParticleSystem suggetVfx;
    public ParticleSystem freezeClockVfx;
    public Animator clockTime;
    public GameObject freezeClock;
    public GameObject manget_Action;
    public GameObject manget_Icon;
    public GameObject background;
    public GameObject curentCoin;
    [SerializeField] TextMeshProUGUI currentCoinText;
    [Header("BUTTON UING SUPPORT")]
    public Button btnSuggestItems;
    public Button btnReturnItems;
    public Button btnFrezzeTime;
    public Button btnStopItems;
    [Header("BUTTON ADD SUPPORT")]
    public Button btnAddSuggest;
    public Button btnAddReturn;
    public Button btnAddFrezzeTime;
    public Button btnAddStopItems;
    [Header("TEXT COUNT")]
    public TextMeshProUGUI suggestItemsAmountText;
    public TextMeshProUGUI returnItemsAmountText;
    public TextMeshProUGUI frezzeTimeAmountText;
    public TextMeshProUGUI stopItemsAmountText;
    [Header("SHOW LOCK")]
    [SerializeField] GameObject suggest_Lock;
    [SerializeField] GameObject return_Lock;
    [SerializeField] GameObject freeze_Lock;
    [SerializeField] GameObject stop_Lock;
    [Header("POUP ADD ITEMS")]
    public GameObject[] poup_Show;
    [Header("GET ITEMS OBJECT")]
    public GetItemObject _itemFreezeTime;
    public Transform firstPosItems;
    public GetItemObject _itemStopPower;
    public Transform firstPosStopItems;
    [Header("FREEZE POWER STOP")]
    float lerpSpeed;
    public Image freezeBar;
    public Image powerStopBar;
    public float currentFreezeTime = 15f;
    public float currentStopTime = 15f;
    private bool isFreeze;
    public bool isStop;
    private void Awake()
    {
        btnSuggestItems.onClick.AddListener(SuggestItems);
        btnReturnItems.onClick.AddListener(ReturnItems);
        btnFrezzeTime.onClick.AddListener(FrezzeTime);
        btnStopItems.onClick.AddListener(StopItems);
        SetCurrentBoosterBtn();
        instance = this;
        if (ConstrainsProperty.Level >= 3 && ConstrainsProperty.Magnet == 1)
        {
            suggest_Lock.SetActive(false);
            btnSuggestItems.gameObject.SetActive(true);
            if (ConstrainsProperty.Level >= 5 && ConstrainsProperty.Undo == 1)
            {
                return_Lock.SetActive(false);
                btnReturnItems.gameObject.SetActive(true);
                if (ConstrainsProperty.Level >= 7 && ConstrainsProperty.Freeze == 1)
                {
                    freeze_Lock.SetActive(false);
                    btnFrezzeTime.gameObject.SetActive(true);
                    if (ConstrainsProperty.Level >= 9 && ConstrainsProperty.PowerBolt == 1)
                    {
                        stop_Lock.SetActive(false);
                        btnStopItems.gameObject.SetActive(true);
                    }
                }
            }
        }
    }
    private void OnEnable()
    {
        CheckShowAddFreeze();
        CheckShowAddReturn();
        CheckShowAddSuggest();
        CheckShowAddStop();
    }
 

    // Update is called once per frame
    void Update()
    {
        FreezeProcess();
        PowerStopProcess();
    }

    public void SetCurrentBoosterBtn()
    {
        if (ConstrainsProperty.Level >= 3 && ConstrainsProperty.Magnet == 0)
        {
            suggest_Lock.SetActive(false);
            btnSuggestItems.gameObject.SetActive(true); 
        }
        if (ConstrainsProperty.Level >= 5 && ConstrainsProperty.Undo == 0)
        {
            return_Lock.SetActive(false);
            btnReturnItems.gameObject.SetActive(true);
        }
        if(ConstrainsProperty.Level >= 7 && ConstrainsProperty.Freeze == 0)
        {
            freeze_Lock.SetActive(false);
            btnFrezzeTime.gameObject.SetActive(true);
        }
        if(ConstrainsProperty.Level >= 9 && ConstrainsProperty.PowerBolt == 0)
        {
            stop_Lock.SetActive(false);
            btnStopItems.gameObject.SetActive(true); 
        }

    }

    public void FreezeProcess()
    {
        if (isFreeze)
        {
            freezeBar.gameObject.SetActive(true);
            lerpSpeed = 3f * Time.deltaTime;
            currentFreezeTime -= Time.deltaTime;
            freezeBar.fillAmount = Mathf.Lerp(freezeBar.fillAmount, (currentFreezeTime / 15), lerpSpeed);           
        }
        if (currentFreezeTime <= 0)
        {
            isFreeze = false;
            freezeBar.gameObject.SetActive(false);
            freezeBar.fillAmount = 1;
            currentFreezeTime = 15f;
        }
    }
    public void PowerStopProcess()
    {
        if (isStop)
        {
            powerStopBar.gameObject.SetActive(true);
            lerpSpeed = 3f * Time.deltaTime;
            currentStopTime -= Time.deltaTime;
            powerStopBar.fillAmount = Mathf.Lerp(powerStopBar.fillAmount, (currentStopTime / 15), lerpSpeed);         
        }
        if (currentStopTime <= 0)
        {
            isStop = false;
            powerStopBar.gameObject.SetActive(false);
            powerStopBar.fillAmount = 1;
            currentStopTime = 15f;
        }
    }


    public void SetActiveManget(bool isAction)
    {
        if (isAction)
        {
            manget_Icon.SetActive(false);
            manget_Action.SetActive(true);           
        }
        else
        {
            manget_Icon.SetActive(true);
            manget_Action.SetActive(false);
        }
    }

    public void SuggestItems()
    {
        if(ItemsSupportData.Instance.SuggestItems > 0)
        {
            GameManager.instance.isPoup = true;
            if (ConstrainsProperty.Magnet == 0)
            {
                ToturialUi.instance.DisEnable();
                ConstrainsProperty.Magnet++;
            }
            SoundManager.Instance.PlayEffect(SoundList.sound_touch_items);
            Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);          
            StartCoroutine(DelaySuggetVfxPlay());                  
        }
      
    }

    IEnumerator DelaySuggetVfxPlay()
    {
        SetActiveManget(true);
        btnSuggestItems.interactable = false;
        GameManager.instance.SuggestItemsAction();
        yield return new WaitForSecondsRealtime(1.8f);
        btnSuggestItems.interactable = true;
        SetActiveManget(false);
      
    }


    public void ReturnItems()
    {
        if(ItemsSupportData.Instance.ReturnItems > 0)
        {
           // GameManager.instance.isPoup = true;
            if (ConstrainsProperty.Undo == 0)
            {
                ToturialUi.instance.DisEnable();
                ConstrainsProperty.Undo++;
            }           
            Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
            GameManager.instance.ReturnItemsAction();
        }
        CheckShowAddReturn();
    }

    public void FrezzeTime()
    {       
        if (ItemsSupportData.Instance.FreezeItems > 0)
        {
            GameManager.instance.isPoup = true;
            if (ConstrainsProperty.Freeze == 0)
            {
                ToturialUi.instance.DisEnable();
                ConstrainsProperty.Freeze++;
            }
            SoundManager.Instance.PlayEffect(SoundList.button_freeze);
            Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
            GetFreezeItems(1, firstPosItems.position);
            GameManager.instance.isPoup = false;
        }
        CheckShowAddFreeze();
    }

    public void FreezeClockVfx()
    {
        isFreeze = true;
        SoundManager.Instance.PlayEffect(SoundList.sound_FreezeTime_sfx);
        freezeClockVfx.Play();
        freezeClock.SetActive(true);
        SetActiveClock(false);
        freezeFx.SetActive(true);
        GameManager.instance.FrezzeTimeAction();
        CheckShowAddFreeze();
        StartCoroutine(DelayFreezeTimeEnd());
    }

    public void SetActiveClock(bool isActive)
    {
        if (isActive)
        {
            clockTime.GetComponent<Animator>().enabled = true;
        }
        else
        {
            clockTime.GetComponent<Animator>().enabled = false;
        }
    }

    public void GetFreezeItems(int value, Vector2 firstPos)
    {
        _itemFreezeTime.GetItem(value, firstPos);
    }


    IEnumerator DelayFreezeTimeEnd()
    {
        yield return new WaitForSecondsRealtime(15f);
        SoundManager.Instance.PlayEffect(SoundList.button_freeze);
        freezeClockVfx.Play();
        freezeClock.SetActive(false);
        SetActiveClock(true);
    }



    public void StopItems()
    {
       
        if(ItemsSupportData.Instance.PowerStopItems > 0 && GameManager.instance.stopItemsReady)
        {
            GameManager.instance.isPoup = true;
            if (ConstrainsProperty.PowerBolt == 0)
            {
                ToturialUi.instance.DisEnable();
                ConstrainsProperty.PowerBolt++;
            }
            SoundManager.Instance.PlayEffect(SoundList.button_stop_items);
            Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
            GetStopActionItems(1, firstPosStopItems.position);
            CheckShowAddStop();
            GameManager.instance.isPoup = false;
        }
       
    }
    public void GetStopActionItems(int value, Vector2 firstPos)
    {
        _itemStopPower.GetItem(value, firstPos);
    }


    public void ResetStopItemsVfx()
    {
        SoundManager.Instance.PlayEffect(SoundList.button_stop_items);
        InGameUiManager.instance.stopItemVfx.SetActive(false);
        GameManager.instance.stopItemsReady = true;
    }
    public void DisEnableSupportVfx()
    {
        InGameUiManager.instance.stopItemVfx.SetActive(false);
        freezeFx.SetActive(false);
    }

    public void CheckShowAddSuggest()
    {
        if(ItemsSupportData.Instance.SuggestItems <= 0)
        {
            btnSuggestItems.interactable = false;
            btnAddSuggest.gameObject.SetActive(true);
        }
        else
        {
            btnSuggestItems.interactable = true;
            btnAddSuggest.gameObject.SetActive(false);
        }
        suggestItemsAmountText.text = ItemsSupportData.Instance.SuggestItems.ToString();
    }

    public void CheckShowAddReturn()
    {
        if (ItemsSupportData.Instance.ReturnItems <= 0)
        {
            btnReturnItems.interactable = false;
            btnAddReturn.gameObject.SetActive(true);
        }
        else
        {
            btnReturnItems.interactable = true;
            btnAddReturn.gameObject.SetActive(false);
        }
        returnItemsAmountText.text = ItemsSupportData.Instance.ReturnItems.ToString();
    }

    public void CheckShowAddFreeze()
    {
        if (ItemsSupportData.Instance.FreezeItems <= 0)
        {
            btnFrezzeTime.interactable = false;
            btnAddFrezzeTime.gameObject.SetActive(true);
        }
        else
        {
            btnFrezzeTime.interactable = true;
            btnAddFrezzeTime.gameObject.SetActive(false);
        }
        frezzeTimeAmountText.text = ItemsSupportData.Instance.FreezeItems.ToString();
    }

    public void CheckShowAddStop()
    {
        if (ItemsSupportData.Instance.PowerStopItems <= 0)
        {
            btnStopItems.interactable = false;
            btnAddStopItems.gameObject.SetActive(true);
        }
        else
        {
            btnStopItems.interactable = true;
            btnAddStopItems.gameObject.SetActive(false);
        }
        stopItemsAmountText.text = ItemsSupportData.Instance.PowerStopItems.ToString();
    }
   

    public void CloseBackground()
    {
        background.SetActive(false);
        curentCoin.SetActive(false);
    }

    public void ClosePoup(int id_poup)
    {
        GameManager.instance.isPoup = false;
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        background.SetActive(false);
        curentCoin.SetActive(false);
        poup_Show[id_poup].SetActive(false);
        CheckShowAddFreeze();
        CheckShowAddReturn();
        CheckShowAddStop();
        CheckShowAddSuggest();
    }

    public void ShowPoup(int id_poup)
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        GameManager.instance.isPoup = true;
        background.SetActive(true);
        curentCoin.SetActive(true);
        currentCoinText.text = game.main.Utility.ChangeThousandsSeparator(CoinManager.Instance.Coins);
        poup_Show[id_poup].SetActive(true);      
    }
}
