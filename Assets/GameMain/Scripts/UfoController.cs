using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using BitBenderGames;
public class UfoController : MonoBehaviour
{
    public static UfoController instance;
    public Transform[] pointMoveTransform;
    public GameObject ufo;
    public ParticleSystem windVfx;
    public Transform pointItems;
    public Animator animUfo;
    public Camera mainCamera;
    public bool isUfoStart;
    private void Awake()
    {
        instance = this;

    }
    // Start is called before the first frame update
    void Start()
    {
        GameManager.instance.isUfo = true;            
        SetActiveCamera(false);
    }

    public void UfoStart()
    {
        StartCoroutine(UfoInit());
    }
   
   IEnumerator UfoInit()
   {
      
        for (int i = 0; i < pointMoveTransform.Length; i++)
        {        
            if (i == pointMoveTransform.Length - 1)
            {
                windVfx.Stop();
                ufo.transform.DOMove(pointMoveTransform[i].position, 1.5f);
                SetActiveCamera(true);
                GameManager.instance.isUfo = false;
            }
            else
            {
             ufo.transform.DOMove(pointMoveTransform[i].position, 0.5f).OnComplete(() =>
             {
                    GameManager.instance.UfoItemsAction();
                    windVfx.Play();
                    SoundManager.Instance.PlayEffect(SoundList.sound_ufo_efect);

             });
            }
           
            yield return new WaitForSecondsRealtime(1.3f);
           
        }       
      
   }

    public void SetActiveCamera(bool isActive)
    {
        if (isActive)
        {
            mainCamera.GetComponent<MobileTouchCamera>().enabled = true;
            mainCamera.GetComponent<TouchInputController>().enabled = true;
        }
        else
        {
            mainCamera.GetComponent<MobileTouchCamera>().enabled = false;
            mainCamera.GetComponent<TouchInputController>().enabled = false;
        }
    }

}
