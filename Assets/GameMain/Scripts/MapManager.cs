using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapManager : MonoBehaviour
{
    public static MapManager instance;
    public MapScriptable mapScriptable;
    public DataMapItemsScriptable itemsScriptable;
    public int idFllower;
   
    // Start is called before the first frame update
    private void Awake()
    {
        idFllower = Random.Range(0, 5);
        SpawnRandomMap();
    }
    public void SpawnRandomMap()
    {
        for (int i = 0; i < mapScriptable.itemsInMaps.Length; i++)
        {
            for (int j = 0; j < mapScriptable.itemsInMaps[i].numerCount; j++)
            {
                if(mapScriptable.itemsInMaps[i].idType == 1)
                {
                    Vector3 newItemTreeSpawnPos = RandomPointOnMesh.Instance.GetRandomPosition();
                    GameObject newlySpawnTreeItem = Instantiate(itemsScriptable.itemsObjects[mapScriptable.itemsInMaps[i].id].itemGameObjects, newItemTreeSpawnPos, Quaternion.Euler(Random.Range(-90, -90), Random.Range(0, 0), Random.Range(0, 0)));
                }                
                else
                {
                    Vector3 newItemSpawnPos = RandomPointOnMesh.Instance.GetRandomPosition();
                    GameObject newlySpawnItem = Instantiate(itemsScriptable.itemsObjects[mapScriptable.itemsInMaps[i].id].itemGameObjects, newItemSpawnPos, Quaternion.Euler(Random.Range(0, 0), Random.Range(0, 0), Random.Range(0, 0)));
                    if(mapScriptable.itemsInMaps[i].idType == 0)
                    {
                        newlySpawnItem.GetComponent<FllowerGrassAnim>().InitFllowerInGame(idFllower);
                    }
                }
                
                
            }
        }
    }

    
}
