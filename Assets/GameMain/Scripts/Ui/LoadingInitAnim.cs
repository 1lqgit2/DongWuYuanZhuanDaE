using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class LoadingInitAnim : MonoBehaviour
{
    [SerializeField] private Vector2 rectLeftPos;
    [SerializeField] GameObject left;
    [SerializeField] private Vector2 rectRightPos;
    [SerializeField] GameObject right;


    // Start is called before the first frame update
    void Start()
    {
        left.GetComponent<RectTransform>().DOAnchorPos(new Vector2(rectLeftPos.x, rectLeftPos.y), 15f);
        right.GetComponent<RectTransform>().DOAnchorPos(new Vector2(rectRightPos.x, rectRightPos.y), 15f);
    }

    public void OnEnable()
    {
        
    }
}
