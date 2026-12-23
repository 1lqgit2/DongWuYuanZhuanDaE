using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class ZooManager : MonoBehaviour
{
    public GameObject[] animals;
    public GameObject[] groups;
    public GameObject animal_Vfx;
    public int maxItems;
    public float time;
    private void Awake()
    {    
      
        if (ConstrainsProperty.AnimalId == 1)
        {
            if (!ItemsRewardData.Instance.isReward)
            {
                SpawnAnimalNoDeley(ItemsRewardData.Instance.IndexAnimal);
            }
                         
        }
    }
    // 
    private void Start()
    {

        if (ConstrainsProperty.AnimalId == 1)
        {
            if (ItemsRewardData.Instance.isReward)
            {
                SpawnAnimalNoDeley(ItemsRewardData.Instance.IndexAnimal - 1);
                StartCoroutine(DelaySpawnNewAnimal());
            }
         
        }

        if (ConstrainsProperty.GroupId == 0)
        {
            StartCoroutine(DelaySpawnFirtAnimal());
            ConstrainsProperty.GroupId = 1;
            
        }
    
        
    }
  
    IEnumerator DelaySpawnFirtAnimal()
    {
       
            // SoundManager.Instance.PlayEffect(SoundList.sound_zoo_build_sfx);
                yield return new WaitForSecondsRealtime(0.2f);                             
                ItemsRewardData.Instance.totalItemsZoo = 1;
               // PanelRewardManager.instance.SetButtonZooOff(true);
                StartCoroutine(DelaySpawnAnimals(ItemsRewardData.Instance.IndexAnimal));
                ConstrainsProperty.AnimalId = 1;                              
              //  yield return new WaitForSecondsRealtime(1.5f);
              //  PanelRewardManager.instance.SetActiveOnBtnPlay(true);
                yield return new WaitForSecondsRealtime(5f);
                ConstrainsProperty.firtZoo = 1;              
           
            
        
    }
    IEnumerator DelaySpawnAnimals(int indexAnimas)
    {
        for (int i = 0; i <= indexAnimas; i++)
        {
            SoundManager.Instance.PlayEffect(SoundList.sound_zoo_build_sfx);
            yield return new WaitForSecondsRealtime(1f);
            Instantiate(animal_Vfx, animals[i].transform.position, Quaternion.identity);
            SoundManager.Instance.PlayEffect(SoundList.sound_sfx_match_items);                           
            animals[i].SetActive(true);
            PanelRewardManager.instance.GetAnimalCollect(1, PanelRewardManager.instance.firstPosAnimal.position);
        }
    }


    IEnumerator DelaySpawnNewAnimal()
    {       
        yield return new WaitForSecondsRealtime(1f);       
        if (ItemsRewardData.Instance.totalItemsZoo > 0)
        {
            Instantiate(animal_Vfx, animals[ItemsRewardData.Instance.IndexAnimal].transform.position, Quaternion.identity);
            SoundManager.Instance.PlayEffect(SoundList.sound_sfx_match_items);
            animals[ItemsRewardData.Instance.IndexAnimal].SetActive(true);
            PanelRewardManager.instance.GetAnimalCollect(1, PanelRewardManager.instance.firstPosAnimal.position);
        }
    }


  
    public void SpawnGroundNoDeley()
    {
        for (int i = 0; i < groups.Length; i++)
        {          
            groups[i].SetActive(true);           
        }
    }
    public void SpawnAnimalNoDeley(int b)
    {

        for (int i = 0; i <= b; i++)
        {          
            animals[i].SetActive(true);         
        }
    }
}
