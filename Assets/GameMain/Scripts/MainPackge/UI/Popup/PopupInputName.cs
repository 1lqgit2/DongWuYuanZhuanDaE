using System.Text.RegularExpressions;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class PopupInputName : PopupBase
{

    public TMP_InputField textNickInput;

    /// <summary>
    /// Called when the OK button is clicked after entering the name
    /// </summary>
    public void ClickOK()
    {
        if (textNickInput.text.Length < 3)
        {

            //If the number of characters is less than the standard, a warning toast pop-up will appear.
            CommonUI.Instance.SetToast("<color=#404252>昵称太短了</color>");
            return;
        }

        //Save nickname in game data
        Data.NickName = textNickInput.text;

        //Called when the OK button is clicked after entering the name
        CommonUI.Instance.SetToast("成功！！");

        //Update information in the upper left
        //(PlayManager.Instance.currentBase as CtrHome).SetMyInfoMyPage();
      //  CommonUI.Instance.SetMyPageInfo();


        Close();
    }

    /// <summary>
    /// Called at input start
    /// </summary>
    public void StartEditing()
    {
        textNickInput.placeholder.transform.SetAsFirstSibling();
        popup.DOKill();
        popup.DOAnchorPosY(150f, 0.25f).SetEase(Ease.InOutFlash);
    }

    /// <summary>
    /// Called when the content has changed
    /// </summary>
    public void ValueChanged()
    {
        string tx = textNickInput.text;
        textNickInput.text = Regex.Replace(tx, @"[^0-9a-zA-Z]", "", RegexOptions.Singleline);
    }

    /// <summary>
    /// alled when input is complete
    /// </summary>
    public void EndEditing()
    {
        string tx = textNickInput.text;
        textNickInput.text = Regex.Replace(tx, @"[^0-9a-zA-Z]", "", RegexOptions.Singleline);
        //PlayManager.Instance.commonUIe.SetToast("<color=#404252>用户名长度需为3-10个字符</color>");

        popup.DOKill();
        popup.DOAnchorPosY(0f, 0.25f).SetEase(Ease.InOutFlash);
    }
}

