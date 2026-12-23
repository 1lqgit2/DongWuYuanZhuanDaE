using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TandTBrothers.Utils;

//源码网站 开vpn全局模式打开 https://web3incubators.com/
//客服联系方式 https://web3incubators.com/kefu.html
public class RandomPointOnMesh : SingletonMono<RandomPointOnMesh>
{
    public List<GameObject> points;   
    public Vector3 GetPointSpawned()
    {
        //Debug.LogError("aaaa " + debugPoints.Count);
        return points[Random.Range(0, points.Count)].transform.position;
    }


    private List<Vector3> selectedPositions = new List<Vector3>();

    public Vector3 GetRandomPosition() // no repat
    {

        int randomIndex = Random.Range(0, points.Count);
        GameObject randomObject = points[randomIndex];

        // Check if the position has been selected before
        Vector3 randomPosition = randomObject.transform.position;
        while (selectedPositions.Contains(randomPosition))
        {
            randomIndex = Random.Range(0, points.Count);
            randomObject = points[randomIndex];
            randomPosition = randomObject.transform.position;
        }
        return randomPosition;
    }

}