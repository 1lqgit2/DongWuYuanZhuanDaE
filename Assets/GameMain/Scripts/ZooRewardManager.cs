using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
public class ZooRewardManager : MonoBehaviour
{
    public static ZooRewardManager instance;
    public GameObject[] zoo_Mission;
    public List<GameObject> listAnimals_01;
    public List<GameObject> listAnimals_02;
    public List<GameObject> listAnimals_03;
    public List<GameObject> listAnimals_04;
    public List<GameObject> listAnimals_05;
    public bool isListEnd = false;
    public GameObject ufoStart;
    [Header("HOME BACKGROUND")]
    public int indexFllower;
    public int indexGrass;
    public List<GameObject> listDogs;
    public GameObject boyFarmer;
    private int idActive;
    private void Awake()
    {       
        instance = this;
        indexFllower = Random.Range(0, 2);
        indexGrass = Random.Range(0, 2);
        for (int i = 0; i < zoo_Mission.Length; i++)
        {
            zoo_Mission[ConstrainsProperty.MissionZooIndex].SetActive(true);
        }
        InitCharacter();
    }

    public void SetNewMissionZoo()
    {    
        PanelRewardManager.instance.SetNewTitleImage();
        ConstrainsProperty.BuildZooIndex = 0;
        ufoStart.SetActive(true);
    }

    public void SetFirtMissionZoo()
    {
        StartCoroutine(DelayShowFirtMission());
    }

    IEnumerator DelayShowFirtMission()
    {
        yield return new WaitForSecondsRealtime(1f);
     
     
    }
    public void BuildZooMission()
    {
        SoundManager.Instance.PlayEffect(SoundList.main_button);
        Vibrator.Vibrate(DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnADR, DataGameManager.Instance.dataVibrateScriptable.vibrateTimeBtnIOS);      
        zoo_Mission[ConstrainsProperty.MissionZooIndex].SetActive(true);    
    }
 

    public void DisenableZooOld()
    {
        zoo_Mission[ConstrainsProperty.MissionZooIndex - 1].SetActive(false);
    }
    private bool AreAllElementsInactive(List<GameObject> gameObjects)
    {
        foreach (GameObject obj in gameObjects)
        {
            if (obj.activeInHierarchy)
            {
                return false; 
            }
        }
        return true;
    }

    public void CheckListAnimals()
    {
        switch (ConstrainsProperty.MissionZooIndex)
        {
            case 1:

                bool allInactive_01 = AreAllElementsInactive(listAnimals_01);

                if (allInactive_01)
                {
                    isListEnd = true; // all gameobject no active
                }
                else
                {
                    isListEnd = false;
                }
                break;
            case 2:

                bool allInactive_02 = AreAllElementsInactive(listAnimals_02);

                if (allInactive_02)
                {
                    isListEnd = true; // all gameobject no active
                }
                else
                {
                    isListEnd = false;
                }
                break;
            case 3:

                bool allInactive_03 = AreAllElementsInactive(listAnimals_03);

                if (allInactive_03)
                {
                    isListEnd = true; // all gameobject no active
                }
                else
                {
                    isListEnd = false;
                }
                break; ;
            case 4:

                bool allInactive_04 = AreAllElementsInactive(listAnimals_04);

                if (allInactive_04)
                {
                    isListEnd = true; // all gameobject no active
                }
                else
                {
                    isListEnd = false;
                }
                break;
            case 5:

                bool allInactive_05 = AreAllElementsInactive(listAnimals_05);

                if (allInactive_05)
                {
                    isListEnd = true; // all gameobject no active
                }
                else
                {
                    isListEnd = false;
                }
                break;
            default:
                break;
        }




    }

    public void InitCharacter()
    {
        if(ConstrainsProperty.IdBoyDog == 0)
        {
            boyFarmer.SetActive(true);
            listDogs[Random.Range(0, 5)].SetActive(true);
            ConstrainsProperty.IdBoyDog = 1;
        }
        else
        {
            idActive = Random.Range(0, 8);
            RandomEnableCharacter(idActive);
        }
    }

    public void RandomEnableCharacter(int indexValue)
    {
        switch (indexValue)
        {
            case 1: // Suggest Items
                boyFarmer.SetActive(true);
                listDogs[Random.Range(0, 5)].SetActive(true);
                break;       
            case 2: // Return Items
                boyFarmer.SetActive(true);
                listDogs[Random.Range(0, 5)].SetActive(true);
                break;
            case 3: // Ufo
                boyFarmer.SetActive(true);
                listDogs[Random.Range(0, 5)].SetActive(true);
                break;;
            case 4: // Heath Infinity
                boyFarmer.SetActive(true);
                listDogs[Random.Range(0, 5)].SetActive(true);
                break;
            case 5: // Heath Infinity
                boyFarmer.SetActive(true);
                listDogs[Random.Range(0, 5)].SetActive(true);
                break;
            default:
                break;
        }
    }

}
