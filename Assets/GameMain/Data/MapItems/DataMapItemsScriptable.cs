using UnityEngine;

[CreateAssetMenu(fileName = "ItemsDataMap", menuName = "ScriptableObjects/SpawnDataItemsMapScriptable", order = 1)]
public class DataMapItemsScriptable : ScriptableObject
{
    public ItemsObjects[] itemsObjects;
}
[System.Serializable] 
public class ItemsObjects
{
    public GameObject itemGameObjects;
    public string name;
}