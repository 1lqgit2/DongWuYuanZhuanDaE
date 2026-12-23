using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using MoreMountains.NiceVibrations;
using TMPro;

public class VibrateConfig : MonoBehaviour
{
    public Slider sliderIntensity;
    public Slider sliderSharpness;
    public Slider sliderTime;
    public TextMeshProUGUI textValueSlider;
    public TextMeshProUGUI textValueSharpness;
    public TextMeshProUGUI textValueTime;
    public Toggle toogleRumble;


    public void SliderIntensityChange()
    {
        textValueSlider.text = sliderIntensity.value.ToString();
    }

    public void SliderSharpnessChange()
    {
        textValueSharpness.text = sliderSharpness.value.ToString();
    }

    public void SliderTimeChange()
    {
        textValueTime.text = sliderTime.value.ToString();
    }


    public void Shake()
    {
        Debug.LogError("Here " + sliderIntensity.value + " || " + sliderSharpness.value);
        MMVibrationManager.TransientHaptic(sliderIntensity.value, sliderSharpness.value, toogleRumble.isOn);
    }

    public void ShakeOld()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // WebGL（抖音小游戏）平台没有 Handheld 类，交给 Vibrator 的平台判断处理
        Vibrator.Vibrate((long)sliderTime.value, .5f);
#else
        Handheld.Vibrate();
#endif
    }

    public void ShakeNative()
    {
        Vibrator.Vibrate((long)sliderTime.value,.5f);
    }
}
