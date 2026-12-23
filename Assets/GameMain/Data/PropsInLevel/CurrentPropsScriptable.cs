using UnityEngine;
[CreateAssetMenu(fileName = "PropsLevel", menuName = "ScriptableObjects/PropsCurrentLevelScriptable", order = 1)]
public class CurrentPropsScriptable : ScriptableObject
{
    public PropsInLevel[] propInLevel;
}

[System.Serializable]

public class PropsInLevel
{
    public int id;
    public int number;
}
