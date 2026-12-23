using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;
public class PoupSetupItems : MonoBehaviour
{
    [SerializeField] CollectEatItems collectEatItems;
    public IconItemsData iconItemsData;
    [Header("ITEMS SUPPORT REWARD")]
    [SerializeField] GameObject items;
    [SerializeField] private Vector2 rectItemsPos;
    [SerializeField] private Image itemsImage;
    public TextMeshProUGUI textItems;
    private int itemValues;
    private int itemBosterValues; // heart and clock
    
    [Header("GEMS COINS REWARD")]
    [SerializeField] private Vector2 rectCoinsPos;
    [SerializeField] GameObject coins;
    [SerializeField] private int[] currencyReward = new int[5] { 10, 15, 20, 25, 30 };
    private int coinsValues;
    public TextMeshProUGUI textCoins;
    [Header("GENERAL")]
    public GameObject LevelChestOpen;
    public GameObject LevelChestShow;
    [SerializeField] private bool isStarChest;
    [SerializeField] private bool isZooReward;
    [SerializeField] private bool isCollectReward;
    public Button btnTapToClaim;
    [SerializeField] private Vector2 rectChestPos;
    public Vector3 scaleTarget;
    public GameObject chestImage;
    public GameObject shine;
    public GameObject chest_TargetFly;
    private void Awake()
    {
        btnTapToClaim.onClick.AddListener(TapToClaim);
    }

    private void OnEnable()
    {
        int indexCoins = Random.Range(0, 5);
        textCoins.text = currencyReward[indexCoins].ToString();
        coinsValues = currencyReward[indexCoins];

        int indexItems = 1;            //Random.Range(1, 3);
        textItems.text = indexItems.ToString();
        itemValues = indexItems;

        itemBosterValues = Random.Range(1, 3);
    }
    // Start is called before the first frame update
    void Start()
    {
        ChestFlyToOpen();       
    }
    private void Update()
    {
        if (isStarChest || isZooReward || isCollectReward)
        {
            chestImage.transform.DOScale(scaleTarget, 4f);
        }
       
    }
    public void TapToClaim()
    {
        int value = Random.Range(1, 8);
        switch (value)
        {
            case 1: // Suggest Items
                SetUpOpenReward(itemValues);
                itemsImage.sprite = iconItemsData.suggestItems;
                collectEatItems.btnSuggestItems.gameObject.SetActive(true);
                break;
            case 2: // Freeze Items
                SetUpOpenReward(itemValues);
                itemsImage.sprite = iconItemsData.freezeItems;
                collectEatItems.btnFreezeItems.gameObject.SetActive(true);
                break;
            case 3: // Return Items
                SetUpOpenReward(itemValues);
                itemsImage.sprite = iconItemsData.returnItems;
                collectEatItems.btnReturnItems.gameObject.SetActive(true);
                break;
            case 4: // StopItems
                SetUpOpenReward(itemValues);
                itemsImage.sprite = iconItemsData.stopItems;
                collectEatItems.btnStopItems.gameObject.SetActive(true);
                break;
            case 5: // Ufo
                textItems.text = itemBosterValues.ToString();
                SetUpOpenReward(itemBosterValues);
                itemsImage.sprite = iconItemsData.ufo;
                collectEatItems.btnUfoBoosterItems.gameObject.SetActive(true);
                break;
            case 6: // Clock
                textItems.text = itemBosterValues.ToString();
                SetUpOpenReward(itemBosterValues);
                itemsImage.sprite = iconItemsData.clock;
                collectEatItems.btnClockItems.gameObject.SetActive(true);
                break;
            case 7: // Heath Infinity
                textItems.text = 1.ToString();
                SetUpOpenReward(1);
                itemsImage.sprite = iconItemsData.heart;
                collectEatItems.btnHeartItems.gameObject.SetActive(true);
                break;
            default:
                break;
        }
        if (isStarChest)
        {
            ItemsRewardData.Instance.ResetValueStarChest();
            ItemsRewardData.Instance.ResetValueMaxStar();
        }               
        if (isZooReward)
        {
            ItemsRewardData.Instance.totalItemsZoo = 0;
            ItemsRewardData.Instance.ResetValueAnimas();
            ConstrainsProperty.GroupId = 0;
            ConstrainsProperty.AnimalId = 0;
            ItemsRewardData.Instance.ResetAnimalGroup();
            ConstrainsProperty.IndexMaxZoo++;
            ConstrainsProperty.MissionZooIndex++;
            // ZooRewardManager.instance.DisenableZooOld();
        }
        if (isCollectReward)
        {
            ItemsRewardData.Instance.ResetCollectChallenge();
            ItemsRewardData.Instance.ResetMaxItemCollects();
            ItemsRewardData.Instance.AddIdGiftItems(1);
        }
        btnTapToClaim.gameObject.SetActive(false);
    }

    public void SetUpOpenReward(int indexMatch)
    {
        SoundManager.Instance.PlayEffect(SoundList.open_items_reward);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        LevelChestShow.SetActive(false);
        LevelChestOpen.SetActive(true);
        coins.GetComponent<RectTransform>().DOAnchorPos(new Vector2(rectCoinsPos.x, rectCoinsPos.y), 1f);
        items.GetComponent<RectTransform>().DOAnchorPos(new Vector2(rectItemsPos.x, rectItemsPos.y), 1f);
        collectEatItems.valueCoin = coinsValues;
        collectEatItems.valueItems = indexMatch;        
    }

   


    public void ChestFlyToOpen()
    {
        chest_TargetFly.GetComponent<RectTransform>().DOAnchorPos(new Vector2(rectChestPos.x, rectChestPos.y), 1.5f);
        StartCoroutine(DelaySetupChest());
    }

    IEnumerator DelaySetupChest()
    {
        yield return new WaitForSecondsRealtime(2f);
        shine.SetActive(true);
        coins.SetActive(true);
        items.SetActive(true);
        btnTapToClaim.gameObject.SetActive(true);
      
    }
}
