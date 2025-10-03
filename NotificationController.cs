// Decompiled with JetBrains decompiler
// Type: NotificationController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

#nullable disable
public abstract class NotificationController : MonoBehaviour, INotificationController
{
  private const int MaxGenericDailyNotifications = 8;
  public const int FreePack4Hours = 1;
  public const int NextMatch12Hours = 101;
  public const int NextMatch24Hours = 102;
  public const int MatchFriendly = 201;
  public const int MatchFirstSeason = 202;
  public const int TransferWindowOpen = 301;
  public const int TransferWindowClosing = 302;
  public const int TransferWindowApproaching = 302;
  public const int NewUserNoSave = 4;
  public const int NewSaveNoMatch = 5;
  public const int FacilityFinishSoon = 6;
  public const int GenericDayOne = 7;
  public const int GenericDayTwo = 8;
  public const int GenericDayThree = 9;
  public const int GenericDayFour = 10;
  public const int GenericDayFive = 11;
  public const int GenericDaySix = 12;
  public const int GenericDaySeven = 13;
  public const int GenericDayEight = 14;
  public const int NewOffer12 = 401;
  protected bool debugPushNotifications;

  public static NotificationController Instance { get; protected set; }

  public virtual void RequestPermission()
  {
  }

  protected void SetDebugSetting()
  {
  }

  public void ScheduleDailyNotifications()
  {
    this.CancelNotificationByType(7);
    this.CancelNotificationByType(8);
    this.CancelNotificationByType(9);
    this.CancelNotificationByType(10);
    this.CancelNotificationByType(11);
    this.CancelNotificationByType(12);
    this.CancelNotificationByType(13);
    this.CancelNotificationByType(14);
    for (int i = 1; i <= 8; ++i)
    {
      int dailyNotificationId = this.GetDailyNotificationId(i);
      string name = Game.CurrentUserClubData.Name;
      string body = i % 2 != 0 ? Translation.SingularReplace("push-notification-churn", name) : Translation.GetText("push-notification-churn2");
      TimeSpan timeSpan = this.GetTimeSpan(DateTime.Now.Date.AddDays((double) i).AddHours(18.0));
      if (this.debugPushNotifications)
        timeSpan = this.GetTimeSpan(DateTime.Now.AddHours((double) i));
      this.ScheduleNotification(timeSpan, "Soccer Manager 2026", body, dailyNotificationId);
    }
  }

  private int GetDailyNotificationId(int i)
  {
    int dailyNotificationId;
    switch (i)
    {
      case 1:
        dailyNotificationId = 7;
        break;
      case 2:
        dailyNotificationId = 8;
        break;
      case 3:
        dailyNotificationId = 9;
        break;
      case 4:
        dailyNotificationId = 10;
        break;
      case 5:
        dailyNotificationId = 11;
        break;
      case 6:
        dailyNotificationId = 12;
        break;
      case 7:
        dailyNotificationId = 13;
        break;
      case 8:
        dailyNotificationId = 14;
        break;
      default:
        dailyNotificationId = 7;
        break;
    }
    return dailyNotificationId;
  }

  public void ScheduleNotificationsForFirstTime()
  {
    if (PlayerPrefs.GetInt("HasScheduledNotifications", 0) != 0)
      return;
    PlayerPrefs.SetInt("HasScheduledNotifications", 1);
    this.ScheduleFreePackNotification();
    this.ScheduleNotification(NotificationController.NotificationTime.TwelveHours, "Soccer Manager 2026", Translation.TemplateReplace(Translation.GetText("push-notification-special-offer-2"), new Dictionary<string, string>()
    {
      {
        "number of hours",
        "12"
      }
    }), 401);
  }

  public void ScheduleNewUserNoSavesNotification()
  {
    if (Save.GetSaveGameSlotMetadata().Count > 0)
      return;
    this.ScheduleNotification(NotificationController.NotificationTime.SixHours, Translation.SingularReplace("push-notification-title-start-career", ManagerList.GetName(0)), Translation.GetText("push-notification-start-career"), 4);
  }

  public void ScheduleNewSaveNoMatchNotification()
  {
    this.CancelNotificationByType(4);
    if (App.instance.PlayedFirstMatch)
      return;
    short currentUserClubId = Game.GetCurrentUserClubID();
    NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam(currentUserClubId);
    if (nextFixtureForTeam == null)
      return;
    string name1 = Game.instance.g_ClubData[(int) currentUserClubId].Name;
    string name2 = Game.clubData(nextFixtureForTeam.fixture.OpponentId(currentUserClubId)).Name;
    this.ScheduleNotification(NotificationController.NotificationTime.SixHours, Translation.GetText("push-notification-title-first-match").Replace("{ClubName}", name1).Replace("{NextFixture}", name2), Translation.SingularReplace("push-notification-first-match", name2), 5);
  }

