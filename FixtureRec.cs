// Decompiled with JetBrains decompiler
// Type: FixtureRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;

#nullable disable
public class FixtureRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public DateTime time { get; set; }

  public int countryId { get; set; }

  public int competitionType { get; set; }

  public int competitionId { get; set; }

  public short homeClubId { get; set; }

  public short awayClubId { get; set; }

  public int stadiumId { get; set; }

  public sbyte homeLeg1Score { get; set; }

  public sbyte awayLeg1Score { get; set; }

  public byte homeScore { get; set; }

  public byte awayScore { get; set; }

  public sbyte homePenalty { get; set; }

  public sbyte awayPenalty { get; set; }

  public bool isPlayed { get; set; }

  public int attendance { get; set; }

  public int manofmatch { get; set; }
}
