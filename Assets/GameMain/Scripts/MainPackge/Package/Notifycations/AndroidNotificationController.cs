using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_ANDROID
using Unity.Notifications.Android;
using UnityEngine.Android;
#endif
using System;

public class AndroidNotificationController : MonoBehaviour
{
#if UNITY_ANDROID
    private Action _callBack;
    public void RequestAuthoriztion(Action callBack)
    {
        _callBack = callBack;
        if (!Permission.HasUserAuthorizedPermission("android.permission.POST_NOTIFICATIONS") && game.main.Utility.getSDKInt() >= 33)
        {
            var callbacks = new PermissionCallbacks();
            callbacks.PermissionGranted += PermissionCallbacks_PermissionGranted;
            Permission.RequestUserPermission("android.permission.POST_NOTIFICATIONS", callbacks);
        }
        else
        {
            _callBack.Invoke();
            CheckOpenAppByNotifiId();
        }
    }

    private void CheckOpenAppByNotifiId()
    {
        //AndroidNotificationCenter.OnNotificationReceived +=
        var notificationIntentData = AndroidNotificationCenter.GetLastNotificationIntent();
        if (notificationIntentData != null)
        {
            var id = notificationIntentData.Id;
            var channel = notificationIntentData.Channel;
            var notification = notificationIntentData.Notification;
            var msg = "Last Received Notification: " + notificationIntentData.Id;
            msg += "\n - Notification channel: " + notificationIntentData.Channel;
            msg += "\n - Notification received: ";
            msg += "\n - .Title: " + notificationIntentData.Notification.Title;
            msg += "\n - .Body: " + notificationIntentData.Notification.Text;
            Debug.Log(msg);
            if (notificationIntentData.Notification.Title == "Reward")
            {
                //Lam gi do
            }
        }
    }

    private void PermissionCallbacks_PermissionGranted(string notify)
    {
        _callBack.Invoke();
    }

    public void RegisterNotifyChanel()
    {
        var channel = new AndroidNotificationChannel()
        {
            Id = "default_channel",
            Name = "Default Channel",
            Importance = Importance.Default,
            Description = "Generic notifications",
        };
        AndroidNotificationCenter.RegisterNotificationChannel(channel);
    }

    public void RegisterNotifyChanelEvent()
    {
        var channel = new AndroidNotificationChannel()
        {
            Id = "notify_channel",
            Name = "Notify Channel",
            Importance = Importance.Default,
            Description = "Generic notifications",
        };
        AndroidNotificationCenter.RegisterNotificationChannel(channel);

    }

    public void SendNotifycation(string title, string text, DateTime deliveryTime)
    {
        var notification = new AndroidNotification();
        notification.Title = title;
        notification.Text = text;
        notification.FireTime = deliveryTime;
        notification.SmallIcon = "icon_0";
        notification.LargeIcon = "icon_1";
        AndroidNotificationCenter.SendNotification(notification, "default_channel");
    }

    public void SendNotifycationEvent(string title, string text, DateTime deliveryTime,bool isLoop)
    {
        var notification = new AndroidNotification();
        notification.Title = title;
        notification.Text = text;
        notification.FireTime = deliveryTime;
        notification.SmallIcon = "icon_0";
        notification.LargeIcon = "icon_1";
        if (isLoop)
        {
            notification.RepeatInterval = TimeSpan.FromTicks(deliveryTime.Ticks);
        }
        AndroidNotificationCenter.SendNotification(notification, "notify_channel");
    }

    //private void OnApplicationPause(bool state)
    //{
    //    // If app returns to foreground
    //    if (!state)
    //    {
    //        var notificationIntentData = AndroidNotificationCenter.GetLastNotificationIntent();
    //        if (notificationIntentData != null)
    //        {
    //            var id = notificationIntentData.Id;
    //            var channel = notificationIntentData.Channel;
    //            var notification = notificationIntentData.Notification;
    //        }
    //    }

    //}

#endif
}