  public void ScheduleFreePackNotification()
  {
    if (this.IsGameSimming())
      return;
    this.CancelNotificationByType(1);
    this.ScheduleNotification(NotificationController.NotificationTime.FourHours, Translation.GetText("free-bonus"), Translation.GetText("you-have-a-free-pack"), 1);
  }

  public void ScheduleFacilityFinishSoonNotification(FacilityUnlock unlock)
  {
    string body = Translation.SingularReplace("push-notification-facility", Facilities.GetFacilityName(unlock.FacilityID));
    this.ScheduleNotification(NotificationController.NotificationTime.TwentyFourHours, Translation.GetText("push-notification-title-facility"), body, 6);
  }

  private void CancelScheduledNextMatchNotifications()
  {
    if (this.IsGameSimming())
      return;
    this.CancelNotificationByType(101);
    this.CancelNotificationByType(102);
  }

  public void ScheduleNextMatchReminders(string yourClub, string opponentClub)
  {
    this.CancelScheduledNextMatchNotifications();
    this.ScheduleNotification(NotificationController.NotificationTime.TwelveHours, "Soccer Manager 2026", Translation.GetText("push-notification-next-match-1").Replace("{YourClub}", yourClub).Replace("{ClubName}", opponentClub), 101);
    this.ScheduleNotification(NotificationController.NotificationTime.TwentyFourHours, "Soccer Manager 2026", Translation.GetText("push-notification-next-match-2").Replace("{YourClub}", yourClub).Replace("{ClubName}", opponentClub), 102);
  }

  private bool IsGameSimming() => false;

  protected string GetDateTimeStringFormat(DateTime dateTime)
  {
    return dateTime.ToString("dd/MM/yy HH:mm:ss", (IFormatProvider) CultureInfo.InvariantCulture);
  }

  public abstract void ScheduleNotification(
    NotificationController.NotificationTime notificationTime,
    string title,
    string body,
    int id);

  public abstract void ScheduleNotification(TimeSpan timeSpan, string title, string body, int id);

  public abstract void CancelNotificationByType(int id);

  public abstract void RegisterNotificationReceivedCallback();

  public abstract void GetLastNotificationReceived();

  protected void TrackNotificationPermissionStatus(string authStatus)
  {
    AnalyticsController.LogEvent("allowPushNotification", "response", authStatus);
  }

  public TimeSpan GetTimeSpan(
    NotificationController.NotificationTime notificationTime)
  {
    TimeSpan timeSpan;
    switch (notificationTime)
    {
      case NotificationController.NotificationTime.FourHours:
        timeSpan = this.debugPushNotifications ? new TimeSpan(0, 0, 2, 0) : new TimeSpan(0, 4, 0, 0);
        break;
      case NotificationController.NotificationTime.SixHours:
        timeSpan = this.debugPushNotifications ? new TimeSpan(0, 0, 3, 0) : new TimeSpan(0, 6, 0, 0);
        break;
      case NotificationController.NotificationTime.TwelveHours:
        timeSpan = this.debugPushNotifications ? new TimeSpan(0, 0, 6, 0) : new TimeSpan(0, 12, 0, 0);
        break;
      case NotificationController.NotificationTime.TwentyFourHours:
        timeSpan = this.debugPushNotifications ? new TimeSpan(0, 0, 12, 0) : new TimeSpan(0, 24, 0, 0);
        break;
      case NotificationController.NotificationTime.FourtyEightHours:
        timeSpan = this.debugPushNotifications ? new TimeSpan(0, 0, 24, 0) : new TimeSpan(0, 48 /*0x30*/, 0, 0);
        break;
      case NotificationController.NotificationTime.SeventyTwoHours:
        timeSpan = this.debugPushNotifications ? new TimeSpan(0, 0, 36, 0) : new TimeSpan(0, 72, 0, 0);
        break;
      default:
        timeSpan = new TimeSpan(0, 24, 0, 0);
        break;
    }
    return timeSpan;
  }

  private TimeSpan GetTimeSpan(DateTime triggerTime) => triggerTime - DateTime.Now;

  public enum NotificationTime
  {
    FourHours,
    SixHours,
    TwelveHours,
    TwentyFourHours,
    FourtyEightHours,
    SeventyTwoHours,
  }
}
