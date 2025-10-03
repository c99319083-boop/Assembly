// Decompiled with JetBrains decompiler
// Type: FixtureClubStatsRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class FixtureClubStatsRec
{
  public int fixtureId { get; set; }

  public int competitionId { get; set; }

  public short ClubId { get; set; }

  public short managerId { get; set; }

  public byte possession { get; set; }

  public byte shotsongoal { get; set; }

  public byte shotsontarget { get; set; }

  public byte corners { get; set; }

  public byte formationId { get; set; }
}
