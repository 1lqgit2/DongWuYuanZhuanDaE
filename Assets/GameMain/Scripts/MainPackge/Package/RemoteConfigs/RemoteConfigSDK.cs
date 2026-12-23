using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using TandTBrothers.Utils;

/// <summary>
/// 原 Firebase Remote Config 封装。Firebase 已移除（只保留抖音平台），
/// 现在不再联网拉取，直接用 RemoteConfig 类里声明的本地默认值，并在下一帧走完 EndLoad 流程。
/// </summary>
namespace SDKs.RemoteCfg
{
    public class RemoteConfigSDK : SingletonMono<RemoteConfig>
    {
        public delegate void LoadedHandler();
        public event LoadedHandler onLoaded;
        public static bool inited = false;
        protected bool loaded = false;
        public bool enableRemoteSync = true;
        public float timeOut = 5;

        public VersioningRemoteData Versioning = new VersioningRemoteData();
        public int ForceUpdate = 0;

        /// <summary>send event if endload,or invoke onloaded</summary>
        public virtual void EndLoad(bool isNew = false)
        {
            if (!loaded)
            {
                onLoaded?.Invoke();
            }
            loaded = true;
        }

        /// <summary>Init config default values</summary>
        public void InitRemoteConfig(bool isReady)
        {
            loaded = false;
            LoadRemoteConfig(isReady);
        }

        public bool IsLoaded()
        {
            return loaded;
        }

        public void Reset()
        {
            loaded = false;
        }

        public T GetValueByKey<T>(string key)
        {
            var item = typeof(RemoteConfig).GetField(key);
            return (T)(item != null ? item.GetValue(this) : default(T));
        }

        /// <summary>Parse all parameters</summary>
        public string ExportToString()
        {
            string str = "";
            var list = this.GetType().GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            foreach (var item in list)
            {
                if (item.FieldType == typeof(string) || item.FieldType == typeof(float) || item.FieldType == typeof(int) || item.FieldType == typeof(bool))
                {
                    string value = item.GetValue(this).ToString();
                    if (value.Length > 300)
                    {
                        str += item.Name + ": <color='#FF0000'>" + value.Substring(0, 300) + "...</color>\n";
                    }
                    else
                    {
                        str += item.Name + ": <color='#FF0000'>" + value + "</color>\n";
                    }
                }
            }
            return str;
        }

        /// <summary>GetAllField</summary>
        public List<System.Reflection.FieldInfo> GetAllField()
        {
            List<System.Reflection.FieldInfo> fieldInfos = new List<System.Reflection.FieldInfo>();
            System.Reflection.FieldInfo[] list = GetType().GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            foreach (System.Reflection.FieldInfo item in list)
            {
                if (item.FieldType == typeof(string) || item.FieldType == typeof(float) || item.FieldType == typeof(int) || item.FieldType == typeof(bool) || item.FieldType.GetTypeInfo().IsClass || item.FieldType == typeof(UnityEngine.Color))
                {
                    if (item.Name == "enableRemoteSync")
                    {
                        fieldInfos.Insert(0, item);
                    }
                    else
                    {
                        fieldInfos.Add(item);
                    }
                }
            }
            return fieldInfos;
        }

        /// <summary>不再联网拉取配置，下一帧直接用本地默认值结束加载</summary>
        private void LoadRemoteConfig(bool firebaseReady)
        {
            if (isActiveAndEnabled)
            {
                StartCoroutine(LoadNextFrame());
            }
            else
            {
                EndLoad();
            }
        }

        private IEnumerator LoadNextFrame()
        {
            yield return null;
            EndLoad();
        }
    }
}
