using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlertAnimationUi : MonoBehaviour
{
    public GameObject alert;
    public float delayTime;
    private void OnEnable()
    {
        StartCoroutine("DelayShow");
    }
   
    IEnumerator DelayShow()
    {
       
        for(int i = 0; i <= 1000; i++)
        {
            alert.gameObject.SetActive(true);
            yield return new WaitForSecondsRealtime(delayTime);
            alert.gameObject.SetActive(false);
            yield return new WaitForSecondsRealtime(delayTime);
            alert.gameObject.SetActive(true);
        }
        
    }

   
}
