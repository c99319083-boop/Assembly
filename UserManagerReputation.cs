// Decompiled with JetBrains decompiler
// Type: UserManagerReputation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class UserManagerReputation
{
  private const int LevelAmateurMin = 1;
  private const int LevelProfessionalMin = 10;
  private const int LevelEliteMin = 25;
  private const int LevelWorldClassMin = 50;
  private const int LevelLegendMin = 100;

  private static ManagerBadge GetCorrectBadgeForLevel(int level)
  {
    if (level < 1)
      return ManagerBadge.None;
    if (level < 10)
      return ManagerBadge.Amateur;
    if (level < 25)
      return ManagerBadge.Professional;
    if (level < 50)
      return ManagerBadge.Elite;
    return level < 100 ? ManagerBadge.WorldClass : ManagerBadge.Legend;
  }

  private static bool ShouldUpdateBadgeLevel(int level)
  {
    return CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.CurManagerBadge != UserManagerReputation.GetCorrectBadgeForLevel(level);
  }

  private static void SetCorrectBadgeForLevel(int level)
  {
    CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.CurManagerBadge = UserManagerReputation.GetCorrectBadgeForLevel(level);
    EventManager.Instance.Trigger<OnUserManagerRankIncreasedEvent>(new OnUserManagerRankIncreasedEvent(CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.CurManagerBadge));
    CustomerDataController.Instance.RequestSaveUserManagerProfile();
  }

  public static void IncreaseBadgeLevelIfRequired(int level)
  {
    if (!UserManagerReputation.ShouldUpdateBadgeLevel(level))
      return;
    UserManagerReputation.SetCorrectBadgeForLevel(level);
  }
}
