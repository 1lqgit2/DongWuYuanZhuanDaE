using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class BuildingZoo : MonoBehaviour
{
    public Vector3 Destination;
    public float Duration;
    // Start is called before the first frame update
    void Start()
    {
        if(ConstrainsProperty.GroupId == 1)
        {
            Duration = 0.5f;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.DOScale(Destination, Duration);
    }
}
