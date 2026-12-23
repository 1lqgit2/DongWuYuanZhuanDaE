using UnityEngine;
[CreateAssetMenu(fileName = "ItemsGeneralData", menuName = "ScriptableObjects/ItemsGeneralScriptable", order = 1)]
public class ItemsGeneralScriptable : ScriptableObject
{
    public ItemsGeneral[] generalItems;
}
[System.Serializable]
public class ItemsGeneral
{
    public int id;
    public GameObject itemsGameObjects;
    public Sprite iconImage;
}