using UnityEngine;

[CreateAssetMenu(fileName = "ItemsSpecialData", menuName = "ScriptableObjects/SpawnDataSpecialItemsScriptable", order = 1)]
public class DataItemsSpecialScriptable : ScriptableObject
{
    public ItemsForSpin[] itemCollect;
}
[System.Serializable] 
public class ItemsForSpin
{
    public Sprite itemsIcon;
}