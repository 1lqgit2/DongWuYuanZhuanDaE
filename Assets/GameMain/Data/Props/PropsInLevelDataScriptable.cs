using UnityEngine;
[CreateAssetMenu(fileName = "PropsData", menuName = "ScriptableObjects/PropsDataScriptable", order = 1)]
public class PropsInLevelDataScriptable : ScriptableObject
{
    public Props[] props;
}
[System.Serializable]
public class Props
{
    public GameObject propsGameObjects;
}