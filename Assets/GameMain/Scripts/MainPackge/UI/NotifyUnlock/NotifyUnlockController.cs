using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TandTBrothers.Utils;
using TMPro;
using DG.Tweening;

public class NotifyUnlockController : SingletonMono<NotifyUnlockController>
{
    public GameObject bgShow;
    public TextMeshProUGUI textContent;
    private Coroutine _threadWaitTime = null;

    public void Show(string contentShow,float timeShow)
    {
        textContent.text = contentShow;
        bgShow.transform.DOScale(Vector3.zero, 0).OnComplete(()=> {
            bgShow.SetActive(true);
            bgShow.transform.DOScale(Vector3.one, 0.35f);
        });
        Hide(timeShow);
    }

    public void Hide(float timeShow)
    {
        if (_threadWaitTime != null)
        {
            StopCoroutine(_threadWaitTime);
        }
        _threadWaitTime = StartCoroutine(IEWaitShow(timeShow));
    }

    private IEnumerator IEWaitShow(float timeShow)
    {
        yield return new WaitForSeconds(timeShow);
        bgShow.SetActive(false);
    }
}
