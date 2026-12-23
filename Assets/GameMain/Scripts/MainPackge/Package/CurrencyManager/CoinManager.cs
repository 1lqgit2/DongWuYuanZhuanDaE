using UnityEngine;
using System;
using System.Collections;

    public class CoinManager : MonoBehaviour
    {
        public static CoinManager Instance;

        public int Coins
        {
            get { return _coins; }
            set { _coins = value; }
        }

        public int OldCoins
        {
            get { return _oldcoins; }
            private set { _oldcoins = value; }
        }


        public static event Action<int, bool> CoinsUpdated = delegate { };

        [SerializeField]
    int initialCoins = 0;

        // Show the current coins value in editor for easy testing
        [SerializeField]
    int _coins;
        [SerializeField]
    int _oldcoins;

        // key name to store high score in PlayerPrefs
        const string COINS = "COINS";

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
            Coins = PlayerPrefs.GetInt(COINS, initialCoins);
        }

        public void AddCoins(int amount, bool isEffect = false)
        {
            OldCoins = Coins;
            Coins += amount;

            // Store new coin value
            PlayerPrefs.SetInt(COINS, Coins);

            // Fire event
            CoinsUpdated(Coins, isEffect);
        }

        public void RemoveCoins(int amount, bool isEffect = false)
        {
            OldCoins = Coins;
            Coins -= amount;

            // Store new coin value
            PlayerPrefs.SetInt(COINS, Coins);

            // Fire event
            CoinsUpdated(Coins, isEffect);
        }
    }

