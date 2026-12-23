using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
using TandTBrothers.Utils;
using UnityEngine.Networking;

public class PopupBuy : SingletonMono<PopupBuy>
{
    public Sprite[] spriteCoin;
    public Sprite[] spriteGem;
    public Sprite[] spriteIcon;

    public Image imageIcon;
    public Image imageCoin;
    public Image imageBall;
    public GameObject content;
    public GameObject coinGroup;
    public GameObject ballSkinGroup;


    public TextMeshProUGUI textValue;
    public TextMeshProUGUI textTitle;

    public Transform popup;
    public CanvasGroup canvasGroup;
    public Button buttonOK;

    private void Start()
    {
        UIReset();
    }

    /// <summary>
    /// Initialize all UI.
    /// </summary>
    public void UIReset()
    {
        buttonOK.onClick.RemoveAllListeners();
        buttonOK.onClick.AddListener(() => { Click_Cancel(); });
        canvasGroup.DOKill();
        canvasGroup.DOFade(0f, 0f);
        popup.transform.DOKill();
        popup.transform.DOScale(0f, 0f);
        content.SetActive(false);

        ballSkinGroup.SetActive(false);
        imageIcon.gameObject.SetActive(false);
        coinGroup.SetActive(false);
    }

    /// <summary>
    /// If coin is selected, coin information is displayed.
    /// </summary>
    public void SetCoin(int num, int value)
    {
        coinGroup.SetActive(true);

        textTitle.text = "获取金币？";
        imageCoin.sprite = spriteCoin[num];
        imageIcon.SetNativeSize();

        textValue.text = game.main.Utility.ChangeThousandsSeparator(value);

        Open();
    }


    /// <summary>
    /// //If gem is selected, display gem information
    /// </summary>
    public void SetGem(int num, int value)
    {
        coinGroup.SetActive(true);

        textTitle.text = "获取宝石？";
        imageCoin.sprite = spriteCoin[num];
        imageIcon.SetNativeSize();

        textValue.text = game.main.Utility.ChangeThousandsSeparator(value);

        Open();
    }

    /// <summary>
    /// //Shows icon information when icon is selected
    /// </summary>
    public void SetIcon(int num)
    {
        
        imageIcon.gameObject.SetActive(true);

        textTitle.text = "获取？";

        imageIcon.sprite = spriteIcon[num];
        imageIcon.SetNativeSize();

        Open();
    }

    /// <summary>
    /// //Shows skin information when skin is selected
    /// </summary>
    public void SetBallIcon(Sprite sprite)
    {
        ballSkinGroup.SetActive(true);
        ballSkinGroup.SetActive(true);

        textTitle.text = "获取？";

        imageBall.sprite = sprite;
        imageBall.SetNativeSize();

        Open();
    }


    void Open()
    {
        Debug.Log(this.gameObject.activeSelf);
        content.SetActive(true);
        canvasGroup.DOKill();
        canvasGroup.DOFade(1f, 0.2f).SetEase(Ease.OutSine);
        popup.transform.DOKill();
        popup.transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack);
        
    }


    public void Click_Cancel()
    {
        UIReset();
    }
}
