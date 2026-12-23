using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class TouchToturial : MonoBehaviour
{
    private float timeFly = .7f;
    bool isFlying;
    public GameObject hand;
    private void Awake()
    {
      
       GameManager.instance.itemsToturial.Add(gameObject);
        
        
    }
    // Start is called before the first frame update
    void Start()
    {       
        GameManager.instance.CheckHandToturial();
    }

    private void OnMouseUpAsButton()
    {
        StartCoroutine(DelayAnimItems());
    }
    IEnumerator DelayAnimItems()
    {
        SoundManager.Instance.PlayEffect(SoundList.sound_touch_items);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        ConstrainsProperty.CountItems++;
        hand.SetActive(false);
        GameManager.instance.CheckHandToturial();
        ToturialUi.instance.CheckBanerToturial();
        gameObject.GetComponent<ItemsController>().StopTouchCatch();
        gameObject.GetComponent<ItemsController>().DisEnableNavemesh();
        gameObject.GetComponent<ItemsController>().enabled = false;
        GameManager.instance.SetBlinkToturialItems();
        InGameUiManager.instance.CheckTotalItems(gameObject.GetComponent<ItemId>().id);
        gameObject.transform.localScale = gameObject.GetComponent<ItemId>().scale * 2.5f;
        yield return new WaitForSeconds(0.1f);       
        GameManager.instance.tileBar.Add(gameObject);
        GameManager.instance.itemsInCurrentLevel.Remove(gameObject);
        gameObject.GetComponent<ItemId>().isInTileBar = true;
        gameObject.transform.rotation = Quaternion.identity;
        gameObject.transform.Rotate(-47.321f, 180f, 0f, Space.Self);
        gameObject.GetComponent<Collider>().enabled = false;
        GameManager.instance.CheckLowTileBar();
    }


    public void Fly(Vector3 scale)
    {
        if (isFlying)
        {
            return;
        }
        isFlying = true;
        transform.DOLocalMove(Vector3.zero, timeFly).SetEase(Ease.Linear).OnStart(() => {
            transform.DOScale(scale, timeFly).SetEase(Ease.Linear);
        }).OnComplete(() => {
            isFlying = false;
            hand.SetActive(false);
            GameManager.instance.isMatch = true;
        });
    }

}
