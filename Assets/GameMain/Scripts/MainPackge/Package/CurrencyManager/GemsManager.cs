using UnityEngine;
using System;
using System.Collections;

    public class GemsManager : MonoBehaviour
    {
        public static GemsManager Instance;

        public int Gems
        {
            get { return _gems; }
            set { _gems = value; }
        }

        public int OldGems
        {
            get { return _oldgems; }
            private set { _oldgems = value; }
        }


        public static event Action<int, bool> GemsUpdated = delegate { };

        [SerializeField]
    int initialGems = 0;

        // Show the current coins value in editor for easy testing
        [SerializeField]
    int _gems;
        [SerializeField]
    int _oldgems;

        // key name to store high score in PlayerPrefs
        const string GEMS = "GEMS";

        void Awake()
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

        void Start()
        {
            Reset();
        }

        public void Reset()
        {
            // Initialize coins
            Gems = PlayerPrefs.GetInt(GEMS, initialGems);
        }

        public void AddGems(int amount, bool isEffect = false)
        {
            OldGems = Gems;
            Gems += amount;

            // Store new coin value
            PlayerPrefs.SetInt(GEMS, Gems);

            // Fire event
            GemsUpdated(Gems, isEffect);
        }

        public void RemoveGems(int amount, bool isEffect = false)
        {
            OldGems = Gems;
            Gems -= amount;

            // Store new coin value
            PlayerPrefs.SetInt(GEMS, Gems);

            // Fire event
            GemsUpdated(Gems, isEffect);
        }
    }

