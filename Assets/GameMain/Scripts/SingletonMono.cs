using System;
using UnityEngine;

namespace TandTBrothers.Utils
{

//源码网站 开vpn全局模式打开 https://web3incubators.com/
//客服联系方式 https://web3incubators.com/kefu.html
    //========================================================
    // class BaseSingleton StrongD Add 2016-02-19
    //========================================================
    // - for making singleton object
    // - usage
    //		+ declare class(derived )	
    //			public class OnlyOne : BaseSingleton< OnlyOne >
    //		+ client
    //			OnlyOne.Instance.[method]
    //========================================================
    public abstract class Singleton<T> where T : new()
    {
        private static T singleton;
        public static T Instance
        {
            get
            {
                if (singleton == null)
                {
                    singleton = new T();
                }
                return singleton;
            }
        }
        public static T instance
        {
            get
            {
                if (singleton == null)
                {
                    singleton = new T();
                }
                return singleton;
            }
        }
    }

    //========================================================
    // class BaseSingleton StrongD Add 2016-02-19
    //========================================================
    // - for making singleton object mono in scene
    // - usage
    //		+ declare class(derived )	
    //			public class OnlyOne : BaseSingleton< OnlyOne >
    //		+ client
    //			OnlyOne.Instance.[method]
    //		+ if scene don't have animation instance, it will be auto generate with name prefix '@'
    //		+ if have 2 instance, new instance will auto remove
    //		+ singleton mono just exist in one scene, call don't detroy on load to keep it forever
    //========================================================
    public class SingletonMono<T> : MonoBehaviour where T : MonoBehaviour
    {
        protected static T _instance;

        /// <summary>
        /// Singleton design pattern
        /// </summary>
        /// <value>The instance.</value>
        public static T Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<T>();
                    if (_instance == null)
                    {
                        //GameObject obj = new GameObject();
                        //obj.hideFlags = HideFlags.HideAndDontSave;
                        //_instance = obj.AddComponent<T>();
                    }
                }
                return _instance;
            }
        }

        /// <summary>
        /// On awake, we check if there's already a copy of the object in the scene. If there's one, we destroy it.
        /// </summary>
        protected virtual void Awake()
        {


            if (_instance == null)
            {
                //If I am the first instance, make me the Singleton
                _instance = this as T;
                //DontDestroyOnLoad (transform.gameObject);
            }
            else
            {
                //If a Singleton already exists and you find
                //another reference in scene, destroy it!
                if (this != _instance)
                {
                    Destroy(this.gameObject);
                }
            }
        }

    }
}