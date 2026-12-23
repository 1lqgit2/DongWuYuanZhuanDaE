using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeartData : MonoBehaviour
{
    public static HeartData Instance;
    [SerializeField] private int heart;


    private void Awake()
    {
        if (Instance)
        {
            DestroyImmediate(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }



    // Start is called before the first frame update
    void Start()
    {
        heart = PlayerPrefs.GetInt("HEARTS", heart);
    }

    public int Hearts
    {
        get { return heart; }
        set { heart = value; }
    }


    public void RemoveHearts()
    {
        heart--;
        PlayerPrefs.SetInt("HEARTS", heart);
    }

    public void AddHearts(int heartIndex)
    {
        heart += heartIndex;
        PlayerPrefs.SetInt("HEARTS", heart);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
