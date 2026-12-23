using UnityEngine;

[CreateAssetMenu(fileName = "ItemsData", menuName = "ScriptableObjects/SpawnDataItemsScriptable", order = 1)]
public class DataItemsScriptable : ScriptableObject
{
    public Items[] items;
}

[System.Serializable]
public class Items
{
    public GameObject itemGameObjects;
    public Sprite itemIcon;
}