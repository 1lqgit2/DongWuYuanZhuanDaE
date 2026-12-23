using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayPanel : MonoBehaviour
{
    public Button btnPlay;
    public TextMeshProUGUI textBestScore;
    public TMP_InputField inputName;

    private void Awake()
    {
        SetUpData();
    }

    private void SetUpData()
    {
        if (Data.BestScore == 0)
        {
            textBestScore.text = "";
        }
        else
        {
            textBestScore.text = "最高分 " + Data.BestScore.ToString();
        }
        inputName.onEndEdit.AddListener(CheckInputField);
        inputName.text = Data.NickName;
        btnPlay.onClick.AddListener(OnBtnPlay);
    }

    public void OnBtnPlay()
    {
        //LevelLoader.Instance.LoadGame();
    }

    private void CheckInputField(string value)
    {
        Debug.LogError("Check");
        if (!string.IsNullOrEmpty(value))
        {
            Data.NickName = value;
        }
        inputName.text = Data.NickName;
    }
}
