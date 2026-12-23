using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;
public class HomeUfoManager : MonoBehaviour
{
    public Transform pointEndItems;
    public static HomeUfoManager instance;
    public Transform[] pointMoveTransform;
    public GameObject ufo;
    public ParticleSystem windVfx;
  
    // Start is called before the first frame update
    void Start()
    {
        UfoInitStart(false);
    }
 
    IEnumerator DelayUfoAction()
    {
        switch (ConstrainsProperty.MissionZooIndex)
        {
            case 1: // Suggest Items

                for (int i = 0; i < ZooRewardManager.instance.listAnimals_01.Count; i++)
                {
                    if (ZooRewardManager.instance.listAnimals_01[i].activeInHierarchy)
                    {
                        ZooRewardManager.instance.listAnimals_01[i].GetComponent<AnimalZooController>().StopMove();
                        SoundManager.Instance.PlayEffect(SoundList.sound_ufo_efect);
                        ZooRewardManager.instance.listAnimals_01[i].transform.DOMove(pointEndItems.position, 0.3f).OnComplete(() =>
                        {
                            ZooRewardManager.instance.listAnimals_01[i].SetActive(false);
                            ZooRewardManager.instance.CheckListAnimals();
                        });
                    }
                    yield return new WaitForSecondsRealtime(0.3f);
                    if (ZooRewardManager.instance.isListEnd)
                    {
                        UfoInitStart(true);
                        break;
                    }

                }
                break;
            case 2: // Return Items

                for (int i = 0; i < ZooRewardManager.instance.listAnimals_02.Count; i++)
                {
                    if (ZooRewardManager.instance.listAnimals_02[i].activeInHierarchy)
                    {
                        ZooRewardManager.instance.listAnimals_02[i].GetComponent<AnimalZooController>().StopMove();
                        SoundManager.Instance.PlayEffect(SoundList.sound_ufo_efect);
                        ZooRewardManager.instance.listAnimals_02[i].transform.DOMove(pointEndItems.position, 0.3f).OnComplete(() =>
                        {
                            ZooRewardManager.instance.listAnimals_02[i].SetActive(false);
                            ZooRewardManager.instance.CheckListAnimals();
                        });
                    }
                    yield return new WaitForSecondsRealtime(0.3f);
                    if (ZooRewardManager.instance.isListEnd)
                    {
                        UfoInitStart(true);
                        break;
                    }

                }
                break;
            case 3: // Ufo

                for (int i = 0; i < ZooRewardManager.instance.listAnimals_03.Count; i++)
                {
                    if (ZooRewardManager.instance.listAnimals_03[i].activeInHierarchy)
                    {
                        ZooRewardManager.instance.listAnimals_03[i].GetComponent<AnimalZooController>().StopMove();
                        SoundManager.Instance.PlayEffect(SoundList.sound_ufo_efect);
                        ZooRewardManager.instance.listAnimals_03[i].transform.DOMove(pointEndItems.position, 0.3f).OnComplete(() =>
                        {
                            ZooRewardManager.instance.listAnimals_03[i].SetActive(false);
                            ZooRewardManager.instance.CheckListAnimals();
                        });
                    }
                    yield return new WaitForSecondsRealtime(0.3f);
                    if (ZooRewardManager.instance.isListEnd)
                    {
                        UfoInitStart(true);
                        break;
                    }

                }
                break; ;
            case 4: // Heath Infinity

                for (int i = 0; i < ZooRewardManager.instance.listAnimals_04.Count; i++)
                {
                    if (ZooRewardManager.instance.listAnimals_04[i].activeInHierarchy)
                    {
                        ZooRewardManager.instance.listAnimals_04[i].GetComponent<AnimalZooController>().StopMove();
                        SoundManager.Instance.PlayEffect(SoundList.sound_ufo_efect);
                        ZooRewardManager.instance.listAnimals_04[i].transform.DOMove(pointEndItems.position, 0.3f).OnComplete(() =>
                        {
                            ZooRewardManager.instance.listAnimals_04[i].SetActive(false);
                            ZooRewardManager.instance.CheckListAnimals();
                        });
                    }
                    yield return new WaitForSecondsRealtime(0.3f);
                    if (ZooRewardManager.instance.isListEnd)
                    {
                        UfoInitStart(true);
                        break;
                    }

                }
                break;
            case 5: // Heath Infinity

                for (int i = 0; i < ZooRewardManager.instance.listAnimals_05.Count; i++)
                {
                    if (ZooRewardManager.instance.listAnimals_05[i].activeInHierarchy)
                    {
                        ZooRewardManager.instance.listAnimals_05[i].GetComponent<AnimalZooController>().StopMove();
                        SoundManager.Instance.PlayEffect(SoundList.sound_ufo_efect);
                        ZooRewardManager.instance.listAnimals_05[i].transform.DOMove(pointEndItems.position, 0.3f).OnComplete(() =>
                        {
                            ZooRewardManager.instance.listAnimals_05[i].SetActive(false);
                            ZooRewardManager.instance.CheckListAnimals();
                        });
                    }
                    yield return new WaitForSecondsRealtime(0.3f);
                    if (ZooRewardManager.instance.isListEnd)
                    {
                        UfoInitStart(true);
                        break;
                    }

                }
                break;
            default:
                break;
        }
    }

    public void UfoInitStart(bool isEnd)
    {
        if (!isEnd)
        {       
            ufo.transform.DOMove(pointMoveTransform[0].position, 1.5f).OnComplete(() =>
            {              
                windVfx.Play();
                StartCoroutine(DelayUfoAction());
            });
        }
        if(isEnd)
        {
            windVfx.Stop();
            PanelRewardManager.instance.GetIconGift(1, PanelRewardManager.instance.firstPosIconGift.position);
            ufo.transform.DOMove(pointMoveTransform[1].position, 1f).OnComplete(() =>
            {
                windVfx.Play();
            });
        }
    }

   
}
