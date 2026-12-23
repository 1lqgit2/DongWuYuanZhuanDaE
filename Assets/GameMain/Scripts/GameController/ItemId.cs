using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemId : MonoBehaviour
{
    public int id; 
    public int idScale;
    public Vector3 scale;
    public bool isInTileBar = false;
    public bool isUfo = false;
    public bool isCollectItems;
    public bool isCollectItemsAnimal;
    public bool isOutLine;
    public bool isToturial;
    public bool isItems;
    public bool isBird;
    private void Start()
    {
        scale = this.gameObject.transform.localScale;     
    }
    
  
}
