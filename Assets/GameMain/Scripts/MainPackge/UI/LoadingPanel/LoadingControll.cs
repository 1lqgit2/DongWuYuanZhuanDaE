using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class LoadingControll : MonoBehaviour
{
    [SerializeField] Image fillLoading;
    public void SetFillLoading(float value)
    {
        //Debug.LogError("Value " + value);
        fillLoading.fillAmount = value;
    }
  
}
