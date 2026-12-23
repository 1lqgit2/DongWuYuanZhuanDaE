using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemsRewardData : MonoBehaviour
{
    public static ItemsRewardData Instance;

    [Header("CURRENT VALUE OF REWARD")]
    [SerializeField] private float starChestCurrent;
    [SerializeField] private float colectChallengeCurrent;
    [SerializeField] private float itemsAnimalCurrent;  
    [Header("MAX VALUE OF REWARD")]
    public float starChestMax;
    public float collectChallengeMax;   
    [Header("CURRENT VALUE EAT ITEMS")]
    public int totalStar;
    public int totalCollectItems;
    public int totalItemsZoo;
    
    [Header("CHECK OPEN REWARD")]
    public bool isReward = false;
    public bool isCheckPoup;
    public bool isOpenReward;
    [Header("BUDING ZOO")]
    public int indexAnimal;
    public int indexGroup;
    public bool is_ZooReward;
    [Header("VALUE MAX COLLECT")]
    [SerializeField] private int idItemCollects;
    [SerializeField] private int minValueCollect;
    [SerializeField] private int maxValueCollect;
    public bool is_Collect = false;
    [Header("VALUE MIN MAX STAR")]
    [SerializeField] private int minStar;
    [SerializeField] private int maxStar;
    [Header("BOOSTER REWARD")]
    [SerializeField] private int ufoCurrentValue;
    [SerializeField] private int time_Extra;
    [Header("ID FOR IAP SHOW")]
    public int id_Pack;
    private void Awake()
    {
        if (Instance)
        {
            DestroyImmediate(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    
    }
    // Start is called before the first frame update
    void Start()
    {
        starChestCurrent = PlayerPrefs.GetFloat("STARCHEST", starChestCurrent);       
        starChestMax = PlayerPrefs.GetFloat("STARCHESTMAX", starChestMax);

        colectChallengeCurrent = PlayerPrefs.GetFloat("SPINREWARD", colectChallengeCurrent);
        collectChallengeMax = PlayerPrefs.GetFloat("MAXSPINREWARD", collectChallengeMax);

        itemsAnimalCurrent = PlayerPrefs.GetFloat("CURRENTANIMAL", itemsAnimalCurrent);

        idItemCollects = PlayerPrefs.GetInt("ITEMSFORGIFT", idItemCollects);
        indexAnimal = PlayerPrefs.GetInt("ADDITEMSTOHOME", indexAnimal);
        indexGroup = PlayerPrefs.GetInt("ADDGROUPTOHOME", indexGroup);
        ufoCurrentValue = PlayerPrefs.GetInt("UFOBOOSTER", ufoCurrentValue);
        time_Extra = PlayerPrefs.GetInt("TIMEEXTRA", time_Extra);
        isCheckPoup = true;
    }

    // STAR REWARD
    public float StarChestCurrentValue
    {
        get { return starChestCurrent; }
        set { starChestCurrent = value; }
    }
    public void AddValueStarChest(int starIndex)
    {
        starChestCurrent += starIndex;
        PlayerPrefs.SetFloat("STARCHEST", starChestCurrent);
    }
    public void ResetValueStarChest()
    {
        starChestCurrent = 0;
        PlayerPrefs.SetFloat("STARCHEST", starChestCurrent);
    }
    public void ResetValueMaxStar()
    {
        starChestMax = Random.Range(minStar, maxStar);
        PlayerPrefs.SetFloat("STARCHESTMAX", starChestMax);
    }


    // SPIN WHEEL REWARD

    public float CollectItemsCurrentValue
    {
        get { return colectChallengeCurrent; }
        set { colectChallengeCurrent = value; }
    }
    public void AddCollectChallenge(int itemsIndex)
    {
        colectChallengeCurrent += itemsIndex;
        PlayerPrefs.SetFloat("SPINREWARD", colectChallengeCurrent);
    }
    public void ResetCollectChallenge()
    {
        colectChallengeCurrent = 0;
        PlayerPrefs.SetFloat("SPINREWARD", colectChallengeCurrent);
    }
    public void ResetMaxItemCollects()
    {
        collectChallengeMax = Random.Range(minValueCollect, maxValueCollect);
        PlayerPrefs.SetFloat("MAXSPINREWARD", collectChallengeMax);
    }

    // ZOO HOME REWARD

    public float AnimalsCurrentValue
    {
        get { return itemsAnimalCurrent; }
        set { itemsAnimalCurrent = value; }
    }
    public void AddValueAnimals(int animalsIndex)
    {
        itemsAnimalCurrent += animalsIndex;
        PlayerPrefs.SetFloat("CURRENTANIMAL", itemsAnimalCurrent);
    }
    public void ResetValueAnimas()
    {
        itemsAnimalCurrent = 0;
        PlayerPrefs.SetFloat("CURRENTANIMAL", itemsAnimalCurrent);
    }

    // hien thi text mo chest

    public int UfoBoosterCurrent
    {
        get { return ufoCurrentValue; }
        set { ufoCurrentValue = value; }
    }
    public int TimeExtra
    {
        get { return time_Extra; }
        set { time_Extra = value; }
    }





    public int IdGiftItems
    {
        get { return idItemCollects; }
        set { idItemCollects = value; }
    }

    public void AddUfoBooster(int ufoIndex)
    {
        ufoCurrentValue += ufoIndex;
        PlayerPrefs.SetInt("UFOBOOSTER", ufoCurrentValue);
    }
    public void SpendUfoBooster(int ufoIndex)
    {
        ufoCurrentValue -= ufoIndex;
        PlayerPrefs.SetInt("UFOBOOSTER", ufoCurrentValue);
    }

    public void AddTimeExtra(int timeIndex)
    {
        time_Extra += timeIndex;
        PlayerPrefs.SetInt("TIMEEXTRA", time_Extra);
    }
    public void SpenTimeExtra(int timeIndex)
    {
        time_Extra -= timeIndex;
        PlayerPrefs.SetInt("TIMEEXTRA", time_Extra);
    }


    public void AddIdGiftItems(int idGiftIndex)
    {
        idItemCollects += idGiftIndex;
        PlayerPrefs.SetInt("ITEMSFORGIFT", idItemCollects);
    }



   

 
    // DUNG CHO BUILD ZOO

    public int IndexAnimal
    {
        get { return indexAnimal; }
        set { indexAnimal = value; }
    }
    public void AddIndexAnimal()
    {
        indexAnimal += 1;
        PlayerPrefs.SetInt("ADDITEMSTOHOME", indexAnimal);
    }
    public int IndexGroup
    {
        get { return indexGroup; }
        set { indexGroup = value; }
    }
    public void AddIndexGroup()
    {
        indexGroup += 1;
        PlayerPrefs.SetInt("ADDGROUPTOHOME", indexGroup);
    }
    public void ResetAnimalGroup()
    {
        indexAnimal = -1;
        PlayerPrefs.SetInt("ADDITEMSTOHOME", indexAnimal);
    }


}
