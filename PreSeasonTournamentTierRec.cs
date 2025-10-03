// Decompiled with JetBrains decompiler
// Type: PreSeasonTournamentTierRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
public class PreSeasonTournamentTierRec
{
  [PrimaryKey]
  [NotNull]
  public int CountryID { get; set; }

  public string CountryName { get; set; }

  [NotNull]
  public Continent ContinentID { get; set; }

  [NotNull]
  public int StadiumID1 { get; set; }

  [NotNull]
  public int StadiumID2 { get; set; }

  [NotNull]
  public int StadiumID3 { get; set; }

  [NotNull]
  public int StadiumID4 { get; set; }

  [NotNull]
  public int StadiumID5 { get; set; }

  public int IsAlsoTierOne { get; set; }
}
