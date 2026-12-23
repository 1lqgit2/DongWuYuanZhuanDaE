using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class GetIconSpecialItems : MonoBehaviour
{
    public DataItemsSpecialScriptable dataItemsSpecial;
    [SerializeField] Image iconItems;
    // Start is called before the first frame update
    private void Awake()
    {

        iconItems.sprite = dataItemsSpecial.itemCollect[ConstrainsProperty.IndexImageColect].itemsIcon;

    }
    private void Update()
    {
        iconItems.sprite = dataItemsSpecial.itemCollect[ConstrainsProperty.IndexImageColect].itemsIcon;
    }


}
