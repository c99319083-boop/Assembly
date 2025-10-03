// Decompiled with JetBrains decompiler
// Type: LeagueDataRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
public class LeagueDataRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public short leagueId { get; set; }

  public string name { get; set; }

  public byte transferTier { get; set; }

  public byte level1LeagueId1 { get; set; }

  public byte level1LeagueId2 { get; set; }

  public byte level1LeagueId3 { get; set; }

  public byte level1LeagueId4 { get; set; }

  public byte level1LeagueId5 { get; set; }

  public byte level1LeagueId6 { get; set; }

  public byte level2LeagueId1 { get; set; }

  public byte level2LeagueId2 { get; set; }

  public byte level2LeagueId3 { get; set; }

  public byte level2LeagueId4 { get; set; }

  public byte level2LeagueId5 { get; set; }

  public byte level2LeagueId6 { get; set; }

  public string Region { get; set; }

  internal byte[,] BuildArrays()
  {
    return new byte[2, 6]
    {
      {
        this.level1LeagueId1,
        this.level1LeagueId2,
        this.level1LeagueId3,
        this.level1LeagueId4,
        this.level1LeagueId5,
        this.level1LeagueId6
      },
      {
        this.level2LeagueId1,
        this.level2LeagueId2,
        this.level2LeagueId3,
        this.level2LeagueId4,
        this.level2LeagueId5,
        this.level2LeagueId6
      }
    };
  }
}
