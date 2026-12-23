using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;
using UnityEngine.UI;

public class ItemsGameMenu : MonoBehaviour
{
    public static ItemsGameMenu Instance;
    public TextMeshProUGUI textHeart;
    public TextMeshProUGUI textCoins;
    bool isCoinAnim = false;
    private string  _full = "已满";
    [SerializeField] LifeAddCounter lifeAddCounter;
    [SerializeField] TimeCountInfinity timeCountInfinity;
    [SerializeField] Image heart_Icon;
    public Sprite imageHeart;
    public Sprite imageHeartInfinity;
    public GetItemObject getRefillHeart;
    public Transform firstPosRefillHeart;
    public ParticleSystem refillHeart_Vfx;
    [Header("ACTIVE INFINITY HEATH IAP")]
    public GetItemObject setInfinityHeathIap;
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        SetShowCoin();
        if (ConstrainsProperty.LiveInfinityStatus == 1)
        {
            GetInfinityHeathIap();
            PanelRewardManager.instance.GetItemIap();
            ConstrainsProperty.LiveInfinityStatus = 0;
        }
    }
    private void OnEnable()
    {
        ActiveLivesInfinity();
     
    }

    private void Update()
    {
        SetShowCoin();
    }

    public void ActiveLivesInfinity()
    {
        if (ConstrainsProperty.TimeInfinity == 1)
        {
            heart_Icon.sprite = imageHeartInfinity;
            textHeart.gameObject.SetActive(false);
            lifeAddCounter.gameObject.SetActive(false);
            timeCountInfinity.gameObject.SetActive(true);
        }
        else
        {
            heart_Icon.sprite = imageHeart;
            textHeart.gameObject.SetActive(true);
            lifeAddCounter.gameObject.SetActive(true);
            timeCountInfinity.gameObject.SetActive(false);
        }
    }

    public void Hide()
    {
        this.gameObject.SetActive(false);
    }

    public void Show()
    {
        this.gameObject.SetActive(true);
    }

    public void SetShowGems()
    {
      //  textGems.text = Utility.ChangeThousandsSeparator(GemsManager.Instance.Gems);
       
    }

    public void SetGems(int value)
    {
        StartCoroutine(SetGemShow(value));
    }

    IEnumerator SetGemShow(int coinValue)
    {
        int count = GemsManager.Instance.Gems - coinValue;
        float time = 0.5f;

        DOTween.To(() => count, x => count = x, GemsManager.Instance.Gems, time).SetEase(Ease.Linear);

        while (time > 0)
        {
            time -= Time.deltaTime;
           // textGems.text = Utility.ChangeThousandsSeparator(count);
            yield return null;
        }

      //  textGems.text = Utility.ChangeThousandsSeparator(GemsManager.Instance.Gems).ToString();
    }


    public void SetShowCoin()
    {
        textCoins.text = game.main.Utility.ChangeThousandsSeparator(CoinManager.Instance.Coins);
    }

    public void SetCoin(int value)
    {
        StartCoroutine(SetCoinCo(value));
    }

    IEnumerator SetCoinCo(int coinValue)
    {
        int count = CoinManager.Instance.Coins - coinValue;
        float time = 0.5f;

        DOTween.To(() => count, x => count = x, CoinManager.Instance.Coins, time).SetEase(Ease.Linear);

        while (time > 0)
        {
            time -= Time.deltaTime;
            textCoins.text = game.main.Utility.ChangeThousandsSeparator(count);
            yield return null;
        }

        textCoins.text = game.main.Utility.ChangeThousandsSeparator(CoinManager.Instance.Coins).ToString();
    }

  
    public void SetSmallSize()
    {
        GetComponent<CanvasGroup>().DOKill();
        GetComponent<CanvasGroup>().DOFade(0.5f, 0.25f).SetEase(Ease.OutCubic);

        transform.DOKill();
        transform.DOScale(0.9f, 0.25f).SetEase(Ease.OutCubic);
    }

    public void SetLargeSize()
    {
        GetComponent<CanvasGroup>().DOKill();
        GetComponent<CanvasGroup>().DOFade(1f, 0.25f).SetEase(Ease.OutCubic);

        transform.DOKill();
        transform.DOScale(1f, 0.2f).SetEase(Ease.InOutCubic);
    }

    public void SetCurrentLifes()
    {
        InitScript.Instance.AddLife(1);
        textHeart.text = InitScript.Lifes.ToString();
    }

    public void GetBuyRefillHeart()
    {
        refillHeart_Vfx.Play();
        GetRefillHeart(1, firstPosRefillHeart.position);
    }

    public void GetRefillHeart(int value, Vector2 firstPos)
    {
        getRefillHeart.GetItem(value, firstPos);
    }
    public void GetInfinityHeathIap()
    {
        refillHeart_Vfx.Play();
        GetRefillHeartIap(1, firstPosRefillHeart.position);
    }

    public void GetRefillHeartIap(int value, Vector2 firstPos)
    {
        setInfinityHeathIap.GetItem(value, firstPos);
    }
}

