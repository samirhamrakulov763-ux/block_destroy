using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_IOS
using Unity.Notifications.iOS;
#endif

public class Localpush : MonoBehaviour
{
    string title = "Break the brick with joy!";
    string contents = "Play right now!";

    void Start()
    {
        Init_Notification();
    }

    public void Init_Notification()
    {
#if UNITY_IOS
        // Запрос разрешений на уведомления
        StartCoroutine(RequestAuthorization());
#endif
    }

#if UNITY_IOS
    IEnumerator RequestAuthorization()
    {
        using (var req = new AuthorizationRequest(AuthorizationOption.Alert | AuthorizationOption.Badge | AuthorizationOption.Sound, true))
        {
            while (!req.IsFinished)
            {
                yield return null;
            }
        }
    }
#endif

    // 로컬푸쉬 설정하기 (Local push settings)
    public void SetNotification(string title, string body, int second)
    {
#if UNITY_IOS
        var timeTrigger = new iOSNotificationTimeIntervalTrigger()
        {
            TimeInterval = new System.TimeSpan(0, 0, second),
            Repeats = false
        };

        var notification = new iOSNotification()
        {
            Identifier = "_notification_" + second,
            Title = title,
            Body = body,
            Subtitle = "",
            ShowInForeground = true,
            ForegroundPresentationOption = (PresentationOption.Alert | PresentationOption.Sound),
            CategoryIdentifier = "category_a",
            ThreadIdentifier = "thread1",
            Trigger = timeTrigger,
        };

        iOSNotificationCenter.ScheduleNotification(notification);
#elif UNITY_ANDROID
        // Android реализация (если нужно)
#endif
    }

    // Canceling local push
    public void CancelAllNotification()
    {
#if UNITY_IOS
        iOSNotificationCenter.RemoveAllScheduledNotifications();
        iOSNotificationCenter.RemoveAllDeliveredNotifications();
#elif UNITY_ANDROID
        // Android реализация (если нужно)
#endif
    }

    void OnApplicationFocus(bool focusStatus)
    {
        if (focusStatus == false)
        {
            // Local push reset
            CancelAllNotification();

            // Time calculation
            double dtime = GetLeftTimeDay().TotalSeconds;
            int time = (int)dtime;

            // Local push reset
            SetNotification(title, contents, time);
        }
        else
        {
            // Cancel local push
            CancelAllNotification();
        }
    }

    void OnApplicationQuit()
    {
        // Cancel local push
        CancelAllNotification();

        // Time calculation
        double dtime = GetLeftTimeDay().TotalSeconds;
        int time = (int)dtime;

        // Local push reset
        SetNotification(title, contents, time);
    }

    // Time calculation
    public System.TimeSpan GetLeftTimeDay()
    {
        System.DateTime _time = new System.DateTime(
            System.DateTime.UtcNow.Year, System.DateTime.UtcNow.Month, System.DateTime.UtcNow.Day + 1, 0, 0, 0);
        System.TimeSpan _dateOnlyDifference = _time.Date.Subtract(System.DateTime.UtcNow);
        return _dateOnlyDifference;
    }
}