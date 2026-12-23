using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using EasyUI.PickerWheelUI;
using DG.Tweening;

public class WheelPanel : MonoBehaviour
{
   // public Button btnNoThanks;
    public Button btnSpin;
    public Button btnGetMoreNumberSpin;
    public Button btnExit;
    //public TextMeshProUGUI textNumberSpin;
    public PickerWheel pickerWheel;
   // [Header("TOTURIAL")]
   // public GameObject toturial;
    [Header("REWARD")] 
    [SerializeField] CollectEatItems collectEatItems;
    [SerializeField] private Vector2 rectBtnAddTurnPos;
    [SerializeField] GameObject btnAddTurn;
    [SerializeField] private int _idReward;
    public GameObject[] itemsIcon;
    public TextMeshProUGUI textSuggestItems;
    public TextMeshProUGUI textFreezeItems;
    public TextMeshProUGUI textStopItems;
    public TextMeshProUGUI textReturnItems;
    public TextMeshProUGUI textGemsItems;
    public TextMeshProUGUI textCoinsItems;
    public TextMeshProUGUI textUfoBoosterItems;
    public TextMeshProUGUI textClockItems;
    public TextMeshProUGUI textBtnSpin;
    [SerializeField] private int _suggestItemsValue;
    [SerializeField] private int _freezeItemsValue;
    [SerializeField] private int _stopItemsValue;
    [SerializeField] private int _returnItemsValue;
    [SerializeField] private int _coinsItemsValue;
    [SerializeField] private int _ufoBoosterItemsValue;
    [SerializeField] private int _clockItemsValue;
    [SerializeField] private int _heartItemsValue;

    private bool isReward = false;
   // public ParticleSystem spinVfx;
  //  public ParticleSystem stopVfx;

    private Dictionary<string, object> eventParams = new Dictionary<string, object>();
    // Start is called before the first frame update
    void Awake()
    {
       // CurrentNumberSpin = ConstrainsProperty.CurrentSpin;
        btnSpin.onClick.AddListener(() =>
        {
            OnSpin();
        });
        //SetTextNumberSpin();
        btnExit.onClick.AddListener(CloseSpin);
    }


    public void Start()
    {
       
    }
    public void CloseSpin()
    {
        if (isReward)
        {
            CollectEatItems.instance.GetRewardItemsSpin(_idReward);
            isReward = false;
            this.gameObject.SetActive(false);
        }
        else
        {
            this.gameObject.SetActive(false);
        }      
        
    }

 
         
    private void Update()
    {
        if (ConstrainsProperty.CurrentSpin <= 0)
        {
            OffBtnSpin();          
        }
        else
        {
            OnBtnSpin();
            textBtnSpin.text = "Free Spin";
        }
      //  SetTextNumberSpin();
    }


    private void SetTextNumberSpin()
    {
       // textNumberSpin.text = ConstrainsProperty.CurrentSpin.ToString();
    }

    private void OffBtnSpin()
    {
        btnSpin.interactable = false;
        
    }

    private void OnBtnSpin()
    {
        btnSpin.interactable = true;
       
    }

