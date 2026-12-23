using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemsSupportData : MonoBehaviour
{
    public static ItemsSupportData Instance;

    [SerializeField] private int suggestItems;
    [SerializeField] private int returnItems;
    [SerializeField] private int freezeItems;
    [SerializeField] private int powerStopItems;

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
        suggestItems = PlayerPrefs.GetInt("SUGGESTITEMS", suggestItems);
        returnItems = PlayerPrefs.GetInt("RETURNITEMS", returnItems);
        freezeItems = PlayerPrefs.GetInt("FREEZEITEMS", freezeItems);
        powerStopItems = PlayerPrefs.GetInt("POWERSTOPITEMS", powerStopItems);
    }

    public int SuggestItems
    {
        get { return suggestItems; }
        set { suggestItems = value; }
    }

    public int ReturnItems
    {
        get { return returnItems; }
        set { returnItems = value; }
    }

    public int FreezeItems
    {
        get { return freezeItems; }
        set { freezeItems = value; }
    }

    public int PowerStopItems
    {
        get { return powerStopItems; }
        set { powerStopItems = value; }
    }


    public void RemoveMangetIngame()
    {
        suggestItems--;
        PlayerPrefs.SetInt("SUGGESTITEMS", suggestItems);
        SupportButtonsManager.instance.CheckShowAddSuggest();
    }

    public void AddSuggestItems(int suggestIndex)
    {
        suggestItems += suggestIndex;
        PlayerPrefs.SetInt("SUGGESTITEMS", suggestItems);
    }
    public void AddMangetIngame(int suggestIndex)
    {
        suggestItems += suggestIndex;
        PlayerPrefs.SetInt("SUGGESTITEMS", suggestItems);
        if (SupportButtonsManager.instance != null)
        {
            SupportButtonsManager.instance.CheckShowAddSuggest();
        }
       
    }
    // Return Items

    public void RemoveReturnItems()
    {
        returnItems--;
        PlayerPrefs.SetInt("RETURNITEMS", returnItems);
        SupportButtonsManager.instance.CheckShowAddReturn();
    }
    public void AddReturnItems(int returnIndex)
    {
        returnItems += returnIndex;
        PlayerPrefs.SetInt("RETURNITEMS", returnItems);
    }
    public void AddReturnIngame(int returnIndex)
    {
        returnItems += returnIndex;
        PlayerPrefs.SetInt("RETURNITEMS", returnItems);
        if(SupportButtonsManager.instance != null)
        {
            SupportButtonsManager.instance.CheckShowAddReturn();
        }
        
    }


    // Freeze Time Items

    public void RemoveFreezeItems()
    {
        freezeItems--;
        PlayerPrefs.SetInt("FREEZEITEMS", freezeItems);
        SupportButtonsManager.instance.CheckShowAddFreeze();
    }
    public void AddFreezeItems(int freezeIndex)
    {
        freezeItems += freezeIndex;
        PlayerPrefs.SetInt("FREEZEITEMS", freezeItems);
    }
    public void AddFreezeInGame(int freezeIndex)
    {
        freezeItems += freezeIndex;
        PlayerPrefs.SetInt("FREEZEITEMS", freezeItems);
        if (SupportButtonsManager.instance != null)
        {
            SupportButtonsManager.instance.CheckShowAddFreeze();
        }
       
    }

    // Power Stop Items

    public void RemoveStopPowerItems()
    {
        powerStopItems--;
        PlayerPrefs.SetInt("POWERSTOPITEMS", powerStopItems);
        SupportButtonsManager.instance.CheckShowAddStop();
    }
    public void AddStopPowerItems(int powerIndex)
    {
        powerStopItems += powerIndex;
        PlayerPrefs.SetInt("POWERSTOPITEMS", powerStopItems);
       
    }
    public void AddStopPowerInGame(int powerIndex)
    {
        powerStopItems += powerIndex;
        PlayerPrefs.SetInt("POWERSTOPITEMS", powerStopItems);
        if (SupportButtonsManager.instance != null)
        {
            SupportButtonsManager.instance.CheckShowAddStop();
        }
        
    }
}
