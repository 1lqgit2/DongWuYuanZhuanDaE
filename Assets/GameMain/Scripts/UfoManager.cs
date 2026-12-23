using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UfoManager : MonoBehaviour
{
    public UfoController ufoController;
    // Start is called before the first frame update
    void Start()
    {
        if(ConstrainsProperty.UfoBoosterOn == 1 && ItemsRewardData.Instance.UfoBoosterCurrent > 0)
        {
            ufoController.gameObject.SetActive(true);
            ItemsRewardData.Instance.SpendUfoBooster(1);
        }
    }

}
