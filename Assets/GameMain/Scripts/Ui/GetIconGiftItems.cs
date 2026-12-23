using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class GetIconGiftItems : MonoBehaviour
{
    public DataItemsGiftScriptable giftScriptable;
    [SerializeField] Image iconItems;
    // Start is called before the first frame update
    private void Awake()
    {
        iconItems.sprite = giftScriptable.itemsForGifts[ItemsRewardData.Instance.IdGiftItems].iconImage;
    }
    private void Update()
    {
        iconItems.sprite = giftScriptable.itemsForGifts[ItemsRewardData.Instance.IdGiftItems].iconImage;
    }
}
