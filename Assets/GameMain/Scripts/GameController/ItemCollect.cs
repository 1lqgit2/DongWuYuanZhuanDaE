using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using DG.Tweening;
public class ItemCollect : MonoBehaviour
{
    private float timeFly = .7f;
    bool isFlying;
    private void OnMouseUpAsButton()
    {
        if (!GameManager.instance.gameOver && InGameUiManager.gameIsPause == false && InGameUiManager.gameWon == false && !GameManager.instance.isPoup && GameManager.instance.gameStart)
        {
            StartCoroutine(DelayAnimItems());
          
        }
    }

    IEnumerator DelayAnimItems()
    {
        SoundManager.Instance.PlayEffect(SoundList.sound_touch_items);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
        gameObject.GetComponent<Outline>().enabled = false;
        gameObject.GetComponent<ItemsController>().StopTouchCatch();
        gameObject.GetComponent<ItemsController>().DisEnableNavemesh();
        gameObject.GetComponent<ItemsController>().enabled = false;
        InGameUiManager.instance.CheckTotalItems(gameObject.GetComponent<ItemId>().id);
        gameObject.transform.localScale = gameObject.GetComponent<ItemId>().scale * 2f;
        yield return new WaitForSeconds(0.1f);      
        GameManager.instance.tileBar.Add(gameObject);
        GameManager.instance.itemsInCurrentLevel.Remove(gameObject);
        gameObject.GetComponent<ItemId>().isInTileBar = true;
        GameManager.instance.SetBlinkCurrentItems();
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
            if (gameObject.GetComponent<ItemId>().isBird)
            {
                gameObject.GetComponent<Animator>().SetTrigger("Idle");
            }        
            GameManager.instance.isMatch = true;
        });
    }
}
