using UnityEditor;
using UnityEngine;

/// <summary>
/// WebGL 打包环境自检：
/// 抖音小游戏走 WebGL 1.0（Graphics API 仅 OpenGLES2），而 Linear 色彩空间只支持 WebGL 2.0，
/// 二者同时开启会在打包时报：
///   Error building Player: Incompatible color space with graphics API
/// 这里在编辑器加载 / 重新编译后自动把 Color Space 校正为 Gamma，并同步写回 ProjectSettings。
/// 如需恢复 Linear，请先在 Player Settings → WebGL → Graphics APIs 切到 OpenGLES3(WebGL2.0)，
/// 或者直接删掉本文件。
/// </summary>
[InitializeOnLoad]
public static class WebGLColorSpaceFix
{
    static WebGLColorSpaceFix()
    {
        EditorApplication.delayCall += EnsureGammaColorSpace;
    }

    private static void EnsureGammaColorSpace()
    {
        if (PlayerSettings.colorSpace == ColorSpace.Gamma)
        {
            return;
        }

        ColorSpace old = PlayerSettings.colorSpace;
        PlayerSettings.colorSpace = ColorSpace.Gamma;
        AssetDatabase.SaveAssets();
        Debug.Log($"[打包] WebGL 1.0 不支持 {old} 色彩空间，已自动切换为 Gamma（修复 Incompatible color space with graphics API）");
    }
}
