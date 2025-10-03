// Decompiled with JetBrains decompiler
// Type: OutfielderExpectedGameTimeRatio
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class OutfielderExpectedGameTimeRatio(PlayerData playerData) : ExpectedGameTimeRatio(playerData)
{
  private const float KeyPlayerExpectedRatio = 0.8f;
  private const float FirstTeamPlayerExpectedRatio = 0.6f;
  private const float RotationPlayerExpectedRatio = 0.25f;
  private const float BackupPlayerExpectedRatio = 0.1f;
  private const float DefaultExpectedRatio = 0.0f;

  protected override float GetMinExpectedGameTimeRatio(ePlayerSquadStatus status)
  {
    switch (status)
    {
      case ePlayerSquadStatus.KeyPlayer:
        return 0.8f;
      case ePlayerSquadStatus.FirstTeam:
        return 0.6f;
      case ePlayerSquadStatus.Rotation:
        return 0.25f;
      case ePlayerSquadStatus.Backup:
        return 0.1f;
      default:
        return 0.0f;
    }
  }

  protected override float GetMaxExpectedGameTimeRatio(ePlayerSquadStatus status)
  {
    switch (status)
    {
      case ePlayerSquadStatus.KeyPlayer:
        return 1f;
      case ePlayerSquadStatus.FirstTeam:
        return 0.8f;
      case ePlayerSquadStatus.Rotation:
        return 0.6f;
      default:
        return 0.25f;
    }
  }
}
