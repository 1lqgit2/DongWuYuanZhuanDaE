
using Inn.Framework.Helper;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace SDKs.RemoteCfg {
    public static class RemoteConfigUtils {
        //public static Json//layerPrefs Datas = new Json//layerPrefs(Application.persistentDataPath + "/RemoteDatas.json");
        public static bool isSetDefaultRemoteValues {
            //return //PlayerPrefs.GetInt("isSetDefaultRemoteValues" , 0) == 1;
            //   get => CoreData.instance.globalData.IsSetDefaultRemoteValues;
            get => PlayerPrefs.GetInt("isSetDefaultRemoteValues" , 0) == 1;
            //layerPrefs.SetInt("isSetDefaultRemoteValues" , value ? 1 : 0);
            // set => CoreData.instance.globalData.IsSetDefaultRemoteValues = value;
            set => PlayerPrefs.SetInt("isSetDefaultRemoteValues" , value ? 1 : 0);
        }


        /// <summary>
        /// GetFloatArray
        /// </summary>
        /// <param name="value"></param>
        /// <param name="separator"></param>
        /// <param name="def"></param>
        /// <returns></returns>
        public static float[] GetFloatArray(string value , char separator = ',' , float[] def = null) {
            try {
                string[] str = value.Split(separator);
                float[] result = new float[str.Length];
                for (int i = 0; i < str.Length; i++) {
                    result[i] = float.Parse(str[i]);
                }
                return result;
            } catch (Exception ex) {
                DebugHelper.Debug("ex: " + ex.ToString());
                return def;
            }
        }
        /// <summary>
        /// Slow function - Run one time,GetStringArray
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string[] GetStringArray(string value) {
            Dictionary<string , System.Object> jsonDict = (Dictionary<string , System.Object>) Json.Deserialize(value);
            string[] result = new string[jsonDict.Count];
            int i = 0;
            foreach (KeyValuePair<string , System.Object> data in jsonDict) {
                result[i] = data.Value.ToString();
                i++;
            }
            return result;
        }

        public static object CastToClass(Type type , string json) {
            object result = JsonUtility.FromJson(json , type);
            IDictionary<string , object> dict = Json.Deserialize(json) as IDictionary<string , object>;
            var list = result.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance);
            foreach (var item in list) {
                try {
                    if (item.FieldType == typeof(string)) {
                        item.SetValue(result , dict[item.Name].ToString());
                    } else if (item.FieldType == typeof(float)) {
                        item.SetValue(result , (float) Convert.ToDouble(dict[item.Name]));
                    } else if (item.FieldType == typeof(int)) {
                        item.SetValue(result , Convert.ToInt32(dict[item.Name]));
                    } else if (item.FieldType == typeof(bool)) {
                        item.SetValue(result , (bool) Convert.ToBoolean(dict[item.Name]));
                        //} else if (item.FieldType == typeof(UnityEngine.Color)) {
                        //    if (!String.IsNullOrEmpty(dict[item.Name].ToString())) {
                        //        Color colors = dict[item.Name].ToString().ToColor();
                        //        item.SetValue(result , colors);
                        //    }

                    } else if (item.FieldType.IsGenericList()) {
                        // item.SetValue(type , RemoteConfigUtils.ParseToList(item.FieldType , dict[item.Name].ToString()));
                        // NO NEed PÁe
                    } else if (item.FieldType.GetTypeInfo().IsClass) {
                        if (!String.IsNullOrEmpty(dict[item.Name].ToString()))
                            item.SetValue(type , RemoteConfigUtils.CastToClass(item.FieldType , dict[item.Name].ToString()));
                    }
                } catch (Exception ex) {
                    DebugHelper.Warning("RemoteConfig dont have Key " + item.Name + " on " + type + " \n " + ex.ToString());
                }
            }
            return result;
        }
        public static T GetObject<T>() where T : new() {
            return new T();
        }
        public static object ParseToList(Type type , string json) {
            object result = JsonUtility.FromJson(json , type);
            return result;
        }

        public static bool IsGenericList(this Type oType) {
            return (oType.IsGenericType && (oType.GetGenericTypeDefinition() == typeof(List<>)));
        }

    }
}


