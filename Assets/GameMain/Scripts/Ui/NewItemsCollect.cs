using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class NewItemsCollect : MonoBehaviour
{
    public string nameItem;
    public Image imageItem;
   // public TextMeshProUGUI textNameItems;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SetUpItem(ItemsRequireInGame itemsRequireInGame)
    {
   
        imageItem.sprite = LevelManager.instance.dataItemsScriptable.items[itemsRequireInGame.id].itemIcon;
       // textNameItems.text = LevelManager.instance.dataItemsScriptable.items[itemsRequireInGame.id].itemName.ToString();
            
    }
}
