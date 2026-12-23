using UnityEngine;
[CreateAssetMenu(fileName = "TimeLevelData", menuName = "ScriptableObjects/TimeDataScriptable", order = 1)]
public class TimeDataScriptable : ScriptableObject
{
    public TimeLevelData[] levelTime;
}

[System.Serializable]
public class TimeLevelData
{
    public float timeMin;
    public float timeMax;
    public float idClock;
    public bool levelHard;
    public string difficulty;
}


