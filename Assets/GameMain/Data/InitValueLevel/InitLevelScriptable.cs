
using UnityEngine;

[CreateAssetMenu(fileName = "InitLevelData", menuName = "ScriptableObjects/InitDataLevelScriptable", order = 1)]
public class InitLevelScriptable : ScriptableObject
{   
    public ItemsRequireInit[] itemsInitLevel;

}
[System.Serializable]
public class ItemsRequireInit
{
    public int numberRequire;   
}