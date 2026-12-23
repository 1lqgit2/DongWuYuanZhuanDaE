using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class IAPData
{
    public IAPItem[] iAPItems;
}
[System.Serializable]
public class IAPItem
{
    public string name;
    public string bundleId;
    public int valueCurrency;
    public float valueUsd;
    public string typeIAPItem;
}

public enum TypeIAPItem
{
    USD,
    ADS,
    NOADS
}