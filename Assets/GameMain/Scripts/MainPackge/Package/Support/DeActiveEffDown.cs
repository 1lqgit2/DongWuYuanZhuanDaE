using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeActiveEffDown : MonoBehaviour
{
    private ParticleSystem particleSystem;
    public AudioSource audioSource;
    private void Awake()
    {
        particleSystem = GetComponent<ParticleSystem>();
    }

    public void PlayEff()
    {
        gameObject.SetActive(true);
        particleSystem.Play();
        StartCoroutine(StartCheckEndEff());
        //if (audioSource != null && ConstrainsProperty.IsSoundOn())
        //{
        //    audioSource.Play();
        //}
    }

    IEnumerator StartCheckEndEff()
    {
        while (particleSystem.isPlaying)
        {
            yield return null;
        }
        //Destroy(gameObject); 
        gameObject.SetActive(false);
    }
}
