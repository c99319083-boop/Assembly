// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.Achievements.SteamAchievementsController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Steamworks.Data;

#nullable disable
namespace SMSeries.Publishing.Achievements;

public class SteamAchievementsController : AchievementController
{
  protected override void Awake() => base.Awake();

  protected override void UnlockAchievement(AchievementId achievementId)
  {
    new Achievement("Achievement_" + achievementId.ToString()).Trigger();
  }

  private bool IsAchievementUnlocked(AchievementId achievementId)
  {
    return new Achievement("Achievement_" + achievementId.ToString()).State;
  }

  private bool AreAllAchievementsUnlocked()
  {
    foreach (AchievementId achievementId in this.AchievementIds)
    {
      if (!this.IsAchievementUnlocked(achievementId))
        return false;
    }
    return true;
  }
}
