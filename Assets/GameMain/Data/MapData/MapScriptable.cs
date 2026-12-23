using UnityEngine;

[CreateAssetMenu(fileName = "MapData", menuName = "ScriptableObjects/SpawnMapScriptable", order = 1)]
public class MapScriptable : ScriptableObject
{
    public ItemsInMap[] itemsInMaps;
    public ItemsSpawnMap[] itemsSpawnMaps;
}
[System.Serializable]
public class ItemsInMap
{
    public int id;
    public int numerCount;
    public int idType; // 0 = grass ; 1 = tree
}
[System.Serializable] 
public class ItemsSpawnMap
{
    public int id;
}