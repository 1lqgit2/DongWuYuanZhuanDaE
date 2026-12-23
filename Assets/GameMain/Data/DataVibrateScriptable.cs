using UnityEngine;

[CreateAssetMenu(fileName = "MapData", menuName = "ScriptableObjects/SpawnDataMapScriptable", order = 1)]
public class DataVibrateScriptable : ScriptableObject
{
 
    [Header("Vibrate")]
    public long vibrateTimeBtnADR;
    public float vibrateTimeBtnIOS;
    public long vibrateTimeEndADR;
    public float vibrateTimeEndIOS;
    public long vibrateTimeLongBtnADR;
    public long vibrateTimeLongEndADR;

}
[System.Serializable]

public enum TYPEBUY
{
    COIN,
    DIAMOND
}