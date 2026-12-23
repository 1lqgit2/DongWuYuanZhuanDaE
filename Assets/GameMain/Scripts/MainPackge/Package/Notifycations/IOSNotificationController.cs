using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_IOS
using Unity.Notifications.iOS;
#endif
using System;

public class IOSNotificationController : MonoBehaviour
{
#if UNITY_IOS
    private Action _callBack;
    public IEnumerator RequestAuthoriztion(Action callBack)
    {
        _callBack = callBack;
        using var request = new AuthorizationRequest(AuthorizationOption.Alert | AuthorizationOption.Badge, true);
        while (!request.IsFinished)
        {
            yield return null;
        }
        _callBack.Invoke();
        CheckOpenAppByNotifiId();
    }

    private void CheckOpenAppByNotifiId()
    {
        //iOSNotificationCenter.OnNotificationReceived +=
        var notification = iOSNotificationCenter.GetLastRespondedNotification();
        if (notification != null)
        {
            var msg = "Last Received Notification: " + notification.Identifier;
            msg += "\n - Notification received: ";
            msg += "\n - .Title: " + notification.Title;
            msg += "\n - .Badge: " + notification.Badge;
            msg += "\n - .Body: " + notification.Body;
            msg += "\n - .CategoryIdentifier: " + notification.CategoryIdentifier;
            msg += "\n - .Subtitle: " + notification.Subtitle;
            msg += "\n - .Data: " + notification.Data;
            Debug.Log(msg);
            if (notification.Title == "Reward")
            {
                //Lam gi do
            }
        }
    }

    public void SendNotification(string title,string body,string subtitle, DateTime deliveryTime)
    {
        var timeTrigger = new iOSNotificationTimeIntervalTrigger()
        {
            TimeInterval = deliveryTime.TimeOfDay,
            Repeats = false
        };

        var notification = new iOSNotification()
        {
            Identifier = "default_channel",
            Title = title,
            Body = body,
            Subtitle = subtitle,
            ShowInForeground = true,
            ForegroundPresentationOption = PresentationOption.Alert | PresentationOption.Badge,
            CategoryIdentifier = "default_category",
            ThreadIdentifier = "thread1",
            Trigger = timeTrigger

        };
        iOSNotificationCenter.ScheduleNotification(notification);
    }

    public void SendNotificationEvent(string title, string body, string subtitle, DateTime deliveryTime,bool isLoop)
    {
        var timeTrigger = new iOSNotificationTimeIntervalTrigger()
        {
            TimeInterval = TimeSpan.FromTicks(deliveryTime.Ticks),
            Repeats = isLoop
        };

        var notification = new iOSNotification()
        {
            Identifier = "event_channel",
            Title = title,
            Body = body,
            Subtitle = subtitle,
            ShowInForeground = true,
            ForegroundPresentationOption = PresentationOption.Alert | PresentationOption.Badge,
            CategoryIdentifier = "default_category",
            ThreadIdentifier = "thread2",
            Trigger = timeTrigger

        };
        iOSNotificationCenter.ScheduleNotification(notification);
    }
#endif
}
