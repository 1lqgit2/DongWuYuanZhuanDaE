using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    public DataLevelScriptable currentDataLevel;
    public DataItemsScriptable dataItemsScriptable;
    public DataItemsGiftScriptable giftItemsScriptable;
    public TimeDataScriptable timeInLevel;
    public ItemsGeneralScriptable generalItems;
    public InitLevelScriptable initLevelData;
    public PropsInLevelDataScriptable propsData;
    public CurrentPropsScriptable currentPropsInLevel;
    public List<ItemsRequireInGame> dataItemsRequire;   
    private void Awake()
    {
        instance = this;
        for (int i = 0; i < currentDataLevel.itemsRequireInGames.Length; i++)
        {
            dataItemsRequire.Add(currentDataLevel.itemsRequireInGames[i]);
        }
    }

    private void Start()
    {
        SpawnItem();
        InitLevelData();
        if (currentDataLevel.isColectItems)
        {
            SpawnItemsCollect();
        }
        if (currentDataLevel.isProps)
        {
            SpawnProps();
        }


    }

    void SpawnItem()
    {
        for (int i = 0; i < currentDataLevel.itemsInGames.Length; i++)
        {
            for (int j = 0; j < currentDataLevel.itemsInGames[i].number; j++)
            {
                Vector3 newItemSpawnPos = RandomPointOnMesh.Instance.GetPointSpawned();
                GameObject newlySpawnItem = Instantiate(dataItemsScriptable.items[currentDataLevel.itemsInGames[i].id].itemGameObjects, newItemSpawnPos, Quaternion.Euler(Random.Range(0, 180), Random.Range(0, 180), Random.Range(0, 180)));
                newlySpawnItem.GetComponent<ItemId>().id = currentDataLevel.itemsInGames[i].id;
                GameManager.instance.itemsInCurrentLevel.Add(newlySpawnItem);
                
            }
        }     
    }

    void SpawnProps()
    {
        for (int i = 0; i < currentPropsInLevel.propInLevel.Length; i++)
        {
            for (int j = 0; j < currentPropsInLevel.propInLevel[i].number; j++)
            {
                Vector3 newPropsSpawnPos = RandomTransforms.Instance.GetRandomPosition();
                GameObject newlySpawnProps = Instantiate(propsData.props[currentPropsInLevel.propInLevel[i].id].propsGameObjects, newPropsSpawnPos, Quaternion.Euler(Random.Range(0, 180), Random.Range(0, 180), Random.Range(0, 180)));
                newlySpawnProps.GetComponent<ItemId>().id = (currentPropsInLevel.propInLevel[i].id + 500);
               // GameManager.instance.itemsInCurrentLevel.Add(newlySpawnProps);

            }
        }
    }

    void SpawnItemsCollect()
    {
        int totalCollectItems = Random.Range(3, 5);
        for (int i = 0; i < totalCollectItems; i++)
        {
            Vector3 newItemGiftPos = RandomTransforms.Instance.GetRandomPosition();
            GameObject newlyGiftItems = Instantiate(giftItemsScriptable.itemsForGifts[ItemsRewardData.Instance.IdGiftItems].itemsGameObjects, newItemGiftPos, Quaternion.Euler(Random.Range(0, 180), Random.Range(0, 180), Random.Range(0, 180)));
            newlyGiftItems.GetComponent<ItemId>().id = giftItemsScriptable.itemsForGifts[ItemsRewardData.Instance.IdGiftItems].id;
         
        }
    }



    public void ResetDataLevel()
    {
        for (int i = 0; i < currentDataLevel.itemsRequireInGames.Length; i++)
        {
            currentDataLevel.itemsRequireInGames[i].numberRequire = initLevelData.itemsInitLevel[i].numberRequire;
        }
    }

    public void InitLevelData()
    {
        for(int i= 0; i< currentDataLevel.itemsRequireInGames.Length; i++)
        {
            initLevelData.itemsInitLevel[i].numberRequire = currentDataLevel.itemsRequireInGames[i].numberRequire;
        }
    }

    void OnApplicationQuit()
    {
        ResetDataLevel();
    }

}
