using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlinkTitleBar : MonoBehaviour
{
    public static BlinkTitleBar instance;
    public MeshRenderer[] titleBarMesh;
    public SkinnedMeshRenderer[] springMesh;
    public Animator[] punchs;
    public Color currentColor = Color.white;
    public Color alertColor = Color.red;
    public Color tripleColor = Color.green;
    public Color pushColor = Color.blue;
    [Range(0, 10)]
    public float speed = 1;
    public bool isBlink;

    private void Awake()
    {
        instance = this;
        SetUpSpringMesh();
    }

    // Update is called once per frame
    void Update()
    {
        if (isBlink)
        {
            titleBarMesh[6].material.color = Color.Lerp(currentColor, alertColor, Mathf.PingPong(Time.time * speed, 1));
        }
    }
    public void TitleCurrentBlink(int indexTitleBar)
    {
        StartCoroutine(CurrentBlinkTitleBar(indexTitleBar));
    }
    IEnumerator CurrentBlinkTitleBar(int i)
    {
        yield return new WaitForSeconds(0.7f);
        titleBarMesh[i].material.color = tripleColor;
        yield return new WaitForSeconds(0.3f);
        titleBarMesh[i].material.color = currentColor;
    }
    public void TitleToturialBlink(int index)
    {
        StartCoroutine(CurrentBlinkTitleBar(index));
    }


    public void SetCurrentColor()
    {
        isBlink = false;
        titleBarMesh[6].material.color = currentColor;
    }

    public void BlinkPushItems(int indexItems)
    {
        
        StartCoroutine(CurrentBlinkPush(indexItems));
    }
    IEnumerator CurrentBlinkPush(int p)
    {
        titleBarMesh[p].material.color = pushColor;
        springMesh[p].gameObject.SetActive(true);
        punchs[p].GetComponent<Animator>().SetTrigger("Push");
        SoundManager.Instance.PlayEffect(SoundList.button_return_item);
        yield return new WaitForSeconds(1.5f);
        titleBarMesh[p].material.color = currentColor;
        springMesh[p].gameObject.SetActive(false);
    }
    public void SetUpSpringMesh()
    {
        for(int i = 0; i < springMesh.Length; i++)
        {
            springMesh[i].gameObject.SetActive(false);
        }
    }

    public void ClearTitleBarAction(int indexPunch)
    {
        StartCoroutine(ClearBarBlinkPush(indexPunch));
    }
    IEnumerator ClearBarBlinkPush(int b)
    {
        titleBarMesh[b].material.color = pushColor;
        springMesh[b].gameObject.SetActive(true);
        punchs[b].GetComponent<Animator>().SetTrigger("Push");
        SoundManager.Instance.PlayEffect(SoundList.button_return_item);
        yield return new WaitForSeconds(0.3f);
        titleBarMesh[b].material.color = currentColor;
        springMesh[b].gameObject.SetActive(false);
    }



}
