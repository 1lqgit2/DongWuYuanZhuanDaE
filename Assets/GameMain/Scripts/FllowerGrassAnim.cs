using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//源码网站 开vpn全局模式打开 https://web3incubators.com/
//客服联系方式 https://web3incubators.com/kefu.html
public class FllowerGrassAnim : MonoBehaviour
{
    public MeshRenderer meshRenderer;
    public MeshRenderer[] meshRenderers;
    public Material[] materials;
    public bool isFllower;
    public bool isGrass;
    private void Start()
    {
        if (isFllower)
        {
            InitFllowerInGame(ZooRewardManager.instance.indexFllower);
        }      
        if (isGrass)
        {
            meshRenderer.material = materials[ZooRewardManager.instance.indexGrass];
        }
        
    }
    public void InitFllowerInGame(int index)
    {
        for(int i = 0; i < meshRenderers.Length; i++)
        {
            meshRenderers[i].material = materials[index];
        }
    }
}
