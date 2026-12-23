using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//源码网站 开vpn全局模式打开 https://web3incubators.com/
//客服联系方式 https://web3incubators.com/kefu.html
public class WinPlayEffect : MonoBehaviour
{
    public static WinPlayEffect instance;
    public ParticleSystem winVfx;


    private void Awake()
    {
        instance = this;
    }
   
    public void PlayWinEffect()
    {
        SoundManager.Instance.PlayEffect(SoundList.sound_sfx_level_win);
        winVfx.Play();
    }
}
