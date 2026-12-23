using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PeopleManager : MonoBehaviour
{
    public PeopleDataScriptable peopleDatas;

    private void Start()
    {
        SpawnItem();
    }

    void SpawnItem()
    {
        for (int i = 0; i < peopleDatas.peopleDatas.Length; i++)
        {
            Vector3 newItemSpawnPos = RandomTransforms.Instance.GetPointRandom();
            GameObject newlySpawnItem = Instantiate(peopleDatas.peopleDatas[i].people, newItemSpawnPos, Quaternion.Euler(Random.Range(0, 180), Random.Range(0, 180), Random.Range(0, 180)));            
        }
    }
}
