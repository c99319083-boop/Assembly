// Decompiled with JetBrains decompiler
// Type: SquadStatusGameTime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class SquadStatusGameTime
{
  public const float KeyPlayerExpectedRatio = 0.8f;
  public const float FirstTeamPlayerExpectedRatio = 0.65f;
  public const float RotationPlayerExpectedRatio = 0.4f;
  public const float BackupPlayerExpectedRatio = 0.2f;

  public static float GetExpectedRatioOfMinutes(ePlayerSquadStatus status)
  {
    float expectedRatioOfMinutes = 0.0f;
    switch (status)
    {
      case ePlayerSquadStatus.KeyPlayer:
        expectedRatioOfMinutes = 0.8f;
        break;
      case ePlayerSquadStatus.FirstTeam:
        expectedRatioOfMinutes = 0.65f;
        break;
      case ePlayerSquadStatus.Rotation:
        expectedRatioOfMinutes = 0.4f;
        break;
      case ePlayerSquadStatus.Backup:
        expectedRatioOfMinutes = 0.2f;
        break;
    }
    return expectedRatioOfMinutes;
  }
}
