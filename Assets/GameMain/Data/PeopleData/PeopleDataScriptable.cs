using UnityEngine;
[CreateAssetMenu(fileName = "PeopleData", menuName = "ScriptableObjects/PeopleDataScriptable", order = 1)]
public class PeopleDataScriptable : ScriptableObject
{
    public PeopleData[] peopleDatas;

    [System.Serializable]
    public class PeopleData
    {
        public GameObject people;
    }

}
