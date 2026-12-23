using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
using UnityEngine.EventSystems;
using TandTBrothers.Utils;

public class MainUiManager : MonoBehaviour
{
    public static MainUiManager instance;
    public ShopCurrencyPanel panelShop;
    public SettingPanel settingPanelNew;
   // public PanelRanking panelRanking;
   // [SerializeField] private Vector2 rectOnRank;
  //  [SerializeField] private Vector2 rectOffRank;
    [SerializeField] private Vector2 rectOnShop;
    [SerializeField] private Vector2 rectOffShop;
    //[SerializeField] GameObject content_Ranking;
    [SerializeField] GameObject content_Shop;
 
    private void Awake()
    {
        instance = this;
       // btnCloseRanking.onClick.AddListener(HidePanelRanking);
       // btnCloseShop.onClick.AddListener(HideShopCurrency);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowSetting()
    {
        settingPanelNew.Click_Settings();
    }


    public void ShowShopCurrency()
    {
        // content_Shop.GetComponent<RectTransform>().DOAnchorPos(new Vector2(rectOnShop.x, rectOnShop.y), 0.8f);
        // panelShop.Open();
        content_Shop.SetActive(true);
    }

    public void HideShopCurrency()
    {
        // content_Shop.GetComponent<RectTransform>().DOAnchorPos(new Vector2(rectOffShop.x, rectOffShop.y), 0.8f);
        // panelShop.Close();
        content_Shop.SetActive(false);
    }

    public void ShowPanelRanking()
    {
       // panelRanking.ShowRanking();
       // content_Ranking.GetComponent<RectTransform>().DOAnchorPos(new Vector2(rectOnRank.x, rectOnRank.y), 0.8f);

    }
    public void HidePanelRanking()
    {
       // content_Ranking.GetComponent<RectTransform>().DOAnchorPos(new Vector2(rectOffRank.x, rectOffRank.y), 0.8f);
    }

}
