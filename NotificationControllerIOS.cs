// Decompiled with JetBrains decompiler
// Type: NotificationControllerIOS
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class NotificationControllerIOS : NotificationController
{
  public override void CancelNotificationByType(int id)
  {
    throw new PlatformNotSupportedException("IOS Controller should not be used on non-IOS platforms");
  }

  public override void GetLastNotificationReceived()
  {
    throw new PlatformNotSupportedException("IOS Controller should not be used on non-IOS platforms");
  }

  public override void RegisterNotificationReceivedCallback()
  {
    throw new PlatformNotSupportedException("IOS Controller should not be used on non-IOS platforms");
  }

  public override void ScheduleNotification(
    NotificationController.NotificationTime notificationTime,
    string title,
    string body,
    int id)
  {
    throw new PlatformNotSupportedException("IOS Controller should not be used on non-IOS platforms");
  }

  public override void ScheduleNotification(TimeSpan timeSpan, string title, string body, int id)
  {
    throw new PlatformNotSupportedException("IOS Controller should not be used on non-IOS platforms");
  }
}
