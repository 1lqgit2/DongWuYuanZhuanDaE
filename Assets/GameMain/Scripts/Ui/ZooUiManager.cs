using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
using UnityEngine.EventSystems;
using TandTBrothers.Utils;
public class ZooUiManager : MonoBehaviour
{
    public static ZooUiManager instance;
    public Button btnSetting;  
    private bool is_Shop;
    public GameObject fadeShop;
    public GameObject[] btnOn;
    public GameObject toturial;
    [SerializeField] TextMeshProUGUI currentCoinText;
    [SerializeField] TextMeshProUGUI currentShopCoinText;
    [SerializeField] TextMeshProUGUI currentGemsText;
    [SerializeField] TextMeshProUGUI[] price_Buid_Text;
    [SerializeField] private int price;
    public GameObject toturialHome;
    // [SerializeField] private float timeOpenZoo;
    // [SerializeField] private float OpenZooMax;
    // [SerializeField] Image zooOpenBar;
    // [SerializeField] TextMeshProUGUI openZooText;
    // [SerializeField] TextMeshProUGUI currentGemsText;
    // public float currentZoo;
    // float lerpSpeed;
    private void Awake()
    {
        instance = this;
        btnSetting.onClick.AddListener(ButtonSettingGame);      
    }
    // Start is called before the first frame update
    void Start()
    {
        // timeOpenZoo = PlayerPrefs.GetFloat("OPENZOO", timeOpenZoo);
        // currentZoo = PlayerPrefs.GetFloat("CURRENTZOO", currentZoo);
        SoundManager.Instance.PlayBGM(SoundList.background_sound);
        SetCoin();
        SetPriceBuildZoo();
        if (ConstrainsProperty.ButtonBuildZoo == 1)
        {
            toturial.SetActive(true); 
            
        }
    }

    private void Update()
    {
       // OpenZooProgrees();
       // currentGemsText.text = Utility.ChangeThousandsSeparator(GemsManager.Instance.Gems).ToString();       
    }
    /*  public float OpenZooCurrentValue
      {
          get { return timeOpenZoo; }
          set { timeOpenZoo = value; }
      }

      public float ZooCurrentValue
      {
          get { return currentZoo; }
          set { currentZoo = value; }
      }

      public void OpenZooProgrees()
      {
          lerpSpeed = 3f * Time.deltaTime;
          zooOpenBar.fillAmount = Mathf.Lerp(zooOpenBar.fillAmount, OpenZooCurrentValue / OpenZooMax, lerpSpeed);
          openZooText.text = ZooCurrentValue + "/" + 12;
      }

      public void AddValueOpenZoo(int index)
      {
          timeOpenZoo += index;
          PlayerPrefs.SetFloat("OPENZOO", timeOpenZoo);
      }
      public void AddValueZoo(int index)
      {
          currentZoo += index;
          PlayerPrefs.SetFloat("CURRENTZOO", currentZoo);
      }
    */

    public void SetPriceBuildZoo()
    {
        for(int i= 0; i < price_Buid_Text.Length; i++)
        {
            price_Buid_Text[i].text = price.ToString();
        }
    }

    public void SetCoin()
    {
        currentCoinText.text = game.main.Utility.ChangeThousandsSeparator(CoinManager.Instance.Coins);      
    }

    public void SetCoinInShop()
    {
        currentShopCoinText.text = game.main.Utility.ChangeThousandsSeparator(CoinManager.Instance.Coins);
    }
    public void SetGemsInShop()
    {
        currentGemsText.text = game.main.Utility.ChangeThousandsSeparator(GemsManager.Instance.Gems).ToString();
    }


    public void ButtonSettingGame()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        MainUiManager.instance.ShowSetting();
    }

    public void ButtonShopGame(int indexBtn)
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        for (int i = 0; i < btnOn.Length; i++)
        {
            if (i == indexBtn)
            {
                btnOn[indexBtn].SetActive(true);
            }
            else
            {
                btnOn[i].SetActive(false);
            }
        }
        is_Shop = true;
        fadeShop.SetActive(true);
        SetCoinInShop();
        SetGemsInShop();
        MainUiManager.instance.ShowShopCurrency();
    }
    public void ButtonRankingGame(int indexBtn)
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        for (int i=0; i < btnOn.Length; i++)
        {
            if(i == indexBtn)
            {
                btnOn[indexBtn].SetActive(true);
            }
            else
            {
                btnOn[i].SetActive(false);
            }                       
        }        
        if(is_Shop)
        {
            fadeShop.SetActive(false);
            MainUiManager.instance.HideShopCurrency();
        }
        MainUiManager.instance.ShowPanelRanking();
        
    }
    public void ButtonGoHome(int indexBtn)
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        ItemsRewardData.Instance.isReward = false;
        if (ConstrainsProperty.ZooToHomeToturial == 0)
        {
            toturialHome.SetActive(false);
            ConstrainsProperty.ZooToHomeToturial++;
        }
        for (int i = 0; i < btnOn.Length; i++)
        {
            if (i == indexBtn)
            {
                btnOn[indexBtn].SetActive(true);
            }
            else
            {
                btnOn[i].SetActive(false);
            }
        }

        if (is_Shop)
        {
            fadeShop.SetActive(false);
            MainUiManager.instance.HideShopCurrency();
            is_Shop = false;
        }     
       
            LevelLoader.Instance.LoadGameMenu(true);      
    }

  
    public void ButtonTheZoo(int indexBtn)
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        for (int i = 0; i < btnOn.Length; i++)
        {
            if (i == indexBtn)
            {
                btnOn[indexBtn].SetActive(true);
            }
            else
            {
                btnOn[i].SetActive(false);
            }
        }
        if (is_Shop)
        {
            fadeShop.SetActive(false);
            MainUiManager.instance.HideShopCurrency();
            is_Shop = false;
        }
 
    }
   

}
