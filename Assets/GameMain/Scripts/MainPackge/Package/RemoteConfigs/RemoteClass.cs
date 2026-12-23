using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class InterAdConfigs
{
    public bool Enable = true;
    public int DelayFirst = 70;
    public int DelayBetween = 30;
}


[Serializable]
public class VersioningRemoteData
{
    public bool ForceUpdate = false;
    public string LastVersion = "0.2.1";
    //public int DelayBetween = 30;
}
