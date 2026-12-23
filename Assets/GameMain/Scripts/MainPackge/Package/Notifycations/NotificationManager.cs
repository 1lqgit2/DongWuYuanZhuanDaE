using NotificationSamples;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TandTBrothers.Utils;

public class NotificationManager : SingletonMono<NotificationManager>
{
    public AndroidNotificationController androidNotificationController;
    public IOSNotificationController iOSNotificationController;

    private void Start()
    {
#if UNITY_ANDROID
        androidNotificationController.RequestAuthoriztion(()=> {
            androidNotificationController.RegisterNotifyChanel();
            androidNotificationController.RegisterNotifyChanelEvent();
            InitNotification();
        });

#endif

#if UNITY_IOS
        StartCoroutine(iOSNotificationController.RequestAuthoriztion(InitNotification));
#endif
    }

    private void InitNotification()
    {
        CreatMainNotification();
    }

    private void CreatMainNotification()
    {
        //Debug.LogError("Notify");
        string title = Application.productName;
        //if (//layerPrefs.GetInt("SetupNotification" , 0) == 0) {
        if (!Data.IsSetupNotification)
        {
            string push1 = "离开的这段时间里，游戏新增了许多新玩法，快回来体验吧！";
            string push2 = "全球有许多玩家正在等你挑战，快来展示谁才是真正的王者！";
            string push3 = "每日登录奖励已可领取，快来领取吧！";
            string push4 = "新版本已发布，快来体验吧";
            string push5 = "免费幸运转盘已就绪，千万不要错过！";
            string push6 = "免费幸运转盘已就绪，千万不要错过！";
            //This function is not good. if any channel news,reminder using will close when call this function
            //manager.CancelAllNotifications();
            SendNotification(title, push1, DateTime.Now.AddDays(1));
            SendNotification(title, push2, DateTime.Now.AddDays(2));
            SendNotification(title, push1, DateTime.Now.AddDays(3));
            SendNotification(title, push3, DateTime.Now.AddDays(4));
            SendNotification(title, push4, DateTime.Now.AddDays(5));
            SendNotification(title, push2, DateTime.Now.AddDays(6));
            SendNotification(title, push3, DateTime.Now.AddDays(7));
            SendNotification(title, push5, DateTime.Now.AddDays(8));
            SendNotification(title, push4, DateTime.Now.AddDays(9));
            SendNotification(title, push6, DateTime.Now.AddDays(10));
            SendNotification(title, push5, DateTime.Now.AddDays(11));
            SendNotification(title, push4, DateTime.Now.AddDays(12));
            SendNotification(title, push5, DateTime.Now.AddDays(13));
            SendNotification(title, push6, DateTime.Now.AddDays(14));
            SendNotification(title, push5, DateTime.Now.AddDays(15));
            SendNotification(title, push1, DateTime.Now.AddDays(16));
            SendNotification(title, push2, DateTime.Now.AddDays(17));
            SendNotification(title, push3, DateTime.Now.AddDays(18));
            SendNotification(title, push4, DateTime.Now.AddDays(19));
            SendNotification(title, push6, DateTime.Now.AddDays(20));
            SendNotification(title, push4, DateTime.Now.AddDays(22));
            SendNotification(title, push2, DateTime.Now.AddDays(26));
            SendNotification(title, push1, DateTime.Now.AddDays(30));
            Data.IsSetupNotification = true;
            Debug.Log("Send Notification To Queue");
        }
    }

    private void SendNotification(string title, string body, DateTime deliveryTime)
    {
#if UNITY_ANDROID
        androidNotificationController.SendNotifycation(title, body, deliveryTime);
#endif
#if UNITY_IOS
        iOSNotificationController.SendNotification(title,body,title, deliveryTime);
#endif
    }

    public void SendNotificationEventFollowDay(string title, string body,int day,bool isLoop)
    {
        SendNotificationEvent(title,body, DateTime.Now.AddDays(day), isLoop);
    }

    public void SendNotificationEventFollowHours(string title, string body, int hours, bool isLoop)
    {
        SendNotificationEvent(title, body, DateTime.Now.AddHours(hours), isLoop);
    }

    public void SendNotificationEventFollowMinute(string title, string body, int minutes, bool isLoop)
    {
        SendNotificationEvent(title, body, DateTime.Now.AddMinutes(minutes), isLoop);
    }

    private void SendNotificationEvent(string title,string body,DateTime deliveryTime,bool isLoop)
    {
#if UNITY_ANDROID
        androidNotificationController.SendNotifycationEvent(title, body, deliveryTime,isLoop);
#endif
#if UNITY_IOS
        iOSNotificationController.SendNotificationEvent(title,body,title, deliveryTime,isLoop);
#endif
    }


}



