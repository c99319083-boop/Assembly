// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.Achievements.GoogleAchievementController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
namespace SMSeries.Publishing.Achievements;

public class GoogleAchievementController : AchievementController
{
  protected override void Awake() => UnityEngine.Object.Destroy((UnityEngine.Object) this);

  protected override void UnlockAchievement(AchievementId achievementId)
  {
    throw new PlatformNotSupportedException("Android Achievements Controller should not be used on non-Android platforms");
  }
}
