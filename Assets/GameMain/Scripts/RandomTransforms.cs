using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TandTBrothers.Utils;
public class RandomTransforms : SingletonMono<RandomTransforms>
{
    public List<GameObject> points;
    public Vector3 GetPointRandom()
    {
        //Debug.LogError("aaaa " + debugPoints.Count);
        return points[Random.Range(0, points.Count)].transform.position;
    }

    private List<Vector3> selectedPositions = new List<Vector3>();

    public Vector3 GetRandomPosition()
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
