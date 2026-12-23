using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TandTBrothers.Utils;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class NotifyPanel : SingletonMono<NotifyPanel>
{
    public TextMeshProUGUI textContent;
    public Image bg;
    public float timeFade;
    public float timeDelay;

    private string _idDg = "notify";
    private string _idBg = "notifybg";

    public void ShowNotify(string content)
    {
        DOTween.Kill(_idDg);
        DOTween.Kill(_idBg);
        textContent.text = content;
        textContent.gameObject.SetActive(true);
        bg.gameObject.SetActive(true);
        bg.DOFade(.9f, 0);
        textContent.DOFade(1,0);

        textContent.DOFade(0,timeFade).SetId(_idDg).SetDelay(timeDelay).OnComplete(()=> {
            textContent.gameObject.SetActive(false);
            bg.gameObject.SetActive(false);
        }).OnStart(()=> {
            bg.DOFade(0, timeFade).SetId(_idBg);
        });
    }


}
