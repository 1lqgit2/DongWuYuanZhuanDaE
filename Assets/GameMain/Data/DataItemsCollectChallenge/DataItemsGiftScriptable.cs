using UnityEngine;

[CreateAssetMenu(fileName = "ItemsForGiftData", menuName = "ScriptableObjects/SpawnDataItemsGiftScriptable", order = 1)]
public class DataItemsGiftScriptable : ScriptableObject
{
    public ItemsForGift[] itemsForGifts;
}
[System.Serializable] 
public class ItemsForGift
{
    public int id;
    public GameObject itemsGameObjects;
    public Sprite iconImage;
}