using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ShineMovement : MonoBehaviour
{
    public Transform startPos;
    public Transform endPos;
    public float speed;
    public float timeBetweenEachShine;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        gameObject.transform.Translate(Vector3.right * speed * Time.unscaledDeltaTime);
        if (gameObject.transform.position.x > endPos.position.x)
        {
            StartCoroutine("DelayShining");
        }
    }

    IEnumerator DelayShining()
    {
        yield return new WaitForSecondsRealtime(timeBetweenEachShine);
        gameObject.transform.position = startPos.position ;
    }
}
