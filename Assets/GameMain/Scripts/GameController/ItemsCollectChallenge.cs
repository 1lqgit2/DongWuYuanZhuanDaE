using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using DG.Tweening;

public class ItemsCollectChallenge : MonoBehaviour
{
    private float timeFly = .7f;
    bool isFlying;

    private void OnMouseUpAsButton()
    {
        if (GameManager.instance.gameOver == false && InGameUiManager.gameIsPause == false && InGameUiManager.gameWon == false)
        {
            SoundManager.Instance.PlayEffect(SoundList.sound_touch_items);
            Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
            if (gameObject.GetComponent<ItemId>().isCollectItemsAnimal)
            {
                gameObject.GetComponent<Outline>().enabled = false;
                gameObject.GetComponent<ItemsController>().StopMove();
                gameObject.GetComponent<ItemsController>().DisEnableNavemesh();
                gameObject.GetComponent<ItemsController>().enabled = false;
            }
            GameManager.instance.tileBar.Add(gameObject);            
            gameObject.GetComponent<ItemId>().isInTileBar = true;
            gameObject.transform.rotation = Quaternion.identity;
            gameObject.transform.Rotate(-47.321f, 180f, 0f, Space.Self);
            gameObject.GetComponent<Collider>().enabled = false;
            gameObject.GetComponent<Rigidbody>().isKinematic = true;
        }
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
            GameManager.instance.isCollect = true;
        });
    }
}
