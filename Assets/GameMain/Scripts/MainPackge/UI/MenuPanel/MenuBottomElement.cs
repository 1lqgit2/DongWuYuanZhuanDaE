using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class MenuBottomElement : MonoBehaviour
{
    public ClickEvent clickEvent;
    public int id;
    public RectTransform rect;
    public RectTransform rectBg;
    public RectTransform icon;
    public RectTransform iconNotify;
    public GameObject supportMenu;
    public Image iconImg;
    public Image bgClick;
    public Button btnClick;
    public GameObject overlayClick;
    public TextMeshProUGUI textNotifyMenu;
    private Vector2 _sizeDeltaClicked;
    private Vector2 _sizeDeltaDeClick;
    private Vector2 _sizeIconClick;
    private Vector2 _sizeIconDeClick;
    private float _timeResize;
    public Sprite _spriteClicked;
    public Sprite _spriteDeClick;
    private Vector2 _posClicked;
    private Vector2 _posDeClick;
    private bool _isCanClick;
    private string _id;
    private Vector2 _posIconBase;


    public void SetUp(Vector2 sizeClicked,Vector2 sizeDeClick
        ,Vector2 sizeIconClick,Vector2 sizeIconDeClick
        ,float timeResize
        , Sprite spriteClicked, Sprite spriteDeClick
        , Vector2 posClicked, Vector2 posDeClick)
    {
        _sizeDeltaClicked = sizeClicked;
        _sizeDeltaDeClick = sizeDeClick;
        _sizeIconClick = sizeIconClick;
        _sizeIconDeClick = sizeIconDeClick;
        _timeResize = timeResize;
        _spriteClicked = spriteClicked;
        _spriteDeClick = spriteDeClick;
        _posClicked = posClicked;
        _posDeClick = posDeClick;
        _posClicked = posClicked;
        _posDeClick = posDeClick;
    }

    private void Awake()
    {
        btnClick.onClick.AddListener(OnClick);
        _id = name;
        _posIconBase = icon.anchoredPosition;
    }

    private void OnClick()
    {
        clickEvent.Invoke(id,_isCanClick);
        if (!_isCanClick)
        {
            DOTween.Kill(_id);
            icon.DOAnchorPos(_posIconBase,.05f).OnComplete(()=> {
                icon.DOPunchAnchorPos(new Vector2(10, 0), .5f, 10).SetId(_id);
            });
            return;
        }
        SetUpCliked();
    }

    public void SetUpCliked()
    {
        //rect.DOSizeDelta(_sizeDeltaClicked, _timeResize).SetEase(Ease.Linear);
        icon.DOSizeDelta(_sizeIconClick, _timeResize).SetEase(Ease.Linear);
        //rectBg.DOAnchorPos(_posClicked,_timeResize).SetEase(Ease.Linear);
        //bgClick.sprite = _spriteClicked;
        overlayClick.SetActive(true);
        supportMenu.SetActive(true);
    }

    public void SetUpDeClick()
    {
        //rect.DOSizeDelta(_sizeDeltaDeClick, _timeResize).SetEase(Ease.Linear);
        icon.DOSizeDelta(_sizeIconDeClick, _timeResize).SetEase(Ease.Linear);
        //rectBg.DOAnchorPos(_posDeClick, _timeResize).SetEase(Ease.Linear);
        //bgClick.sprite = _spriteDeClick;
        supportMenu.SetActive(false);
        overlayClick.SetActive(false);
    }

    public void SetLock(Sprite sprtLock)
    {
        _isCanClick = false;
        iconImg.sprite = sprtLock;
    }

    public void SetUnLock(string nameNotify)
    {
        _isCanClick = true;
        textNotifyMenu.text = nameNotify;
        //supportMenu.SetActive(true);
    }

    public void SetOnNotify(bool isOnNotify)
    {
        iconNotify.gameObject.SetActive(isOnNotify);
    }
}

[System.Serializable]
public class ClickEvent : UnityEvent<int,bool>
{
}