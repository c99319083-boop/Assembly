// Decompiled with JetBrains decompiler
// Type: INotificationController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public interface INotificationController
{
  void ScheduleNotification(
    NotificationController.NotificationTime notificationTime,
    string title,
    string body,
    int id);

  void ScheduleNotification(TimeSpan timeSpan, string title, string body, int id);

  void CancelNotificationByType(int id);

  void RegisterNotificationReceivedCallback();

  void GetLastNotificationReceived();
}