    private void OnSpin()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);       
        OffBtnSpin();   
        pickerWheel.OnSpinStart(() =>
        {
          //  stopVfx.Stop();
          //  spinVfx.Play();
            ConstrainsProperty.CurrentSpin--;
           // SetTextNumberSpin();
           
        });

        pickerWheel.OnSpinEnd((wheelpiece) =>
        {
          //  spinVfx.Stop();
          //  stopVfx.Play();
            switch (wheelpiece.idItems)
            {
                case 1: // Suggest Items
                    _suggestItemsValue += wheelpiece.Amount;
                    textSuggestItems.text = _suggestItemsValue.ToString();
                    Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
                    SoundManager.Instance.PlayEffect(SoundList.open_items_reward);
                    itemsIcon[0].SetActive(true);
                    collectEatItems._valueSuggestItems = _suggestItemsValue;
                    isReward = true;
                    _idReward = 1;
                    break;
                case 2: // Freeze Items
                    _freezeItemsValue += wheelpiece.Amount;
                    textFreezeItems.text = _freezeItemsValue.ToString();
                    Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
                    SoundManager.Instance.PlayEffect(SoundList.open_items_reward);
                    itemsIcon[1].SetActive(true);
                    collectEatItems._valueFreezeItems = _freezeItemsValue;
                    isReward = true;
                    _idReward = 2;
                    break;
                case 3: // Return Items
                    _returnItemsValue += wheelpiece.Amount;
                    textReturnItems.text = _returnItemsValue.ToString();
                    Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
                    SoundManager.Instance.PlayEffect(SoundList.open_items_reward);
                    itemsIcon[2].SetActive(true);                 
                    collectEatItems._valueReturnItems = _returnItemsValue;
                    isReward = true;
                    _idReward = 3;
                    break;
                case 4: // StopItems
                    _stopItemsValue += wheelpiece.Amount;
                    textStopItems.text = _stopItemsValue.ToString();
                    Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
                    SoundManager.Instance.PlayEffect(SoundList.open_items_reward);
                    itemsIcon[3].SetActive(true);                  
                    collectEatItems._valueStopItems = _stopItemsValue;
                    isReward = true;
                    _idReward = 4;
                    break;
                case 5: // Coins
                    _coinsItemsValue += wheelpiece.Amount;
                    textCoinsItems.text = _coinsItemsValue.ToString();
                    Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
                    SoundManager.Instance.PlayEffect(SoundList.open_items_reward);
                    itemsIcon[4].SetActive(true);
                    collectEatItems.valueCoin = _coinsItemsValue;
                    isReward = true;
                    _idReward = 5;
                    break;
                case 6: // Heart
                    _heartItemsValue += wheelpiece.Amount;
                    Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
                    SoundManager.Instance.PlayEffect(SoundList.open_items_reward);
                    itemsIcon[5].SetActive(true);
                    collectEatItems._valueHeartItems = _heartItemsValue;
                    collectEatItems.is_Lives = true;
                    isReward = true;
                    _idReward = 6;
                    break;
                case 7: // UFO
                    _ufoBoosterItemsValue += wheelpiece.Amount;
                    textUfoBoosterItems.text = _ufoBoosterItemsValue.ToString();
                    Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
                    SoundManager.Instance.PlayEffect(SoundList.open_items_reward);
                    itemsIcon[6].SetActive(true);
                    collectEatItems._valueUfoBoosterItems = _ufoBoosterItemsValue;
                    isReward = true;
                    _idReward = 7;
                    break;
                case 8: // Clock
                    _clockItemsValue += wheelpiece.Amount;
                    textClockItems.text = _clockItemsValue.ToString();
                    Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
                    SoundManager.Instance.PlayEffect(SoundList.open_items_reward);
                    itemsIcon[7].SetActive(true);
                    collectEatItems._valueClockItems = _clockItemsValue;
                    isReward = true;
                    _idReward = 8;
                    break;
                default:
                    break;
            }
            StartCoroutine(IEWaitShowRewardPanel());
        });

        pickerWheel.Spin();
      
    }


    public void ShowBtnAddTurn()
    {
        btnAddTurn.GetComponent<RectTransform>().DOAnchorPos(new Vector2(rectBtnAddTurnPos.x, rectBtnAddTurnPos.y), 0.8f);
        StartCoroutine(IEWaitShowBtnNoThanks());
    }

    private IEnumerator IEWaitShowBtnNoThanks()
    {
        yield return new WaitForSeconds(3f);
      //  collectEatItems.btnGetItemsSpin.gameObject.SetActive(true);

    }

 
    private IEnumerator IEWaitShowRewardPanel()
    {
        yield return new WaitForSeconds(0.5f);
        OnBtnSpin();         
    }

    public void ResetSpinWheel()
    {
        for(int i = 0; i < itemsIcon.Length; i++)
        {
            itemsIcon[i].SetActive(false);
        }
        _coinsItemsValue = 0;
        _clockItemsValue = 0;
        _freezeItemsValue = 0;
        _ufoBoosterItemsValue = 0;
        _returnItemsValue = 0;
        _stopItemsValue = 0;
        _suggestItemsValue = 0;
        _heartItemsValue = 0;
    }
 

}
