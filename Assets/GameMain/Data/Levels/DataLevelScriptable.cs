using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "ScriptableObjects/SpawnDataLevelScriptable", order = 1)]
public class DataLevelScriptable : ScriptableObject
{
    public ItemsRequireInGame[] itemsRequireInGames;
    public ItemsInLevel[] itemsInGames;
    public SpeedItems speedItems;
    public bool isNewItems;
    public bool isColectItems;
    public bool isProps;
    public bool levelHard;
}

[System.Serializable] 
public class ItemsInLevel
{
    public int id;
    public int number;
}

[System.Serializable] 
public class ItemsRequireInGame
{
    public int id;
    public int numberRequire;
    public bool isNewItem;
}
[System.Serializable] 
public class SpeedItems
{
    public float minSpeed;
    public float maxSpeed;
}