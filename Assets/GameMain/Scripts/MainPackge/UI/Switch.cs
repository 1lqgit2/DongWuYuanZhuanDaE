using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class Switch : MonoBehaviour
{

    public enum SwitchType
    {
        Music,
        Sound,
        Vibrate
    }

    public SwitchType switchType;
    public Button btnClick;
    public Image icon;
    public Image iconMute;
    public Color colorOff;
    public Sprite[] spriteIcon;

    public Transform stwitchButton;
    public Image imageHandle;
    public Image imageBg;
    private bool _isOn;
    private Color _colorBase;

    private void Awake()
    {
        _colorBase = icon.color;
        btnClick.onClick.AddListener(OnClick);
    }

    private void Start()
    {
        CheckStyleSwitch();
    }

    private void CheckStyleSwitch()
    {
        switch (switchType)
        {
            case SwitchType.Vibrate:
                _isOn = Data.IsVibrateOn;
                break;
            case SwitchType.Music:
                _isOn = Data.IsMusicOn;
                break;
            case SwitchType.Sound:
                _isOn = Data.IsSoundOn;
                break;
        }
        SetSwitch();
    }


    /// <summary>
    /// Switch on off setting
    /// </summary>
    public void SetSwitch()
    {
        stwitchButton.DOKill();
        iconMute.gameObject.SetActive(!_isOn);
        if (_isOn)
        {
            //icon.sprite = spriteIcon[1];
            icon.DOColor(_colorBase, .15f);

            imageHandle.DOKill();
            imageBg.DOKill();
            imageHandle.DOColor(game.main.Utility.HexToColor("29d2af"), 0.15f).SetEase(Ease.OutCubic).SetUpdate(true);
            imageBg.DOColor(game.main.Utility.HexToColor("16958e"), 0.15f).SetEase(Ease.OutCubic).SetUpdate(true);

            stwitchButton.transform.DOKill();
            stwitchButton.DOLocalMoveX(42.3f, 0.2f).SetUpdate(true);


        }
        else
        {
            //icon.sprite = spriteIcon[0];
            icon.DOColor(colorOff, .15f);

            imageHandle.DOKill();
            imageBg.DOKill();
            imageHandle.DOColor(game.main.Utility.HexToColor("6b6185"), 0.15f).SetEase(Ease.OutCubic).SetUpdate(true);
            imageBg.DOColor(game.main.Utility.HexToColor("3b3253"), 0.15f).SetEase(Ease.OutCubic).SetUpdate(true);

            stwitchButton.transform.DOKill();
            stwitchButton.DOLocalMoveX(-42.3f, 0.2f).SetUpdate(true);
        }
    }

    public void OnClick()
    {
        switch(switchType)
        {
            case SwitchType.Vibrate:
                Data.IsVibrateOn = !Data.IsVibrateOn;
                if (!Data.IsVibrateOn)
                {
#if UNITY_IOS
            if (PlayManager.Instance.isHaptic) {
                //iOSHapticFeedback.Instance.Trigger(iOSHapticFeedback.iOSFeedbackType.ImpactMedium);
                //0 : small 1 : light 2 : midium 3 : heavy 4 : success 5 : warring 6 : falure 7 : onoff 
            }
#endif
                }
                break;
            case SwitchType.Music:
                Data.IsMusicOn = !Data.IsMusicOn;
                SoundManager.Instance.CheckMusic();
                break;
            case SwitchType.Sound:
                Data.IsSoundOn = !Data.IsSoundOn;
                SoundManager.Instance.CheckSound();
                break;
        }


        CheckStyleSwitch();
    }
}

