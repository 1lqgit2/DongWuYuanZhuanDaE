using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using DG.Tweening;

public class PropsCollect : MonoBehaviour
{
    private float timeFly = .2f;
    bool isFlying;
    private void OnMouseUpAsButton()
    {
        if (GameManager.instance.gameOver == false && InGameUiManager.gameIsPause == false && InGameUiManager.gameWon == false && !GameManager.instance.isPoup)
        {
            SoundManager.Instance.PlayEffect(SoundList.sound_touch_items);
            Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);
            gameObject.GetComponent<Outline>().enabled = false;                
            GameManager.instance.SetBlinkCurrentItems();
            GameManager.instance.tileBar.Add(gameObject);
            gameObject.GetComponent<ItemId>().isInTileBar = true;
            GameManager.instance.MoveItemToItemList();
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
        });
    }
}
