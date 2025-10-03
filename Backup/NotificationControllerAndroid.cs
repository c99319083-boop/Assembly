// Decompiled with JetBrains decompiler
// Type: NotificationControllerAndroid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class NotificationControllerAndroid : NotificationController
{
  public const string DefaultChannel = "default_channel";
  private const string FreePackGroup = "FreePack";
  private const string NextMatchGroup = "NextMatch";

  public override void CancelNotificationByType(int id)
  {
    throw new PlatformNotSupportedException("Android Controller should not be used on non-Android platforms");
  }

  public override void GetLastNotificationReceived()
  {
    throw new PlatformNotSupportedException("Android Controller should not be used on non-Android platforms");
  }

  public override void RegisterNotificationReceivedCallback()
  {
    throw new PlatformNotSupportedException("Android Controller should not be used on non-Android platforms");
  }

  public override void ScheduleNotification(
    NotificationController.NotificationTime notificationTime,
    string title,
    string body,
    int id)
  {
    throw new PlatformNotSupportedException("Android Controller should not be used on non-Android platforms");
  }

  public override void ScheduleNotification(TimeSpan timeSpan, string title, string body, int id)
  {
    throw new PlatformNotSupportedException("Android Controller should not be used on non-Android platforms");
  }
}
