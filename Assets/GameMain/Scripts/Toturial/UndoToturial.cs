using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UndoToturial : MonoBehaviour
{
 
    // Start is called before the first frame update
    void Start()
    {     
       if (ConstrainsProperty.Undo == 0)
       {
        gameObject.GetComponent<ItemsController>().StopMove();
        gameObject.GetComponent<ItemsController>().DisEnableNavemesh();
        gameObject.GetComponent<ItemsController>().enabled = false;
        GameManager.instance.tileBar.Add(gameObject);
        gameObject.GetComponent<ItemId>().isInTileBar = true;
        GameManager.instance.MoveItemToItemList();
        gameObject.transform.rotation = Quaternion.identity;
        gameObject.transform.Rotate(-47.321f, 180f, 0f, Space.Self);
        gameObject.GetComponent<Collider>().enabled = false;
      
       }                                      
    }


}
