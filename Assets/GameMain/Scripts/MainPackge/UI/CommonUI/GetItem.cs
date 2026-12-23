using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public enum ItemGetType
{
    Coins,
    UfoBooster,
    Freezee,
    Suggest,
    Return,
    Stop,
    Star,
    Collect,
    Clock,
    ExtraTime,
    Animal,
    FrozeTime,
    StopAction,
    Heart,
    RefillHeart,
    IconGift,
    HeathIap,
    coinIap,
    mangetIap,
    undoIap,
    freezeIap,
    stopIap,
    ufoIap,
    clockIap
}

public class GetItem : MonoBehaviour
{
    public Transform posCoins;
    public Transform posUfo;
    public Transform posItem;
    public Transform posStar;
    public Transform posCollect;
    public Transform posClock;
    public Transform posExtratime;
    public Transform posAnimal;
    public Transform posTimeShow;
    public Transform posStopAction;
    public Transform posHeart;
    public Transform posRefillHeart;
    public Transform posIconGift;
    public Transform posHeathIap;
    public Transform posItemIap;
}

