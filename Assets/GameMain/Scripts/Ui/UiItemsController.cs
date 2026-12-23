using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UiItemsController : MonoBehaviour
{
    public int currentItems;
    public TextMeshProUGUI textItems;
    public Image icon;
    public GameObject checkIcon;
    public int id_Item;
    public GameObject imageMask;
    public ParticleSystem check_Vfx;
    public ParticleSystem finish_Vfx;
    public void SetUpItem(ItemsRequireInGame itemsRequireInGame)
    {
        imageMask.SetActive(false);
        id_Item = itemsRequireInGame.id;
        currentItems = itemsRequireInGame.numberRequire;
        textItems.text = itemsRequireInGame.numberRequire.ToString();
        icon.sprite = LevelManager.instance.dataItemsScriptable.items[itemsRequireInGame.id].itemIcon;
        gameObject.SetActive(true);
    }
}
