using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CheckNetworkPanel : MonoBehaviour
{
    public Button btnRefresh;

    private void Awake()
    {
        btnRefresh.onClick.AddListener(OnClickRefresh);
    }

    private void OnClickRefresh()
    {
        StartCoroutine(ConstrainsProperty.CheckInternetConnection((isConnected) => {
            if (isConnected)
            {
                gameObject.SetActive(false);
            }
        }));
    }
}
