// Decompiled with JetBrains decompiler
// Type: GoalkeeperExpectedGameTimeRatio
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class GoalkeeperExpectedGameTimeRatio(PlayerData playerData) : ExpectedGameTimeRatio(playerData)
{
  private const float KeyPlayerExpectedRatio = 0.8f;
  private const float FirstTeamPlayerExpectedRatio = 0.8f;
  private const float DefaultExpectedRatio = 0.0f;

  protected override float GetMinExpectedGameTimeRatio(ePlayerSquadStatus status)
  {
    return status == ePlayerSquadStatus.KeyPlayer || status == ePlayerSquadStatus.FirstTeam ? 0.8f : 0.0f;
  }

  protected override float GetMaxExpectedGameTimeRatio(ePlayerSquadStatus status)
  {
    return status == ePlayerSquadStatus.KeyPlayer || status == ePlayerSquadStatus.FirstTeam ? 1f : 0.8f;
  }
}
