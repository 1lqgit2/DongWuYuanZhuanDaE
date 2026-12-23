using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Invisiable : MonoBehaviour
{
    private MeshRenderer _meshRenderer;
    private void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        _meshRenderer.enabled = false;
    }

}
