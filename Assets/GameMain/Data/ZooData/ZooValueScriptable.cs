using UnityEngine;
[CreateAssetMenu(fileName = "ZooValueData", menuName = "ScriptableObjects/ZooValueScriptable", order = 1)]
public class ZooValueScriptable : ScriptableObject
{
    public ZooValue[] zooValues;
}

[System.Serializable]
public class ZooValue
{
    public string zooName;
    public int maxZoo;
    public Sprite newMisson;
}